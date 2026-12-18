''' <summary>API Hoạt động KHHGĐ và phá thai (mục 20)</summary>
Public Class clsKHHGDPhaThai
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/family-planning-abortion"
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

    ''' <summary>Số mới thực hiện biện pháp tránh thai hiện đại - Tổng số</summary>
    Public Property BPTT_HIEN_DAI_TONG As Decimal?

    ''' <summary>Trong đó: DCTC</summary>
    Public Property BPTT_DCTC As Decimal?

    ''' <summary>Thuốc tránh thai - Thuốc tiêm</summary>
    Public Property BPTT_THUOC_TIEM As Decimal?

    ''' <summary>Thuốc tránh thai - Thuốc cấy</summary>
    Public Property BPTT_THUOC_CAY As Decimal?

    ''' <summary>Triệt sản - Tổng số</summary>
    Public Property TRIET_SAN_TONG As Decimal?

    ''' <summary>Triệt sản - Trong đó nam</summary>
    Public Property TRIET_SAN_NAM As Decimal?

    ''' <summary>Biện pháp khác</summary>
    Public Property BPTT_KHAC As Decimal?

    ''' <summary>Phá thai - Tổng số</summary>
    Public Property PHA_THAI_TONG As Decimal?

    ''' <summary>Số phá thai &lt;=7 tuần</summary>
    Public Property PHA_THAI_LE_7_TUAN As Decimal?

    ''' <summary>Số phá thai trên 7 đến &lt;=12 tuần</summary>
    Public Property PHA_THAI_7_12_TUAN As Decimal?

    ''' <summary>Số phá thai trên 12 tuần</summary>
    Public Property PHA_THAI_TREN_12_TUAN As Decimal?

    ''' <summary>Trong đó: số phá thai tuổi vị thành niên</summary>
    Public Property PHA_THAI_TUOI_VTN As Decimal?

    ''' <summary>Ngày gửi</summary>
    Public Property NGAY_GUI As String

    ''' <summary>Người lập</summary>
    Public Property NGUOI_LAP As String

    ''' <summary>Trạng thái gửi</summary>
    Public Property TRANG_THAI As Decimal?

    ''' <summary>Số phiên bản</summary>
    Public Property PHIEN_BAN As Decimal?

End Class
