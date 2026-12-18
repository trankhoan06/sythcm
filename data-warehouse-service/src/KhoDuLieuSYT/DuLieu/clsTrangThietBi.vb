''' <summary>API Trang thiết bị y tế (mục 31)</summary>
Public Class clsTrangThietBi
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/medical-equipment"
        End Get
    End Property

    ''' <summary>Mã cơ sở KCB</summary>
    Public Property MA_CSKCB As String

    ''' <summary>Mã máy</summary>
    Public Property MA_MAY As String

    ''' <summary>Mã thiết bị nội bộ</summary>
    Public Property MA_TTB As String

    ''' <summary>Tên thiết bị</summary>
    Public Property TEN_TTB As String

    ''' <summary>Chủng loại/Model</summary>
    Public Property MODEL As String

    ''' <summary>Số serial</summary>
    Public Property SO_SERI As String

    ''' <summary>Hãng, nước sản xuất</summary>
    Public Property HANG_NUOC_SX As String

    ''' <summary>Chủ sở hữu số lưu hành</summary>
    Public Property CHU_SO_HUU As String

    ''' <summary>Năm sản xuất</summary>
    Public Property NAM_SAN_XUAT As Decimal?

    ''' <summary>Số lưu hành/giấy phép nhập khẩu</summary>
    Public Property SO_LUU_HANH As String

    ''' <summary>Phân loại mức độ rủi ro</summary>
    Public Property PHAN_LOAI_RUI_RO As String

    ''' <summary>Mã khoa sử dụng</summary>
    Public Property MA_KHOA As String

    ''' <summary>Ngày đưa vào sử dụng</summary>
    Public Property NGAY_SU_DUNG As String

    ''' <summary>Hình thức đầu tư</summary>
    Public Property HINH_THUC_DAU_TU As Decimal?

    ''' <summary>Nguyên giá</summary>
    Public Property NGUYEN_GIA As Decimal?

    ''' <summary>Giá trị còn lại</summary>
    Public Property GIA_TRI_CON_LAI As Decimal?

    ''' <summary>Tình trạng</summary>
    Public Property TINH_TRANG As Decimal?

    ''' <summary>Ngày kiểm định/hiệu chuẩn gần nhất</summary>
    Public Property NGAY_KIEM_DINH As String

    ''' <summary>Hạn kiểm định/hiệu chuẩn</summary>
    Public Property HAN_KIEM_DINH As String

    ''' <summary>Ngày bảo dưỡng gần nhất</summary>
    Public Property NGAY_BAO_DUONG As String

    ''' <summary>Số lượt sử dụng trong kỳ</summary>
    Public Property SO_LUOT_SU_DUNG As Decimal?

End Class
