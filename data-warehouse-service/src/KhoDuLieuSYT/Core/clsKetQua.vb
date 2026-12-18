Imports Newtonsoft.Json

''' <summary>Kết quả Kho dữ liệu trả về.</summary>
Public Class clsKetQua

    ''' <summary>True khi Kho nhận hết: HTTP 200, totalError = 0, total &gt; 0.</summary>
    <JsonIgnore>
    Public ReadOnly Property THANH_CONG As Boolean
        Get
            Return HTTP_STATUS = 200 AndAlso TOTAL_ERROR = 0 AndAlso TOTAL > 0
        End Get
    End Property

    ''' <summary>HTTP status.</summary>
    <JsonIgnore>
    Public Property HTTP_STATUS As Integer

    ''' <summary>Body response gốc.</summary>
    <JsonIgnore>
    Public Property RAW_RESPONSE As String

    ''' <summary>Mã kết quả.</summary>
    <JsonProperty("code")>
    Public Property CODE As Integer

    ''' <summary>Mô tả kết quả.</summary>
    <JsonProperty("message")>
    Public Property MESSAGE As String

    ''' <summary>Số bản ghi đã nhận.</summary>
    <JsonProperty("total")>
    Public Property TOTAL As Integer

    ''' <summary>Số bản ghi bị từ chối.</summary>
    <JsonProperty("totalError")>
    Public Property TOTAL_ERROR As Integer

    ''' <summary>Các bản ghi bị từ chối.</summary>
    <JsonProperty("data")>
    Public Property DATA As New List(Of clsBanGhiLoi)

End Class

''' <summary>Bản ghi bị từ chối.</summary>
Public Class clsBanGhiLoi

    ''' <summary>Vị trí trong mảng data gửi lên, bắt đầu từ 1.</summary>
    <JsonProperty("stt")>
    Public Property STT As Integer

    ''' <summary>Giá trị các trường khóa.</summary>
    <JsonProperty("key")>
    Public Property KEY As New Dictionary(Of String, Object)

    ''' <summary>Các lỗi gộp thành một chuỗi.</summary>
    <JsonProperty("message")>
    Public Property MESSAGE As String

    ''' <summary>Số lỗi.</summary>
    <JsonProperty("errorCount")>
    Public Property ERROR_COUNT As Integer

    ''' <summary>Lỗi từng trường.</summary>
    <JsonProperty("errors")>
    Public Property ERRORS As New List(Of clsLoiTruong)

End Class

''' <summary>Lỗi của một trường.</summary>
Public Class clsLoiTruong

    ''' <summary>Tên trường.</summary>
    <JsonProperty("field")>
    Public Property FIELD As String

    ''' <summary>Tên hiển thị của trường.</summary>
    <JsonProperty("fieldName")>
    Public Property FIELD_NAME As String

    ''' <summary>REQUIRED, DATA_TYPE, FORMAT hoặc RECORD.</summary>
    <JsonProperty("rule")>
    Public Property RULE As String

    ''' <summary>Giá trị đã gửi.</summary>
    <JsonProperty("value")>
    Public Property VALUE As Object

    ''' <summary>Mô tả lỗi.</summary>
    <JsonProperty("message")>
    Public Property MESSAGE As String

End Class
