Imports System.Text.Encodings.Web
Imports System.Text.Json
Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.Http

Namespace HandleError

    ''' <summary>Writes <see cref="ApiResponse"/> bodies with the shared JSON settings.</summary>
    Public Module ResponseWriter

        ''' <summary>
        ''' Field names are written exactly as declared (spec codes like MA_LK are
        ''' UPPER_SNAKE, envelope fields are camelCase via JsonPropertyName).
        ''' Vietnamese text is kept readable instead of \u escapes.
        ''' </summary>
        Public ReadOnly JsonOptions As New JsonSerializerOptions With {
            .PropertyNamingPolicy = Nothing,
            .Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        }

        Public Function WriteAsync(ctx As HttpContext, body As ApiResponse) As Task
            ctx.Response.StatusCode = body.Code
            Return ctx.Response.WriteAsJsonAsync(body, JsonOptions, ctx.RequestAborted)
        End Function

        ''' <summary>
        ''' Writes err as the response, replacing anything a handler set. Does
        ''' nothing when the response has already started. X-Request-Id survives
        ''' the clear: RequestIdMiddleware adds it when the response starts.
        ''' </summary>
        Public Function WriteErrorAsync(ctx As HttpContext, err As AppError) As Task
            If ctx.Response.HasStarted Then Return Task.CompletedTask
            ctx.Response.Clear()
            Return WriteAsync(ctx, err.ToResponse())
        End Function

    End Module

End Namespace
