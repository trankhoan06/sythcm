''' <summary>API Hoạt động phát hiện, quản lý điều trị bệnh không lây nhiễm (mục 23)</summary>
Public Class clsBenhKhongLayNhiem
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/noncommunicable-disease-management"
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

    ''' <summary>Mã bệnh không lây nhiễm</summary>
    Public Property MA_BENH_KLN As String

    ''' <summary>Tên bệnh</summary>
    Public Property TEN_BENH_KLN As String

    ''' <summary>Tổng số người bệnh được phát hiện</summary>
    Public Property PHAT_HIEN_TONG As Decimal?

    ''' <summary>Số mới phát hiện</summary>
    Public Property PHAT_HIEN_MOI As Decimal?

    ''' <summary>Số đang được quản lý điều trị</summary>
    Public Property DANG_QUAN_LY As Decimal?

    ''' <summary>Số được khám, cấp thuốc</summary>
    Public Property KHAM_CAP_THUOC As Decimal?

    ''' <summary>Số điều trị đạt mục tiêu</summary>
    Public Property DAT_MUC_TIEU As Decimal?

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
