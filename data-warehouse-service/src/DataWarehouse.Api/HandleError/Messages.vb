Namespace HandleError

    ''' <summary>Client-facing messages (Vietnamese), one place for all routes.</summary>
    Public Module Messages
        Public Const Success As String = "Thành công"
        Public Const InvalidRequest As String = "Request hoặc dữ liệu không hợp lệ"
        Public Const MalformedJson As String = "Body JSON không đọc được"
        Public Const MissingDataArray As String = "Sai cấu trúc request: thiếu mảng data"
        Public Const Unauthorized As String = "Access Token thiếu, không hợp lệ hoặc hết hạn"
        Public Const Forbidden As String = "Đơn vị chưa được cấu hình API"
        Public Const NotFound As String = "Endpoint không tồn tại"
        Public Const MethodNotAllowed As String = "Phương thức không được hỗ trợ"
        Public Const PayloadTooLarge As String = "Gói dữ liệu vượt giới hạn dung lượng, chia nhỏ số bản ghi trong data"
        Public Const UnsupportedMediaType As String = "Thiếu hoặc sai header Content-Type, gửi Content-Type: application/json"
        Public Const Internal As String = "Lỗi hệ thống tiếp nhận"
        Public Const ServiceUnavailable As String = "Kho dữ liệu tạm thời không ghi được, gửi lại sau"
    End Module

End Namespace
