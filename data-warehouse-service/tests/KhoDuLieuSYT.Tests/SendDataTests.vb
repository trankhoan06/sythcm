Imports Xunit

' clsAPI dùng biến Shared nên chạy tuần tự
<Assembly: CollectionBehavior(DisableTestParallelization:=True)>

Public Class SendDataTests

    Private NotInheritable Class FakeTransport
        Implements IHttpTransport

        Public ReadOnly Requests As New List(Of (Url As String, Token As String, Body As String))
        Public ReadOnly Responses As New Queue(Of HttpPhanHoi)

        Public Function Post(url As String, accessToken As String, body As String, timeoutMs As Integer) As HttpPhanHoi _
            Implements IHttpTransport.Post
            Requests.Add((url, accessToken, body))
            Return Responses.Dequeue()
        End Function
    End Class

    Private Shared Function Setup() As FakeTransport
        Dim fake As New FakeTransport()
        clsAPI.Transport = fake
        Dim env = IO.Path.Combine(IO.Path.GetTempPath(), "kdl-test-" & Guid.NewGuid().ToString("N") & ".env")
        IO.File.WriteAllText(env, "# test" & vbLf & "KDL_BASE_URL='https://kdl.test/'" & vbLf & "KDL_USERNAME=user" & vbLf & "KDL_PASSWORD=pass" & vbLf)
        clsAPI.DuongDanEnv = env
        clsAPI.XOA_TOKEN()
        Return fake
    End Function

    Private Const TokenOk As String = "{""access_token"":""T1"",""token_type"":""Bearer"",""expires_in"":10800}"

    <Fact>
    Public Sub SendData_LayTokenRoiGuiDungFormat()
        Dim fake = Setup()
        fake.Responses.Enqueue(New HttpPhanHoi(200, TokenOk))
        fake.Responses.Enqueue(New HttpPhanHoi(200, "{""code"":200,""message"":""Thành công"",""total"":1,""totalError"":0,""data"":[]}"))

        Dim hoSo As New clsHoSoSucKhoe With {.MA_BN = "BN01", .GIOI_TINH = 1}
        Dim ketQua = hoSo.SEND_DATA()

        Assert.Equal(200, ketQua.HTTP_STATUS)
        Assert.Equal(1, ketQua.TOTAL)
        Assert.True(ketQua.THANH_CONG)
        Assert.Equal("https://kdl.test/auth/token", fake.Requests(0).Url)
        Assert.Equal("https://kdl.test/api/v1/electronic-health-records", fake.Requests(1).Url)
        Assert.Equal("T1", fake.Requests(1).Token)
        ' Trường không gán gửi null, số không có .0
        Assert.Contains("""MA_BN"":""BN01""", fake.Requests(1).Body)
        Assert.Contains("""GIOI_TINH"":1,", fake.Requests(1).Body)
        Assert.Contains("""MA_CSKCB"":null", fake.Requests(1).Body)
        Assert.DoesNotContain("ENDPOINT", fake.Requests(1).Body)
    End Sub

    <Fact>
    Public Sub SendData_401_LayLaiTokenVaGuiLai()
        Dim fake = Setup()
        fake.Responses.Enqueue(New HttpPhanHoi(200, TokenOk))
        fake.Responses.Enqueue(New HttpPhanHoi(401, "{""code"":401,""message"":""Token hết hạn"",""total"":0,""data"":[]}"))
        fake.Responses.Enqueue(New HttpPhanHoi(200, TokenOk.Replace("T1", "T2")))
        fake.Responses.Enqueue(New HttpPhanHoi(200, "{""code"":200,""message"":""Thành công"",""total"":1,""totalError"":0,""data"":[]}"))

        Dim ketQua = New clsHoSoSucKhoe().SEND_DATA()

        Assert.Equal(200, ketQua.HTTP_STATUS)
        Assert.Equal("T2", fake.Requests(3).Token)
    End Sub

    <Fact>
    Public Sub SendData_TraNguyenLoiCuaServer()
        Dim fake = Setup()
        fake.Responses.Enqueue(New HttpPhanHoi(200, TokenOk))
        fake.Responses.Enqueue(New HttpPhanHoi(400,
            "{""code"":400,""message"":""Không tiếp nhận được bản ghi nào (0/1 bản ghi)"",""total"":0,""totalError"":1," &
            """data"":[{""stt"":1,""key"":{},""message"":""m"",""errorCount"":1,""errors"":[{""field"":""GIOI_TINH""," &
            """fieldName"":""Giới tính"",""rule"":""DATA_TYPE"",""value"":""Nam"",""message"":""m""}]}]}"))

        Dim ketQua = New clsHoSoSucKhoe().SEND_DATA()

        Assert.Equal(400, ketQua.CODE)
        Assert.False(ketQua.THANH_CONG)
        Assert.Equal(1, ketQua.TOTAL_ERROR)
        Assert.Equal("GIOI_TINH", ketQua.DATA(0).ERRORS(0).FIELD)
        Assert.Equal("DATA_TYPE", ketQua.DATA(0).ERRORS(0).RULE)
    End Sub

    <Fact>
    Public Sub SendData_ThieuMatKhauTrongEnv_BaoTenBien()
        Setup()
        IO.File.WriteAllText(clsAPI.DuongDanEnv, "KDL_BASE_URL=https://kdl.test" & vbLf & "KDL_USERNAME=user" & vbLf)

        Dim ex = Assert.Throws(Of InvalidOperationException)(Function() New clsHoSoSucKhoe().SEND_DATA())

        Assert.Contains("KDL_PASSWORD", ex.Message)
    End Sub

    <Fact>
    Public Sub SendData_SaiMatKhau_TraLoi401KhongThanhCong()
        Dim fake = Setup()
        fake.Responses.Enqueue(New HttpPhanHoi(401, "{""code"":401,""message"":""Sai tài khoản"",""total"":0,""data"":[]}"))

        Dim ketQua = New clsHoSoSucKhoe().SEND_DATA()

        Assert.Equal(401, ketQua.HTTP_STATUS)
        Assert.False(ketQua.THANH_CONG)
        Assert.Single(fake.Requests)
    End Sub

    <Fact>
    Public Sub DotEnv_ExportChuThichNgoacKep()
        Dim env = IO.Path.Combine(IO.Path.GetTempPath(), "kdl-test-" & Guid.NewGuid().ToString("N") & ".env")
        IO.File.WriteAllText(env, "export KDL_BASE_URL=https://a.test # ghi chú" & vbLf & "KDL_USERNAME='u#1' # x" & vbLf & "KDL_PASSWORD=p#2" & vbLf)

        Dim doc = DotEnv.Doc(env)

        Assert.Equal("https://a.test", doc.Lay("KDL_BASE_URL"))
        Assert.Equal("u#1", doc.Lay("KDL_USERNAME"))
        Assert.Equal("p#2", doc.Lay("KDL_PASSWORD"))
    End Sub

    <Fact>
    Public Sub DotEnv_NgoacKhongDong_BaoLoiKhongInGiaTri()
        Dim env = IO.Path.Combine(IO.Path.GetTempPath(), "kdl-test-" & Guid.NewGuid().ToString("N") & ".env")
        IO.File.WriteAllText(env, "KDL_PASSWORD=""bimat" & vbLf)

        Dim ex = Assert.Throws(Of InvalidOperationException)(Function() DotEnv.Doc(env))

        Assert.Contains("Dòng 1", ex.Message)
        Assert.DoesNotContain("bimat", ex.Message)
    End Sub

    <Fact>
    Public Sub SendData_BaseUrlHttp_BiTuChoi()
        Dim fake = Setup()
        IO.File.WriteAllText(clsAPI.DuongDanEnv, "KDL_BASE_URL=http://dw.medinet.org.vn" & vbLf & "KDL_USERNAME=user" & vbLf & "KDL_PASSWORD=pass" & vbLf)

        Dim ex = Assert.Throws(Of InvalidOperationException)(Function() New clsHoSoSucKhoe().SEND_DATA())

        Assert.Contains("https", ex.Message)
        Assert.Empty(fake.Requests)
    End Sub

    <Fact>
    Public Sub SendData_NhieuBanGhi_GuiMotRequest()
        Dim fake = Setup()
        fake.Responses.Enqueue(New HttpPhanHoi(200, TokenOk))
        fake.Responses.Enqueue(New HttpPhanHoi(200, "{""code"":200,""message"":""Thành công"",""total"":2,""totalError"":0,""data"":[]}"))
        Dim baoCao As New List(Of clsBenhTatTuVong) From {
            New clsBenhTatTuVong With {.MA_ICD10 = "A00", .TRANG_THAI = 2},
            New clsBenhTatTuVong With {.MA_ICD10 = "A01", .TRANG_THAI = 2}
        }

        Dim ketQua = clsBenhTatTuVong.SEND_DATA(baoCao)

        Assert.True(ketQua.THANH_CONG)
        Assert.Equal(2, fake.Requests.Count)
        Assert.Equal("https://kdl.test/api/v1/morbidity-mortality", fake.Requests(1).Url)
        Dim data = Newtonsoft.Json.Linq.JObject.Parse(fake.Requests(1).Body)("data")
        Assert.Equal(2, data.Count())
        Assert.Equal("A01", CStr(data(1)("MA_ICD10")))
    End Sub

    <Fact>
    Public Sub SendData_NhieuBanGhi_RongHoacCoNothing_BaoLoi()
        Dim fake = Setup()

        Assert.Throws(Of ArgumentException)(Function() clsBenhTatTuVong.SEND_DATA(New List(Of clsBenhTatTuVong) From {Nothing}))
        Assert.Throws(Of ArgumentException)(Function() clsBenhTatTuVong.SEND_DATA(New List(Of clsBenhTatTuVong)))
        Assert.Empty(fake.Requests)
    End Sub

End Class
