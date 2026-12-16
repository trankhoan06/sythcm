Imports System.Text.RegularExpressions
Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.Http

Namespace Middleware

    ''' <summary>
    ''' Uses a well-formed inbound X-Request-Id as the request id, otherwise a new
    ''' GUID, and stores it in HttpContext.TraceIdentifier (the single source the
    ''' rest of the app reads). The response header is added when the response
    ''' starts, so it survives Response.Clear() in error handling.
    ''' </summary>
    Public NotInheritable Class RequestIdMiddleware

        Public Const HeaderName As String = "X-Request-Id"

        Private Shared ReadOnly Pattern As New Regex("^[A-Za-z0-9._:-]{1,128}$", RegexOptions.Compiled)

        Private ReadOnly _next As RequestDelegate

        Public Sub New([next] As RequestDelegate)
            _next = [next]
        End Sub

        Public Function InvokeAsync(ctx As HttpContext) As Task
            Dim reqId As String = ctx.Request.Headers(HeaderName).ToString()
            ctx.TraceIdentifier = If(IsValid(reqId), reqId, Guid.NewGuid().ToString())

            ctx.Response.OnStarting(
                Function()
                    ctx.Response.Headers(HeaderName) = ctx.TraceIdentifier
                    Return Task.CompletedTask
                End Function)
            Return _next(ctx)
        End Function

        ''' <summary>Reports whether id is safe to echo as X-Request-Id.</summary>
        Public Shared Function IsValid(id As String) As Boolean
            Return Not String.IsNullOrEmpty(id) AndAlso Pattern.IsMatch(id)
        End Function

    End Class

End Namespace
