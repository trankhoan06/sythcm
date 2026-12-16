Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Diagnostics
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Http.Timeouts
Imports Microsoft.AspNetCore.Routing
Imports Microsoft.Extensions.DependencyInjection
Imports DataWarehouse.Api.Config
Imports DataWarehouse.Api.HandleError
Imports DataWarehouse.Api.Middleware

Namespace Router

    ''' <summary>
    ''' Registers shared services, middleware, /health and 404/405 handling.
    ''' Business modules map their routes under /api/v1 in <see cref="MapApiV1"/>.
    ''' </summary>
    Public Module AppRouter

        ''' <summary>
        ''' Per-request time budget. A handler that runs out of it gets 503
        ''' ("send again later"), not 500: it is unavailability, not a bug.
        ''' </summary>
        Public ReadOnly RequestTimeout As TimeSpan = TimeSpan.FromSeconds(30)

        Public Sub AddServices(services As IServiceCollection)
            services.AddRequestTimeouts(
                Sub(o)
                    o.DefaultPolicy = New RequestTimeoutPolicy With {
                        .Timeout = RequestTimeout,
                        .TimeoutStatusCode = StatusCodes.Status503ServiceUnavailable
                    }
                End Sub)
        End Sub

        Public Sub Configure(app As WebApplication)
            ' RequestId first so every log line and error carries it; the log
            ' wraps the exception handler so recovered 500s are logged too.
            app.UseMiddleware(Of RequestIdMiddleware)()
            app.UseMiddleware(Of RequestLogMiddleware)()
            app.UseMiddleware(Of ExceptionMiddleware)()

            ' Empty-body 4xx/5xx from the framework (404 unknown route, 405 wrong
            ' method, 503 request timeout ...) get the same ApiResponse body.
            app.UseStatusCodePages(New Func(Of StatusCodeContext, Task)(AddressOf WriteStatusCodeBody))

            app.UseRouting()
            app.UseRequestTimeouts()

            app.MapGet("/health", New RequestDelegate(AddressOf Health))
            MapApiV1(app.MapGroup("/api/v1"))
        End Sub

        ''' <summary>
        ''' Data APIs (spec section 6) register here, one line per endpoint, e.g.
        ''' <c>v1.MapPost("/medical-care", New RequestDelegate(AddressOf MedicalCareHandler.Create))</c>.
        ''' </summary>
        Private Sub MapApiV1(v1 As RouteGroupBuilder)
            ' No business module yet: see docs/source-structure.md.
        End Sub

        Private Function Health(ctx As HttpContext) As Task
            Return ctx.Response.WriteAsJsonAsync(New With {
                .status = "ok",
                .service = AppConfiguration.ServiceName,
                .req_id = ctx.TraceIdentifier
            }, ResponseWriter.JsonOptions)
        End Function

        ''' <summary>
        ''' Fills the empty body of a framework status response. Only the body is
        ''' written: headers the framework set (Allow on 405, WWW-Authenticate on
        ''' 401) must stay, so this does not go through WriteErrorAsync's Clear().
        ''' </summary>
        Private Function WriteStatusCodeBody(statusCtx As StatusCodeContext) As Task
            Dim ctx = statusCtx.HttpContext
            Return ResponseWriter.WriteAsync(ctx, AppError.ForStatus(ctx.Response.StatusCode).ToResponse())
        End Function

    End Module

End Namespace
