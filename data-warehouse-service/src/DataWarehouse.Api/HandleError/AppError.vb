Imports System.Collections.Generic
Imports Npgsql

Namespace HandleError

    ''' <summary>
    ''' In-process error. Business and transport throw it; ExceptionMiddleware
    ''' turns it into an <see cref="ApiResponse"/>. ClientMessage is safe to send;
    ''' InnerException and Exception.Message are for server logs only.
    ''' Modules do not define their own error types: use the factories below.
    ''' </summary>
    Public NotInheritable Class AppError
        Inherits Exception

        Public ReadOnly Property StatusCode As Integer
        Public ReadOnly Property ClientMessage As String

        ''' <summary>Rejected records, for 400 validation errors.</summary>
        Public ReadOnly Property Records As IReadOnlyList(Of RecordError)

        Public Sub New(statusCode As Integer, clientMessage As String,
                       Optional inner As Exception = Nothing,
                       Optional records As IReadOnlyList(Of RecordError) = Nothing)
            MyBase.New(If(inner?.Message, clientMessage), inner)
            Me.StatusCode = statusCode
            Me.ClientMessage = clientMessage
            Me.Records = If(records, Array.Empty(Of RecordError)())
        End Sub

        Public Function ToResponse() As ApiResponse
            Return New ApiResponse With {.Code = StatusCode, .Message = ClientMessage, .Data = Records}
        End Function

        ''' <summary>400: invalid request structure or data.</summary>
        Public Shared Function InvalidRequest(clientMessage As String, Optional inner As Exception = Nothing) As AppError
            Return New AppError(400, clientMessage, inner)
        End Function

        ''' <summary>
        ''' 400: no record passed validation (spec 5.3), e.g.
        ''' "Không tiếp nhận được bản ghi nào (0/1 bản ghi)".
        ''' </summary>
        Public Shared Function NoValidRecord(totalRecords As Integer, records As IReadOnlyList(Of RecordError)) As AppError
            Return New AppError(400, $"Không tiếp nhận được bản ghi nào (0/{totalRecords} bản ghi)", records:=records)
        End Function

        Public Shared Function UnsupportedMediaType() As AppError
            Return ForStatus(415)
        End Function

        ''' <summary>500: unexpected failure; inner is logged, never sent.</summary>
        Public Shared Function Internal(inner As Exception) As AppError
            Return New AppError(500, Messages.Internal, inner)
        End Function

        ''' <summary>
        ''' Database failure. A transient one (connection lost, timeout) is 503
        ''' per spec 5.4: nothing was stored, send again later. Others are 500.
        ''' </summary>
        Public Shared Function Db(inner As Exception) As AppError
            Dim npgsqlErr = TryCast(inner, NpgsqlException)
            If npgsqlErr IsNot Nothing AndAlso npgsqlErr.IsTransient Then
                Return ForStatus(503, inner)
            End If
            Return Internal(inner)
        End Function

        ''' <summary>
        ''' The error for an HTTP status: the single place that maps a status to
        ''' its client message (thrown errors, Kestrel errors, empty-body
        ''' framework responses and request timeouts all come through here).
        ''' </summary>
        Public Shared Function ForStatus(statusCode As Integer, Optional inner As Exception = Nothing) As AppError
            Dim message As String
            Select Case statusCode
                Case 401 : message = Messages.Unauthorized
                Case 403 : message = Messages.Forbidden
                Case 404 : message = Messages.NotFound
                Case 405 : message = Messages.MethodNotAllowed
                Case 413 : message = Messages.PayloadTooLarge
                Case 415 : message = Messages.UnsupportedMediaType
                Case 503 : message = Messages.ServiceUnavailable
                Case Is >= 500 : message = Messages.Internal
                Case Else : message = Messages.InvalidRequest
            End Select
            Return New AppError(statusCode, message, inner)
        End Function

    End Class

End Namespace
