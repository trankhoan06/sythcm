Imports System.Net.Http
Imports System.Net.Http.Json
Imports System.Text.Json
Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Hosting
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.TestHost
Imports Microsoft.Extensions.Logging
Imports Xunit
Imports DataWarehouse.Api.Middleware
Imports DataWarehouse.Api.Router

Namespace Router

    ''' <summary>Runs the real middleware pipeline on an in-memory TestServer (no DB).</summary>
    Public Module TestApp

        ''' <summary>
        ''' Builds the app with AppRouter, then lets the test map extra endpoints
        ''' (e.g. one that throws) before starting it.
        ''' </summary>
        Public Async Function StartAsync(Optional mapExtra As Action(Of WebApplication) = Nothing) As Task(Of WebApplication)
            Dim builder = WebApplication.CreateBuilder()
            builder.WebHost.UseTestServer()
            builder.Logging.ClearProviders()
            AppRouter.AddServices(builder.Services)

            Dim app = builder.Build()
            AppRouter.Configure(app)
            mapExtra?.Invoke(app)
            Await app.StartAsync()
            Return app
        End Function

        ''' <summary>Starts the app with one extra endpoint at path, for any method.</summary>
        Public Function StartWithEndpointAsync(path As String, handler As RequestDelegate) As Task(Of WebApplication)
            Return StartAsync(Sub(a) a.Map(path, handler))
        End Function

        ''' <summary>Starts the app with an endpoint at path that throws ex.</summary>
        Public Function StartThrowingAsync(path As String, ex As Exception) As Task(Of WebApplication)
            Return StartWithEndpointAsync(path, Function(ctx) Task.FromException(ex))
        End Function

        Public Async Function ReadJsonAsync(response As HttpResponseMessage) As Task(Of JsonElement)
            Return Await response.Content.ReadFromJsonAsync(Of JsonElement)()
        End Function

        ''' <summary>
        ''' Asserts the spec 5 error body {"code","message","total":0,"totalError":0,"data":[]},
        ''' JSON content type and the X-Request-Id header.
        ''' </summary>
        Public Async Function AssertErrorBodyAsync(response As HttpResponseMessage, status As Integer, message As String) As Task
            Assert.Equal(status, CInt(response.StatusCode))
            Assert.Equal("application/json", response.Content.Headers.ContentType.MediaType)
            Assert.True(response.Headers.Contains(RequestIdMiddleware.HeaderName))

            Dim body = Await ReadJsonAsync(response)
            Assert.Equal(status, body.GetProperty("code").GetInt32())
            Assert.Equal(message, body.GetProperty("message").GetString())
            Assert.Equal(0, body.GetProperty("total").GetInt32())
            Assert.Equal(0, body.GetProperty("totalError").GetInt32())
            Assert.Equal(0, body.GetProperty("data").GetArrayLength())
        End Function

    End Module

End Namespace
