Imports System.Globalization
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text

''' <summary>Lấy token và gửi request. Cấu hình đọc từ file .env (xem .env.example).</summary>
Public NotInheritable Class clsAPI

    Private Const EndpointToken As String = "/auth/token"

    Private Const TimeoutMacDinhGiay As Integer = 100

    Friend Shared Property DuongDanEnv As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".env")
    Friend Shared Property Transport As IHttpTransport = New WebRequestTransport()

    Private Shared ReadOnly TokenLock As New Object()
    Private Shared _token As String
    Private Shared _tokenCuaTaiKhoan As String

    Private Sub New()
    End Sub

    ''' <summary>Bỏ token đang giữ; lần gửi sau sẽ lấy token mới.</summary>
    Public Shared Sub XOA_TOKEN()
        SyncLock TokenLock
            _token = Nothing
        End SyncLock
    End Sub

    Friend Shared Function Send(endpoint As String, records As IList(Of clsKDLBase)) As clsKetQua
        Dim ketNoi = DocCauHinh()
        Dim body = KdlJson.SerializeData(records)
        Dim loi As clsKetQua = Nothing
        Dim token = GetToken(ketNoi, Nothing, loi)
        If token Is Nothing Then Return loi

        Dim ketQua = Post(ketNoi, endpoint, token, body)
        If ketQua.HTTP_STATUS <> 401 Then Return ketQua

        ' Token hết hạn thì lấy lại rồi gửi lại một lần
        token = GetToken(ketNoi, token, loi)
        If token Is Nothing Then Return loi
        Return Post(ketNoi, endpoint, token, body)
    End Function

    Private Shared Function GetToken(ketNoi As KetNoi, tokenBiTuChoi As String, ByRef loi As clsKetQua) As String
        SyncLock TokenLock
            If _token IsNot Nothing AndAlso _token <> tokenBiTuChoi AndAlso _tokenCuaTaiKhoan = ketNoi.TaiKhoan Then
                Return _token
            End If

            Dim body = KdlJson.Serialize(New Dictionary(Of String, String) From {
                {"username", ketNoi.Username},
                {"password", ketNoi.Password}
            })
            Dim phanHoi = Transport.Post(ketNoi.BaseUrl & EndpointToken, Nothing, body, ketNoi.TimeoutMs)
            Dim token = If(phanHoi.Status = 200, KdlJson.ParseAccessToken(phanHoi.Body), Nothing)
            If String.IsNullOrEmpty(token) Then
                _token = Nothing
                loi = KdlJson.ParseKetQua(phanHoi)
                Return Nothing
            End If

            _token = token
            _tokenCuaTaiKhoan = ketNoi.TaiKhoan
            Return token
        End SyncLock
    End Function

    ' Đọc lại mỗi lần gửi, sửa .env không cần mở lại HIS
    Private Shared Function DocCauHinh() As KetNoi
        Dim env = DotEnv.Doc(DuongDanEnv)

        Dim baseUrl = env.LayBatBuoc("KDL_BASE_URL").Trim().TrimEnd("/"c)
        Dim diaChi As Uri = Nothing
        ' Chỉ cho http với localhost
        If Not Uri.TryCreate(baseUrl, UriKind.Absolute, diaChi) OrElse
            Not (diaChi.Scheme = Uri.UriSchemeHttps OrElse (diaChi.Scheme = Uri.UriSchemeHttp AndAlso diaChi.IsLoopback)) Then
            Throw New InvalidOperationException("KDL_BASE_URL phải là địa chỉ https:// đầy đủ.")
        End If

        Dim timeoutGiay = TimeoutMacDinhGiay
        Dim timeoutText = env.Lay("KDL_TIMEOUT_GIAY")
        If Not String.IsNullOrWhiteSpace(timeoutText) AndAlso
            (Not Integer.TryParse(timeoutText.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, timeoutGiay) OrElse
             timeoutGiay <= 0 OrElse timeoutGiay > 3600) Then
            Throw New InvalidOperationException("KDL_TIMEOUT_GIAY phải là số giây từ 1 đến 3600.")
        End If

        Return New KetNoi(baseUrl, env.LayBatBuoc("KDL_USERNAME"), env.LayBatBuoc("KDL_PASSWORD"), timeoutGiay * 1000)
    End Function

    Private Shared Function Post(ketNoi As KetNoi, endpoint As String, token As String, body As String) As clsKetQua
        Return KdlJson.ParseKetQua(Transport.Post(ketNoi.BaseUrl & endpoint, token, body, ketNoi.TimeoutMs))
    End Function

    ' SHA256Managed bị lỗi khi Windows bật FIPS
    Private Shared Function TaoSha256() As SHA256
#If NETFRAMEWORK Then
        Return New SHA256CryptoServiceProvider()
#Else
        Return SHA256.Create()
#End If
    End Function

    Private NotInheritable Class KetNoi
        Public Sub New(baseUrl As String, username As String, password As String, timeoutMs As Integer)
            Me.BaseUrl = baseUrl
            Me.Username = username
            Me.Password = password
            Me.TimeoutMs = timeoutMs
        End Sub

        Public ReadOnly Property BaseUrl As String
        Public ReadOnly Property Username As String
        Public ReadOnly Property Password As String
        Public ReadOnly Property TimeoutMs As Integer

        ' Lưu hash, không giữ mật khẩu gốc
        Public ReadOnly Property TaiKhoan As String
            Get
                Using sha = TaoSha256()
                    Dim bytes = Encoding.UTF8.GetBytes(BaseUrl & vbLf & Username & vbLf & Password)
                    Return Convert.ToBase64String(sha.ComputeHash(bytes))
                End Using
            End Get
        End Property
    End Class

End Class
