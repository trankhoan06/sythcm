''' <summary>API Báo cáo tình hình tử vong tại cộng đồng (mục 24)</summary>
Public Class clsTuVongCongDong
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/community-mortality"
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

    ''' <summary>Mã VN</summary>
    Public Property MA_VN As Decimal?

    ''' <summary>Tên bệnh/nguyên nhân</summary>
    Public Property TEN_NGUYEN_NHAN As String

    ''' <summary>Mã ICD-10</summary>
    Public Property MA_ICD10 As String

    ''' <summary>Tổng số tử vong</summary>
    Public Property TU_VONG_TONG As Decimal?

    ''' <summary>Trong đó: Nữ</summary>
    Public Property TU_VONG_NU As Decimal?

    ''' <summary>Tử vong 0-&lt;28 ngày - Tổng số</summary>
    Public Property TV_0_28N_TONG As Decimal?

    ''' <summary>Tử vong 0-&lt;28 ngày - Nữ</summary>
    Public Property TV_0_28N_NU As Decimal?

    ''' <summary>Tử vong 28 ngày-&lt;1 tuổi - Tổng số</summary>
    Public Property TV_28N_1T_TONG As Decimal?

    ''' <summary>Tử vong 28 ngày-&lt;1 tuổi - Nữ</summary>
    Public Property TV_28N_1T_NU As Decimal?

    ''' <summary>Tử vong 1-&lt;5 tuổi - Tổng số</summary>
    Public Property TV_1_5T_TONG As Decimal?

    ''' <summary>Tử vong 1-&lt;5 tuổi - Nữ</summary>
    Public Property TV_1_5T_NU As Decimal?

    ''' <summary>Tử vong 5-&lt;10 tuổi - Tổng số</summary>
    Public Property TV_5_10T_TONG As Decimal?

    ''' <summary>Tử vong 5-&lt;10 tuổi - Nữ</summary>
    Public Property TV_5_10T_NU As Decimal?

    ''' <summary>Tử vong 10-&lt;15 tuổi - Tổng số</summary>
    Public Property TV_10_15T_TONG As Decimal?

    ''' <summary>Tử vong 10-&lt;15 tuổi - Nữ</summary>
    Public Property TV_10_15T_NU As Decimal?

    ''' <summary>Tử vong 15-&lt;20 tuổi - Tổng số</summary>
    Public Property TV_15_20T_TONG As Decimal?

    ''' <summary>Tử vong 15-&lt;20 tuổi - Nữ</summary>
    Public Property TV_15_20T_NU As Decimal?

    ''' <summary>Tử vong 20-&lt;30 tuổi - Tổng số</summary>
    Public Property TV_20_30T_TONG As Decimal?

    ''' <summary>Tử vong 20-&lt;30 tuổi - Nữ</summary>
    Public Property TV_20_30T_NU As Decimal?

    ''' <summary>Tử vong 30-&lt;40 tuổi - Tổng số</summary>
    Public Property TV_30_40T_TONG As Decimal?

    ''' <summary>Tử vong 30-&lt;40 tuổi - Nữ</summary>
    Public Property TV_30_40T_NU As Decimal?

    ''' <summary>Tử vong 40-&lt;50 tuổi - Tổng số</summary>
    Public Property TV_40_50T_TONG As Decimal?

    ''' <summary>Tử vong 40-&lt;50 tuổi - Nữ</summary>
    Public Property TV_40_50T_NU As Decimal?

    ''' <summary>Tử vong 50-&lt;60 tuổi - Tổng số</summary>
    Public Property TV_50_60T_TONG As Decimal?

    ''' <summary>Tử vong 50-&lt;60 tuổi - Nữ</summary>
    Public Property TV_50_60T_NU As Decimal?

    ''' <summary>Tử vong 60-&lt;70 tuổi - Tổng số</summary>
    Public Property TV_60_70T_TONG As Decimal?

    ''' <summary>Tử vong 60-&lt;70 tuổi - Nữ</summary>
    Public Property TV_60_70T_NU As Decimal?

    ''' <summary>Tử vong &gt;=70 tuổi - Tổng số</summary>
    Public Property TV_70_PLUS_TONG As Decimal?

    ''' <summary>Tử vong &gt;=70 tuổi - Nữ</summary>
    Public Property TV_70_PLUS_NU As Decimal?

    ''' <summary>Tử vong mẹ</summary>
    Public Property TU_VONG_ME As Decimal?

    ''' <summary>Nguồn dữ liệu</summary>
    Public Property NGUON_DU_LIEU As Decimal?

    ''' <summary>Ngày gửi</summary>
    Public Property NGAY_GUI As String

    ''' <summary>Người lập</summary>
    Public Property NGUOI_LAP As String

    ''' <summary>Trạng thái gửi</summary>
    Public Property TRANG_THAI As Decimal?

    ''' <summary>Số phiên bản</summary>
    Public Property PHIEN_BAN As Decimal?

End Class
