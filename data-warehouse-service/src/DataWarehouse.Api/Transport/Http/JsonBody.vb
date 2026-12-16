Imports System.Collections.Generic
Imports System.Text
Imports System.Text.Json
Imports System.Text.Json.Serialization
Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.Http
Imports Microsoft.Net.Http.Headers
Imports DataWarehouse.Api.HandleError

Namespace Transport.Http

    ''' <summary>Common request body of the data APIs (spec 5.1): {"data": [ ... ]}.</summary>
    Public NotInheritable Class DataRequest

        <JsonPropertyName("data")>
        Public Property Data As List(Of JsonElement)

    End Class

    ''' <summary>Decodes request bodies the same way for every data API.</summary>
    Public Module JsonBody

        ''' <summary>
        ''' Reads {"data": [...]} from ctx and returns each record as raw JSON.
        ''' Records are not bound to a typed class here: a wrong value type in one
        ''' record must become a DATA_TYPE error for that record (spec 5.3) in the
        ''' module's Validate, not reject the whole batch.
        ''' Throws AppError 415 when Content-Type is not JSON or names an unknown
        ''' charset, and 400 when the body is not JSON or "data" is not an array.
        ''' Kestrel's 413 (body too large) goes through to ExceptionMiddleware.
        ''' </summary>
        Public Async Function ReadDataAsync(ctx As HttpContext) As Task(Of List(Of JsonElement))
            If Not ctx.Request.HasJsonContentType() OrElse Not HasSupportedCharset(ctx.Request) Then
                Throw AppError.UnsupportedMediaType()
            End If

            Dim body As DataRequest = Nothing
            Try
                body = Await ctx.Request.ReadFromJsonAsync(Of DataRequest)(ResponseWriter.JsonOptions, ctx.RequestAborted)
            Catch ex As JsonException
                Throw AppError.InvalidRequest(Messages.MalformedJson, ex)
            End Try

            If body Is Nothing OrElse body.Data Is Nothing Then
                Throw AppError.InvalidRequest(Messages.MissingDataArray)
            End If
            Return body.Data
        End Function

        ''' <summary>
        ''' No charset, or one .NET can decode. Checked up front so that
        ''' ReadFromJsonAsync's InvalidOperationException is never caught broadly
        ''' (it also signals server-side JSON setup bugs, which must stay a logged 500).
        ''' </summary>
        Private Function HasSupportedCharset(request As HttpRequest) As Boolean
            Dim mediaType As MediaTypeHeaderValue = Nothing
            If Not MediaTypeHeaderValue.TryParse(request.ContentType, mediaType) Then Return False
            Dim charset = mediaType.Charset.Value
            If String.IsNullOrEmpty(charset) Then Return True
            Try
                Encoding.GetEncoding(charset.Trim(""""c))
                Return True
            Catch ex As ArgumentException
                Return False ' Unknown name, e.g. charset=foo.
            Catch ex As NotSupportedException
                Return False ' Known name without a decoder, e.g. utf-7.
            End Try
        End Function

    End Module

End Namespace
