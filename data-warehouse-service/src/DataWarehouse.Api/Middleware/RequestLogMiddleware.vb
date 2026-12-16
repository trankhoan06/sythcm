Imports System.Diagnostics
Imports System.Net
Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.Http
Imports Microsoft.Extensions.Logging

Namespace Middleware

    ''' <summary>
    ''' One access-log line per request with its request id. Sits outside
    ''' ExceptionMiddleware so requests that end in a recovered 500 are logged too.
    ''' The query string is not logged: it may carry personal data.
    ''' </summary>
    Public NotInheritable Class RequestLogMiddleware

        ' Cached, typed log delegate: no boxing or formatting when Information is off.
        Private Shared ReadOnly LogRequest As Action(Of ILogger, Integer, Double, IPAddress, String, String, String, Exception) =
            LoggerMessage.Define(Of Integer, Double, IPAddress, String, String, String)(
                LogLevel.Information, New EventId(1, "Request"),
                "[HTTP] {Status} | {ElapsedMs,8:0.0}ms | {ClientIp,15} | {Method,-7} {Path} | ReqID: {RequestId}")

        Private ReadOnly _next As RequestDelegate
        Private ReadOnly _logger As ILogger(Of RequestLogMiddleware)

        Public Sub New([next] As RequestDelegate, logger As ILogger(Of RequestLogMiddleware))
            _next = [next]
            _logger = logger
        End Sub

        Public Async Function InvokeAsync(ctx As HttpContext) As Task
            Dim start = Stopwatch.GetTimestamp()
            Try
                Await _next(ctx)
            Finally
                LogRequest(_logger,
                           ctx.Response.StatusCode,
                           Stopwatch.GetElapsedTime(start).TotalMilliseconds,
                           ctx.Connection.RemoteIpAddress,
                           ctx.Request.Method,
                           ctx.Request.Path.Value,
                           ctx.TraceIdentifier,
                           Nothing)
            End Try
        End Function

    End Class

End Namespace
