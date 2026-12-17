Imports Newtonsoft.Json

''' <summary>
''' Kết quả Kho dữ liệu trả về, giữ nguyên như server gửi (mục 5 tài liệu đặc tả).
''' HTTP 200 vẫn có thể có bản ghi bị từ chối: kiểm tra <see cref="THANH_CONG"/>, chi tiết lỗi ở <see cref="DATA"/>.
''' </summary>
Public Class clsKetQua

    ''' <summary>
    ''' True khi Kho dữ liệu đã tiếp nhận toàn bộ: HTTP 200, totalError = 0 và total &gt; 0.
    ''' Lỗi token (401), dữ liệu không hợp lệ (400), Kho bận (503) hay response lạ đều là False.
    ''' </summary>
    <JsonIgnore>
    Public ReadOnly Property THANH_CONG As Boolean
        Get
            Return HTTP_STATUS = 200 AndAlso TOTAL_ERROR = 0 AndAlso TOTAL > 0
        End Get
    End Property

    ''' <summary>HTTP status thực tế của response (200, 400, 401, 503...).</summary>
    <JsonIgnore>
    Public Property HTTP_STATUS As Integer

    ''' <summary>Nội dung response gốc. Khi response không phải JSON, <see cref="MESSAGE"/> cũng là nội dung này.</summary>
    <JsonIgnore>
    Public Property RAW_RESPONSE As String

    ''' <summary>code: mã kết quả, thường trùng với HTTP status.</summary>
    <JsonProperty("code")>
    Public Property CODE As Integer

    ''' <summary>message: mô tả kết quả.</summary>
    <JsonProperty("message")>
    Public Property MESSAGE As String

    ''' <summary>total: số bản ghi đã được tiếp nhận và ghi vào kho.</summary>
    <JsonProperty("total")>
    Public Property TOTAL As Integer

    ''' <summary>totalError: tổng số bản ghi bị từ chối.</summary>
    <JsonProperty("totalError")>
    Public Property TOTAL_ERROR As Integer

    ''' <summary>data: bản ghi bị từ chối kèm chi tiết lỗi (tối đa 100 bản ghi); rỗng khi tiếp nhận toàn bộ.</summary>
    <JsonProperty("data")>
    Public Property DATA As New List(Of clsBanGhiLoi)

End Class

''' <summary>Một bản ghi bị từ chối (phần tử của data trong response).</summary>
Public Class clsBanGhiLoi

    ''' <summary>stt: vị trí của bản ghi trong mảng data đã gửi, bắt đầu từ 1.</summary>
    <JsonProperty("stt")>
    Public Property STT As Integer

    ''' <summary>key: giá trị các trường khóa của bản ghi (ví dụ MA_GCS) để đối soát.</summary>
    <JsonProperty("key")>
    Public Property KEY As New Dictionary(Of String, Object)

    ''' <summary>message: các lỗi của bản ghi gộp thành một chuỗi.</summary>
    <JsonProperty("message")>
    Public Property MESSAGE As String

    ''' <summary>errorCount: số lỗi của bản ghi.</summary>
    <JsonProperty("errorCount")>
    Public Property ERROR_COUNT As Integer

    ''' <summary>errors: chi tiết lỗi từng trường (tối đa 20 lỗi).</summary>
    <JsonProperty("errors")>
    Public Property ERRORS As New List(Of clsLoiTruong)

End Class

''' <summary>Lỗi của một trường trong bản ghi bị từ chối.</summary>
Public Class clsLoiTruong

    ''' <summary>field: tên trường, ví dụ GIOI_TINH.</summary>
    <JsonProperty("field")>
    Public Property FIELD As String

    ''' <summary>fieldName: tên hiển thị của trường, ví dụ "Giới tính".</summary>
    <JsonProperty("fieldName")>
    Public Property FIELD_NAME As String

    ''' <summary>rule: REQUIRED, DATA_TYPE, FORMAT hoặc RECORD.</summary>
    <JsonProperty("rule")>
    Public Property RULE As String

    ''' <summary>value: giá trị đã gửi.</summary>
    <JsonProperty("value")>
    Public Property VALUE As Object

    ''' <summary>message: mô tả lỗi.</summary>
    <JsonProperty("message")>
    Public Property MESSAGE As String

End Class
