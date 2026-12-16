Imports System.Linq
Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Http.Timeouts
Imports Microsoft.AspNetCore.TestHost
Imports Xunit
Imports DataWarehouse.Api.Config
Imports DataWarehouse.Api.HandleError
Imports DataWarehouse.Api.Middleware

Namespace Router

    Public Class AppRouterTests

        Private Shared Function JsonContent() As StringContent
            Return New StringContent("{}", Encoding.UTF8, "application/json")
        End Function

        <Fact>
        Public Async Function Health_ReturnsOkWithServiceAndRequestId() As Task
            Using app = Await TestApp.StartAsync()
                Dim response = Await app.GetTestClient().GetAsync("/health")

                Assert.Equal(HttpStatusCode.OK, response.StatusCode)
                Dim body = Await TestApp.ReadJsonAsync(response)
                Assert.Equal("ok", body.GetProperty("status").GetString())
                Assert.Equal(AppConfiguration.ServiceName, body.GetProperty("service").GetString())
                Assert.Equal(response.Headers.GetValues(RequestIdMiddleware.HeaderName).Single(),
                             body.GetProperty("req_id").GetString())
            End Using
        End Function

        <Fact>
        Public Async Function RequestId_ValidInboundIdIsEchoed() As Task
            Using app = Await TestApp.StartAsync()
                Dim request As New HttpRequestMessage(HttpMethod.Get, "/health")
                request.Headers.Add(RequestIdMiddleware.HeaderName, "abc-123.x:y_z")

                Dim response = Await app.GetTestClient().SendAsync(request)

                Assert.Equal("abc-123.x:y_z", response.Headers.GetValues(RequestIdMiddleware.HeaderName).Single())
            End Using
        End Function

        <Fact>
        Public Async Function RequestId_InvalidInboundIdIsReplaced() As Task
            Using app = Await TestApp.StartAsync()
                Dim request As New HttpRequestMessage(HttpMethod.Get, "/health")
                request.Headers.TryAddWithoutValidation(RequestIdMiddleware.HeaderName, "bad id <script>")

                Dim response = Await app.GetTestClient().SendAsync(request)

                Dim echoed = response.Headers.GetValues(RequestIdMiddleware.HeaderName).Single()
                Assert.NotEqual("bad id <script>", echoed)
                Assert.True(Guid.TryParse(echoed, Nothing))
            End Using
        End Function

        <Fact>
        Public Async Function UnknownRoute_Returns404Body() As Task
            Using app = Await TestApp.StartAsync()
                Dim response = Await app.GetTestClient().GetAsync("/api/v1/khong-ton-tai")
                Await TestApp.AssertErrorBodyAsync(response, 404, Messages.NotFound)
            End Using
        End Function

        <Fact>
        Public Async Function WrongMethod_Returns405Body() As Task
            Using app = Await TestApp.StartAsync()
                Dim response = Await app.GetTestClient().PostAsync("/health", JsonContent())
                Await TestApp.AssertErrorBodyAsync(response, 405, Messages.MethodNotAllowed)
                Assert.Contains("GET", response.Content.Headers.Allow)
            End Using
        End Function

        <Fact>
        Public Async Function UnhandledException_Returns500WithoutInternalDetails() As Task
            Using app = Await TestApp.StartThrowingAsync("/boom", New InvalidOperationException("secret detail"))
                Dim response = Await app.GetTestClient().GetAsync("/boom")

                Await TestApp.AssertErrorBodyAsync(response, 500, Messages.Internal)
                Assert.DoesNotContain("secret detail", Await response.Content.ReadAsStringAsync())
            End Using
        End Function

        <Fact>
        Public Async Function BodyTooLarge_Returns413() As Task
            Dim tooLarge As New BadHttpRequestException("Request body too large.", StatusCodes.Status413PayloadTooLarge)
            Using app = Await TestApp.StartThrowingAsync("/big", tooLarge)
                Dim response = Await app.GetTestClient().PostAsync("/big", JsonContent())
                Await TestApp.AssertErrorBodyAsync(response, 413, Messages.PayloadTooLarge)
            End Using
        End Function

        <Fact>
        Public Async Function RequestTimeout_Returns503Body() As Task
            Using app = Await TestApp.StartAsync(
                Sub(a As WebApplication)
                    Dim slow = a.MapGet("/slow", New RequestDelegate(
                        Function(ctx As HttpContext) Task.Delay(TimeSpan.FromSeconds(10), ctx.RequestAborted)))
                    slow.WithRequestTimeout(New RequestTimeoutPolicy With {
                        .Timeout = TimeSpan.FromMilliseconds(50),
                        .TimeoutStatusCode = StatusCodes.Status503ServiceUnavailable
                    })
                End Sub)

                Dim response = Await app.GetTestClient().GetAsync("/slow")

                Await TestApp.AssertErrorBodyAsync(response, 503, Messages.ServiceUnavailable)
            End Using
        End Function

        <Fact>
        Public Async Function ValidationError_ReturnsRecordErrors() As Task
            Dim records = {
                New RecordError With {
                    .Stt = 1,
                    .Errors = {New FieldError With {
                        .Field = "GIOI_TINH", .FieldName = "Giới tính", .Rule = ValidationRules.DataType,
                        .Value = "Nam", .Message = "Giới tính ""Nam"" phải là số nguyên"}}.ToList()
                }
            }
            Using app = Await TestApp.StartThrowingAsync("/invalid", AppError.NoValidRecord(1, records))
                Dim response = Await app.GetTestClient().PostAsync("/invalid", JsonContent())

                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode)
                Dim body = Await TestApp.ReadJsonAsync(response)
                Assert.Equal("Không tiếp nhận được bản ghi nào (0/1 bản ghi)", body.GetProperty("message").GetString())
                Assert.Equal(1, body.GetProperty("totalError").GetInt32())
                Dim record = body.GetProperty("data")(0)
                Assert.Equal(1, record.GetProperty("stt").GetInt32())
                Assert.Equal("Giới tính ""Nam"" phải là số nguyên", record.GetProperty("message").GetString())
                Assert.Equal(1, record.GetProperty("errorCount").GetInt32())
                Dim fieldErr = record.GetProperty("errors")(0)
                Assert.Equal("GIOI_TINH", fieldErr.GetProperty("field").GetString())
                Assert.Equal("DATA_TYPE", fieldErr.GetProperty("rule").GetString())
                Assert.Equal("Nam", fieldErr.GetProperty("value").GetString())
            End Using
        End Function

    End Class

End Namespace
