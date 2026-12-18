''' <summary>API Dược bệnh viện – Phần sử dụng thuốc theo đợt KCB (mục 29)</summary>
Public Class clsDuocSuDungThuoc
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/hospital-pharmacy"
        End Get
    End Property

    ''' <summary>Mã cơ sở khám bệnh, chữa bệnh</summary>
    Public Property MA_CSKCB As String

    ''' <summary>Mã liên kết</summary>
    Public Property MA_LK As String

    ''' <summary>Số thứ tự</summary>
    Public Property STT As Decimal?

    ''' <summary>Mã thuốc</summary>
    Public Property MA_THUOC As String

    ''' <summary>Mã phương pháp chế biến</summary>
    Public Property MA_PP_CHEBIEN As String

    ''' <summary>Mã CSKCB cung cấp thuốc</summary>
    Public Property MA_CSKCB_THUOC As String

    ''' <summary>Mã nhóm</summary>
    Public Property MA_NHOM As Decimal?

    ''' <summary>Tên thuốc</summary>
    Public Property TEN_THUOC As String

    ''' <summary>Đơn vị tính</summary>
    Public Property DON_VI_TINH As String

    ''' <summary>Hàm lượng</summary>
    Public Property HAM_LUONG As String

    ''' <summary>Đường dùng</summary>
    Public Property DUONG_DUNG As String

    ''' <summary>Dạng bào chế</summary>
    Public Property DANG_BAO_CHE As String

    ''' <summary>Liều dùng</summary>
    Public Property LIEU_DUNG As String

    ''' <summary>Cách dùng</summary>
    Public Property CACH_DUNG As String

    ''' <summary>Số đăng ký</summary>
    Public Property SO_DANG_KY As String

    ''' <summary>Thông tin thầu</summary>
    Public Property TT_THAU As String

    ''' <summary>Phạm vi</summary>
    Public Property PHAM_VI As Decimal?

    ''' <summary>Tỷ lệ thanh toán BHYT</summary>
    Public Property TYLE_TT_BH As Decimal?

    ''' <summary>Số lượng</summary>
    Public Property SO_LUONG As Decimal?

    ''' <summary>Đơn giá</summary>
    Public Property DON_GIA As Decimal?

    ''' <summary>Thành tiền bệnh viện</summary>
    Public Property THANH_TIEN_BV As Decimal?

    ''' <summary>Thành tiền BHYT</summary>
    Public Property THANH_TIEN_BH As Decimal?

    ''' <summary>Mã khoa</summary>
    Public Property MA_KHOA As String

    ''' <summary>Mã bác sĩ</summary>
    Public Property MA_BAC_SI As String

    ''' <summary>Ngày y lệnh</summary>
    Public Property NGAY_YL As String

    ''' <summary>Ngày thực hiện y lệnh</summary>
    Public Property NGAY_TH_YL As String

    ''' <summary>Nguồn chi trả</summary>
    Public Property NGUON_CTRA As Decimal?

End Class
