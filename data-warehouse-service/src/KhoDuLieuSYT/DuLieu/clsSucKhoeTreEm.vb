''' <summary>API Chăm sóc bà mẹ và trẻ em – Phần sức khỏe trẻ em (mục 17)</summary>
Public Class clsSucKhoeTreEm
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/maternal-child-health-child"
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

    ''' <summary>Số trẻ đẻ ra sống - Tổng số</summary>
    Public Property TRE_DE_SONG_TONG As Decimal?

    ''' <summary>Trong đó: Nữ</summary>
    Public Property TRE_DE_SONG_NU As Decimal?

    ''' <summary>Số trẻ được chăm sóc EENC</summary>
    Public Property TRE_EENC As Decimal?

    ''' <summary>Số trẻ đẻ non</summary>
    Public Property TRE_DE_NON As Decimal?

    ''' <summary>Số trẻ đẻ bị ngạt</summary>
    Public Property TRE_BI_NGAT As Decimal?

    ''' <summary>Số trẻ sơ sinh được cân</summary>
    Public Property TRE_SO_SINH_DUOC_CAN As Decimal?

    ''' <summary>Trong đó: số &lt;2500 gram</summary>
    Public Property TRE_DUOI_2500G As Decimal?

    ''' <summary>Trong đó: số &gt;4000 gram</summary>
    Public Property TRE_TREN_4000G As Decimal?

    ''' <summary>Số trẻ được tiêm Vitamin K1</summary>
    Public Property TIEM_VITAMIN_K1 As Decimal?

    ''' <summary>Số trẻ được sàng lọc sơ sinh</summary>
    Public Property SANG_LOC_SO_SINH As Decimal?

    ''' <summary>Số trẻ sinh ra từ bà mẹ có HIV (+)</summary>
    Public Property TRE_ME_HIV_DUONG As Decimal?

    ''' <summary>Tử vong thai nhi từ 22 tuần trở lên đến khi đẻ</summary>
    Public Property TU_VONG_THAI_TU_22_TUAN As Decimal?

    ''' <summary>Ngày gửi</summary>
    Public Property NGAY_GUI As String

    ''' <summary>Người lập</summary>
    Public Property NGUOI_LAP As String

    ''' <summary>Trạng thái gửi</summary>
    Public Property TRANG_THAI As Decimal?

    ''' <summary>Số phiên bản</summary>
    Public Property PHIEN_BAN As Decimal?

End Class
