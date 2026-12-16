Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.Http
Imports Microsoft.Extensions.Logging
Imports Npgsql
Imports DataWarehouse.Api.HandleError

Namespace Middleware

    ''' <summary>
    ''' Turns every exception into an ApiResponse via <see cref="ToAppError"/>.
    ''' Request timeouts never reach here: UseRequestTimeouts (inside this
    ''' middleware) answers them with a bodyless 503 that UseStatusCodePages fills.
    ''' </summary>
    Public NotInheritable Class ExceptionMiddleware

        Private ReadOnly _next As RequestDelegate
        Private ReadOnly _logger As ILogger(Of ExceptionMiddleware)

        Public Sub New([next] As RequestDelegate, logger As ILogger(Of ExceptionMiddleware))
            _next = [next]
            _logger = logger
        End Sub

        Public Async Function InvokeAsync(ctx As HttpContext) As Task
            Dim caught As Exception = Nothing
            Try
                Await _next(ctx)
            Catch ex As Exception
                ' VB cannot Await inside Catch: handle below.
                caught = ex
            End Try

            If caught Is Nothing Then Return

            ' Cancellation caused by the client going away: no one to answer, not a fault.
            Dim clientGone = ctx.RequestAborted.IsCancellationRequested
            If clientGone AndAlso TypeOf caught Is OperationCanceledException Then Return

            Dim appErr = ToAppError(caught)
            If appErr.StatusCode >= 500 Then
                _logger.LogError(caught, "Request failed | ReqID: {RequestId}", ctx.TraceIdentifier)
            End If
            ' Real failures are logged even when the client has left; only the
            ' response is skipped, since no one can receive it.
            If clientGone Then Return

            ' Part of a response is already on the wire: reset the connection so the
            ' client sees a failed transfer, never a truncated body that looks like 200.
            If ctx.Response.HasStarted Then
                ctx.Abort()
                Return
            End If
            Await ResponseWriter.WriteErrorAsync(ctx, appErr)
        End Function

        Friend Shared Function ToAppError(ex As Exception) As AppError
            If TypeOf ex Is AppError Then Return DirectCast(ex, AppError)
            If TypeOf ex Is BadHttpRequestException Then
                ' Kestrel's own rejections: 413 body too large, 408, 431 ...
                Return AppError.ForStatus(DirectCast(ex, BadHttpRequestException).StatusCode, ex)
            End If
            If TypeOf ex Is NpgsqlException Then Return AppError.Db(ex)
            Return AppError.Internal(ex)
        End Function

    End Class

End Namespace
