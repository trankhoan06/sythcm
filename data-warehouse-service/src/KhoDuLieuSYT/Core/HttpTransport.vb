Imports System.IO
Imports System.Net
Imports System.Net.Security
Imports System.Security.Cryptography.X509Certificates
Imports System.Text

Friend NotInheritable Class HttpPhanHoi
    Public Sub New(status As Integer, body As String)
        Me.Status = status
        Me.Body = body
    End Sub

    Public ReadOnly Property Status As Integer
    Public ReadOnly Property Body As String
End Class

Friend Interface IHttpTransport
    ' accessToken = Nothing: không gửi header Authorization (API lấy token).
    Function Post(url As String, accessToken As String, body As String, timeoutMs As Integer) As HttpPhanHoi
End Interface

' HttpWebRequest chạy đồng bộ, không dính deadlock khi HIS (WinForms) gọi từ luồng giao diện.
Friend NotInheritable Class WebRequestTransport
    Implements IHttpTransport

    Private Shared ReadOnly Utf8 As New UTF8Encoding(False)

#If NETFRAMEWORK Then
    Shared Sub New()
        ' HIS build cho .NET Framework 4.5-4.6 mặc định chỉ có SSL3/TLS 1.0: bổ sung TLS 1.2 (giữ các giao thức đang bật).
        ' Giá trị 0 (SystemDefault, HIS build cho 4.7+) để hệ điều hành tự chọn: không đụng tới, tránh ép cả HIS chỉ còn TLS 1.2.
        If CInt(ServicePointManager.SecurityProtocol) <> 0 Then
            ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol Or SecurityProtocolType.Tls12
        End If
    End Sub
#End If

    ' Mọi lỗi mạng (kể cả đứt kết nối giữa chừng khi đang đọc/ghi body) đều ra WebException,
    ' đúng như SEND_DATA mô tả, để HIS chỉ cần bắt một loại.
    Public Function Post(url As String, accessToken As String, body As String, timeoutMs As Integer) As HttpPhanHoi _
        Implements IHttpTransport.Post
        Try
            Return Gui(url, accessToken, body, timeoutMs)
        Catch ex As IOException
            Throw New WebException("Mất kết nối tới Kho dữ liệu khi đang gửi/nhận dữ liệu.", ex)
        End Try
    End Function

    Private Shared Function ChungChiHopLe(sender As Object, certificate As X509Certificate, chain As X509Chain,
                                          sslPolicyErrors As SslPolicyErrors) As Boolean
        Return sslPolicyErrors = SslPolicyErrors.None
    End Function

    Private Shared Function Gui(url As String, accessToken As String, body As String, timeoutMs As Integer) As HttpPhanHoi
        Dim request = DirectCast(WebRequest.Create(url), HttpWebRequest)
        request.Method = "POST"
        request.ContentType = "application/json; charset=utf-8"
        request.Accept = "application/json"
        ' Không tự đi theo redirect: 3xx có thể đưa body (kể cả mật khẩu) sang địa chỉ http. Trả 3xx về như response thường.
        request.AllowAutoRedirect = False
        ' Tự kiểm tra chứng chỉ cho request này: HIS có đặt ServicePointManager.ServerCertificateValidationCallback
        ' bỏ qua chứng chỉ (cho cổng khác) thì DLL vẫn không gửi mật khẩu, dữ liệu bệnh nhân tới chứng chỉ giả.
        request.ServerCertificateValidationCallback = AddressOf ChungChiHopLe
        request.Timeout = timeoutMs
        request.ReadWriteTimeout = timeoutMs
        If accessToken IsNot Nothing Then request.Headers(HttpRequestHeader.Authorization) = "Bearer " & accessToken

        Dim bytes = Utf8.GetBytes(body)
        request.ContentLength = bytes.Length
        Using stream = request.GetRequestStream()
            stream.Write(bytes, 0, bytes.Length)
        End Using

        Dim response As HttpWebResponse
        Try
            response = DirectCast(request.GetResponse(), HttpWebResponse)
        Catch ex As WebException When TypeOf ex.Response Is HttpWebResponse
            ' 4xx/5xx vẫn có body JSON của Kho dữ liệu: trả về như response bình thường.
            response = DirectCast(ex.Response, HttpWebResponse)
        End Try

        Using response
            Using reader As New StreamReader(response.GetResponseStream(), Utf8)
                Return New HttpPhanHoi(CInt(response.StatusCode), reader.ReadToEnd())
            End Using
        End Using
    End Function

End Class
