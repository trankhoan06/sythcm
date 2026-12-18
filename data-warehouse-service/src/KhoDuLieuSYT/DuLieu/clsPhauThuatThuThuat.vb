''' <summary>API Hoạt động phẫu thuật, thủ thuật (mục 28)</summary>
Public Class clsPhauThuatThuThuat
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/surgical-procedures"
        End Get
    End Property

    ''' <summary>Mã cơ sở khám bệnh, chữa bệnh</summary>
    Public Property MA_CSKCB As String

    ''' <summary>Mã liên kết</summary>
    Public Property MA_LK As String

    ''' <summary>Số thứ tự dịch vụ</summary>
    Public Property STT As Decimal?

    ''' <summary>Mã dịch vụ</summary>
    Public Property MA_DICH_VU As String

    ''' <summary>Mã PTTT quốc tế</summary>
    Public Property MA_PTTT_QT As String

    ''' <summary>Tên dịch vụ</summary>
    Public Property TEN_DICH_VU As String

    ''' <summary>Mã nhóm</summary>
    Public Property MA_NHOM As Decimal?

    ''' <summary>Phân loại PTTT</summary>
    Public Property LOAI_PTTT As String

    ''' <summary>Mã bệnh</summary>
    Public Property MA_BENH As String

    ''' <summary>Mã khoa</summary>
    Public Property MA_KHOA As String

    ''' <summary>Mã bác sĩ chỉ định</summary>
    Public Property MA_BAC_SI As String

    ''' <summary>Người thực hiện</summary>
    Public Property NGUOI_THUC_HIEN As String

    ''' <summary>Phương pháp vô cảm</summary>
    Public Property PP_VO_CAM As Decimal?

    ''' <summary>Vị trí thực hiện DVKT</summary>
    Public Property VI_TRI_TH_DVKT As Decimal?

    ''' <summary>Ngày y lệnh</summary>
    Public Property NGAY_YL As String

    ''' <summary>Ngày thực hiện y lệnh</summary>
    Public Property NGAY_TH_YL As String

    ''' <summary>Ngày kết quả</summary>
    Public Property NGAY_KQ As String

    ''' <summary>Mã máy</summary>
    Public Property MA_MAY As String

    ''' <summary>Số lượng</summary>
    Public Property SO_LUONG As Decimal?

    ''' <summary>Đơn giá bệnh viện</summary>
    Public Property DON_GIA_BV As Decimal?

    ''' <summary>Thành tiền bệnh viện</summary>
    Public Property THANH_TIEN_BV As Decimal?

    ''' <summary>Mã phương thức thanh toán</summary>
    Public Property MA_PTTT As Decimal?

    ''' <summary>Tai biến, biến chứng</summary>
    Public Property TAI_BIEN_PTTT As String

End Class
