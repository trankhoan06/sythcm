Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.TestHost
Imports Xunit
Imports DataWarehouse.Api.HandleError
Imports DataWarehouse.Api.Tests.Router
Imports DataWarehouse.Api.Transport.Http

Namespace Transport

    Public Class JsonBodyTests

        ''' <summary>Test endpoint: reads {"data":[...]} and answers with the record count.</summary>
        Private Shared Async Function Echo(ctx As HttpContext) As Task
            Dim records = Await JsonBody.ReadDataAsync(ctx)
            Await ResponseWriter.WriteAsync(ctx, ApiResponse.Success(records.Count))
        End Function

        Private Shared Async Function PostAsync(body As String, contentType As String) As Task(Of HttpResponseMessage)
            Using app = Await TestApp.StartWithEndpointAsync("/echo", AddressOf Echo)
                Dim content As New StringContent(body, Encoding.UTF8)
                content.Headers.ContentType = If(contentType Is Nothing, Nothing,
                                                 Headers.MediaTypeHeaderValue.Parse(contentType))
                Dim response = Await app.GetTestClient().PostAsync("/echo", content)
                Await response.Content.LoadIntoBufferAsync()
                Return response
            End Using
        End Function

        <Fact>
        Public Async Function ValidBody_ReturnsSuccess() As Task
            Dim response = Await PostAsync("{""data"":[{""MA_LK"":""1""},{""MA_LK"":""2""}]}", "application/json")

            Assert.Equal(HttpStatusCode.OK, response.StatusCode)
            Dim body = Await TestApp.ReadJsonAsync(response)
            Assert.Equal(200, body.GetProperty("code").GetInt32())
            Assert.Equal(Messages.Success, body.GetProperty("message").GetString())
            Assert.Equal(2, body.GetProperty("total").GetInt32())
            Assert.Equal(0, body.GetProperty("totalError").GetInt32())
        End Function

        <Theory>
        <InlineData("text/plain")>
        <InlineData("application/json; charset=foo")>
        <InlineData("application/json; charset=utf-7")>
        <InlineData(Nothing)>
        Public Async Function WrongContentType_Returns415(contentType As String) As Task
            Dim response = Await PostAsync("{""data"":[]}", contentType)
            Await TestApp.AssertErrorBodyAsync(response, 415, Messages.UnsupportedMediaType)
        End Function

        <Fact>
        Public Async Function WrongValueType_IsLeftToRecordValidation() As Task
            ' GIOI_TINH must be an integer, but the batch is still read: the
            ' module reports it as a DATA_TYPE error for that one record.
            Dim response = Await PostAsync("{""data"":[{""GIOI_TINH"":""Nam""},{""GIOI_TINH"":1}]}", "application/json")

            Assert.Equal(HttpStatusCode.OK, response.StatusCode)
            Dim body = Await TestApp.ReadJsonAsync(response)
            Assert.Equal(2, body.GetProperty("total").GetInt32())
        End Function

        <Fact>
        Public Async Function MalformedJson_Returns400() As Task
            Dim response = Await PostAsync("{""data"":[", "application/json")
            Await TestApp.AssertErrorBodyAsync(response, 400, Messages.MalformedJson)
        End Function

        <Theory>
        <InlineData("{}")>
        <InlineData("{""data"":null}")>
        <InlineData("null")>
        Public Async Function MissingDataArray_Returns400(json As String) As Task
            Dim response = Await PostAsync(json, "application/json")
            Await TestApp.AssertErrorBodyAsync(response, 400, Messages.MissingDataArray)
        End Function

    End Class

End Namespace
