''' <summary>API Dược bệnh viện – Phần nhập, xuất, tồn kho thuốc (mục 30)</summary>
Public Class clsDuocNhapXuatTon
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/hospital-pharmacy-inventory"
        End Get
    End Property

    ''' <summary>Mã cơ sở KCB</summary>
    Public Property MA_CSKCB As String

    ''' <summary>Mã kho</summary>
    Public Property MA_KHO As String

    ''' <summary>Tháng báo cáo</summary>
    Public Property THANG_BAO_CAO As Decimal?

    ''' <summary>Năm báo cáo</summary>
    Public Property NAM_BAO_CAO As Decimal?

    ''' <summary>Mã thuốc</summary>
    Public Property MA_THUOC As String

    ''' <summary>Tên hoạt chất</summary>
    Public Property TEN_HOAT_CHAT As String

    ''' <summary>Số lô</summary>
    Public Property SO_LO As String

    ''' <summary>Hạn dùng</summary>
    Public Property HAN_DUNG As String

    ''' <summary>Cơ sở sản xuất</summary>
    Public Property CO_SO_SAN_XUAT As String

    ''' <summary>Nước sản xuất</summary>
    Public Property NUOC_SAN_XUAT As String

    ''' <summary>Tồn đầu kỳ</summary>
    Public Property TON_DAU_KY As Decimal?

    ''' <summary>Nhập trong kỳ</summary>
    Public Property NHAP_TRONG_KY As Decimal?

    ''' <summary>Xuất trong kỳ</summary>
    Public Property XUAT_TRONG_KY As Decimal?

    ''' <summary>Hỏng, vỡ, hủy</summary>
    Public Property HONG_VO_HUY As Decimal?

    ''' <summary>Tồn cuối kỳ</summary>
    Public Property TON_CUOI_KY As Decimal?

    ''' <summary>Đơn giá nhập</summary>
    Public Property DON_GIA_NHAP As Decimal?

    ''' <summary>Giá trị sử dụng</summary>
    Public Property GIA_TRI_SU_DUNG As Decimal?

    ''' <summary>Phân loại thuốc kiểm soát đặc biệt</summary>
    Public Property LOAI_KSDB As String

    ''' <summary>Ngày gửi</summary>
    Public Property NGAY_GUI As String

    ''' <summary>Người lập</summary>
    Public Property NGUOI_LAP As String

    ''' <summary>Trạng thái gửi</summary>
    Public Property TRANG_THAI As Decimal?

    ''' <summary>Số phiên bản</summary>
    Public Property PHIEN_BAN As Decimal?

End Class
