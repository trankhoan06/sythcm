Imports System.Globalization
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text

''' <summary>
''' Access Token và gửi request (mục 7 tài liệu đặc tả). Địa chỉ API, tài khoản, mật khẩu đọc từ file .env
''' đặt cùng thư mục file chạy của HIS (xem .env.example): KDL_BASE_URL, KDL_USERNAME, KDL_PASSWORD,
''' KDL_TIMEOUT_GIAY (không bắt buộc, mặc định 100 giây).
''' Token được giữ lại dùng chung; khi API dữ liệu trả 401 (token hết hạn) sẽ tự lấy token mới và gửi lại một lần.
''' </summary>
Public NotInheritable Class clsAPI

    Private Const EndpointToken As String = "/auth/token"

    Private Const TimeoutMacDinhGiay As Integer = 100

    Friend Shared Property DuongDanEnv As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".env")
    Friend Shared Property Transport As IHttpTransport = New WebRequestTransport()

    Private Shared ReadOnly TokenLock As New Object()
    Private Shared _token As String
    ' Token cấp cho tài khoản nào: sửa .env sang địa chỉ/tài khoản khác thì lấy token mới.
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

        ' Mục 5.4 / 7.4: 401 thì lấy lại token rồi gửi lại.
        token = GetToken(ketNoi, token, loi)
        If token Is Nothing Then Return loi
        Return Post(ketNoi, endpoint, token, body)
    End Function

    ' tokenBiTuChoi: token server vừa trả 401, bắt buộc lấy token khác. Trả Nothing và gán loi khi lấy token thất bại.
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

    ' Đọc .env mỗi lượt gửi: sửa file không cần khởi động lại HIS.
    Private Shared Function DocCauHinh() As KetNoi
        Dim env = DotEnv.Doc(DuongDanEnv)

        Dim baseUrl = env.LayBatBuoc("KDL_BASE_URL").Trim().TrimEnd("/"c)
        Dim diaChi As Uri = Nothing
        ' Mục 2 tài liệu: chỉ HTTPS, không truyền dữ liệu thật qua HTTP. http chỉ cho phép với localhost (thử nghiệm).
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

    ' .NET Framework 4.5-4.7.2: SHA256.Create() trả SHA256Managed, bị chặn khi Windows bật chính sách FIPS.
    ' SHA256CryptoServiceProvider dùng thư viện mã hoá của Windows, chạy được cả khi bật FIPS.
    Private Shared Function TaoSha256() As SHA256
#If NETFRAMEWORK Then
        Return New SHA256CryptoServiceProvider()
#Else
        Return SHA256.Create()
#End If
    End Function

    ' Cấu hình đọc một lần cho cả lượt gửi, để token và dữ liệu luôn đi cùng một tài khoản, một địa chỉ.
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

        ' Dấu vân tay SHA-256 của địa chỉ + tài khoản + mật khẩu: so được tài khoản mà không giữ mật khẩu trong biến Shared.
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
