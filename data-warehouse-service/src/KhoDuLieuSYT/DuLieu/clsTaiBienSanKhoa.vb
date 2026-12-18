''' <summary>API Tình hình mắc và tử vong do tai biến sản khoa (mục 18)</summary>
Public Class clsTaiBienSanKhoa
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/obstetric-morbidity-mortality"
        End Get
    End Property

    ''' <summary>Mã cơ sở y tế</summary>
    Public Property MA_CSYT As String

    ''' <summary>Tên cơ sở</summary>
    Public Property TEN_CSYT As String

    ''' <summary>Mã xã nơi cơ sở đóng trụ sở</summary>
    Public Property MAXA_CSYT As String

    ''' <summary>Phân loại cơ sở</summary>
    Public Property LOAI_CSYT As Decimal?

    ''' <summary>Tháng báo cáo</summary>
    Public Property THANG_BAO_CAO As Decimal?

    ''' <summary>Năm báo cáo</summary>
    Public Property NAM_BAO_CAO As Decimal?

    ''' <summary>Tổng số - Mắc</summary>
    Public Property TONG_MAC As Decimal?

    ''' <summary>Tổng số - Tử vong</summary>
    Public Property TONG_TV As Decimal?

    ''' <summary>Băng huyết - Mắc</summary>
    Public Property BANG_HUYET_MAC As Decimal?

    ''' <summary>Băng huyết - Tử vong</summary>
    Public Property BANG_HUYET_TV As Decimal?

    ''' <summary>Sản giật - Mắc</summary>
    Public Property SAN_GIAT_MAC As Decimal?

    ''' <summary>Sản giật - Tử vong</summary>
    Public Property SAN_GIAT_TV As Decimal?

    ''' <summary>Vỡ tử cung - Mắc</summary>
    Public Property VO_TU_CUNG_MAC As Decimal?

    ''' <summary>Vỡ tử cung - Tử vong</summary>
    Public Property VO_TU_CUNG_TV As Decimal?

    ''' <summary>Nhiễm trùng sau đẻ - Mắc</summary>
    Public Property NHIEM_TRUNG_SAU_DE_MAC As Decimal?

    ''' <summary>Nhiễm trùng sau đẻ - Tử vong</summary>
    Public Property NHIEM_TRUNG_SAU_DE_TV As Decimal?

    ''' <summary>Tai biến do phá thai - Mắc</summary>
    Public Property TB_PHA_THAI_MAC As Decimal?

    ''' <summary>Tai biến do phá thai - Tử vong</summary>
    Public Property TB_PHA_THAI_TV As Decimal?

    ''' <summary>Tai biến khác - Mắc</summary>
    Public Property TAI_BIEN_KHAC_MAC As Decimal?

    ''' <summary>Tai biến khác - Tử vong</summary>
    Public Property TAI_BIEN_KHAC_TV As Decimal?

    ''' <summary>Ngày gửi</summary>
    Public Property NGAY_GUI As String

    ''' <summary>Người lập</summary>
    Public Property NGUOI_LAP As String

    ''' <summary>Trạng thái gửi</summary>
    Public Property TRANG_THAI As Decimal?

    ''' <summary>Số phiên bản</summary>
    Public Property PHIEN_BAN As Decimal?

End Class
