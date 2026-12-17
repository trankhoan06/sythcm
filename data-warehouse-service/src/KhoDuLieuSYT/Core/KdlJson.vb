Imports System.Globalization
Imports System.IO
Imports Newtonsoft.Json

' Serializer riêng tạo bằng JsonSerializer.Create: không bị JsonConvert.DefaultSettings của HIS
' (camelCase, TypeNameHandling...) làm đổi tên trường hay body gửi đi.
Friend Module KdlJson

    ' null được gửi đúng là null (mục 5.1); số Decimal ghi gọn (1 chứ không phải 1.0).
    Private ReadOnly Writer As JsonSerializer = JsonSerializer.Create(New JsonSerializerSettings With {
        .NullValueHandling = NullValueHandling.Include,
        .Converters = New List(Of JsonConverter) From {New CompactDecimalConverter()}
    })

    ' Giữ nguyên giá trị server trả: không tự đổi chuỗi ngày thành DateTime.
    ' null trong response bỏ qua, giữ list/dictionary rỗng khởi tạo sẵn (DATA, KEY, ERRORS không bao giờ Nothing).
    Private ReadOnly Reader As JsonSerializer = JsonSerializer.Create(New JsonSerializerSettings With {
        .NullValueHandling = NullValueHandling.Ignore,
        .DateParseHandling = DateParseHandling.None,
        .FloatParseHandling = FloatParseHandling.Decimal
    })

    Friend Function SerializeData(records As IList(Of clsKDLBase)) As String
        Return Serialize(New Dictionary(Of String, Object) From {{"data", records}})
    End Function

    Friend Function Serialize(value As Object) As String
        Using sw As New StringWriter(CultureInfo.InvariantCulture)
            Writer.Serialize(sw, value)
            Return sw.ToString()
        End Using
    End Function

    Friend Function ParseAccessToken(body As String) As String
        Return Deserialize(Of TokenResponse)(body)?.AccessToken
    End Function

    ' Response không phải JSON (ví dụ trang lỗi của proxy) vẫn trả về: CODE = HTTP status, MESSAGE = nội dung.
    Friend Function ParseKetQua(phanHoi As HttpPhanHoi) As clsKetQua
        Dim ketQua = Deserialize(Of clsKetQua)(phanHoi.Body)
        If ketQua Is Nothing Then ketQua = New clsKetQua With {.CODE = phanHoi.Status, .MESSAGE = phanHoi.Body}
        ketQua.HTTP_STATUS = phanHoi.Status
        ketQua.RAW_RESPONSE = phanHoi.Body
        Return ketQua
    End Function

    ' Nothing khi body rỗng hoặc không phải JSON đúng dạng.
    Private Function Deserialize(Of T As Class)(body As String) As T
        If String.IsNullOrEmpty(body) Then Return Nothing
        Try
            Using sr As New StringReader(body), jr As New JsonTextReader(sr)
                Return Reader.Deserialize(Of T)(jr)
            End Using
        Catch ex As JsonException
            Return Nothing
        End Try
    End Function

End Module

Friend NotInheritable Class TokenResponse
    <JsonProperty("access_token")>
    Public Property AccessToken As String
End Class

Friend NotInheritable Class CompactDecimalConverter
    Inherits JsonConverter

    Public Overrides ReadOnly Property CanRead As Boolean
        Get
            Return False
        End Get
    End Property

    Public Overrides Function CanConvert(objectType As Type) As Boolean
        Return objectType Is GetType(Decimal) OrElse objectType Is GetType(Decimal?)
    End Function

    Public Overrides Sub WriteJson(writer As JsonWriter, value As Object, serializer As JsonSerializer)
        If value Is Nothing Then
            writer.WriteNull()
            Return
        End If
        writer.WriteRawValue(CDec(value).ToString("0.############################", CultureInfo.InvariantCulture))
    End Sub

    Public Overrides Function ReadJson(reader As JsonReader, objectType As Type, existingValue As Object,
                                       serializer As JsonSerializer) As Object
        Throw New NotSupportedException()
    End Function

End Class
