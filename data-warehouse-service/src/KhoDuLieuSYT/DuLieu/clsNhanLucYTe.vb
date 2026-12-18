''' <summary>API Tình hình nhân lực y tế (mục 36)</summary>
Public Class clsNhanLucYTe
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/health-workforce"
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

    ''' <summary>Tổng số nhân lực</summary>
    Public Property NL_TONG As Decimal?

    ''' <summary>Tổng số nhân lực: Nữ</summary>
    Public Property NL_TONG_NU As Decimal?

    ''' <summary>Số viên chức</summary>
    Public Property NL_VIEN_CHUC As Decimal?

    ''' <summary>Số hợp đồng lao động</summary>
    Public Property NL_HOP_DONG As Decimal?

    ''' <summary>Tổng số bác sĩ</summary>
    Public Property BAC_SI_TONG As Decimal?

    ''' <summary>Bác sĩ: Nữ</summary>
    Public Property BAC_SI_NU As Decimal?

    ''' <summary>Bác sĩ có trình độ sau đại học</summary>
    Public Property BAC_SI_SAU_DH As Decimal?

    ''' <summary>Bác sĩ y học cổ truyền</summary>
    Public Property BAC_SI_YHCT As Decimal?

    ''' <summary>Y sĩ</summary>
    Public Property Y_SI As Decimal?

    ''' <summary>Dược sĩ đại học</summary>
    Public Property DUOC_SI_DH As Decimal?

    ''' <summary>Dược sĩ cao đẳng, trung cấp</summary>
    Public Property DUOC_CD_TC As Decimal?

    ''' <summary>Điều dưỡng</summary>
    Public Property DIEU_DUONG As Decimal?

    ''' <summary>Hộ sinh</summary>
    Public Property HO_SINH As Decimal?

    ''' <summary>Kỹ thuật y</summary>
    Public Property KY_THUAT_Y As Decimal?

    ''' <summary>Y tế công cộng</summary>
    Public Property Y_TE_CONG_CONG As Decimal?

    ''' <summary>Nhân lực khác</summary>
    Public Property NL_KHAC As Decimal?

    ''' <summary>Người có giấy phép hành nghề</summary>
    Public Property NL_CO_GPHN As Decimal?

    ''' <summary>Nhân viên y tế thôn, bản</summary>
    Public Property NV_YT_THON_BAN As Decimal?

    ''' <summary>Cô đỡ thôn, bản</summary>
    Public Property CO_DO_THON_BAN As Decimal?

    ''' <summary>Tuyển mới, tiếp nhận trong kỳ</summary>
    Public Property TUYEN_MOI As Decimal?

    ''' <summary>Giảm trong kỳ</summary>
    Public Property GIAM_TRONG_KY As Decimal?

    ''' <summary>Lượt đào tạo liên tục</summary>
    Public Property DAO_TAO_LIEN_TUC As Decimal?

    ''' <summary>Nhân lực luân phiên đến</summary>
    Public Property NL_LUAN_PHIEN_DEN As Decimal?

    ''' <summary>Ngày gửi</summary>
    Public Property NGAY_GUI As String

    ''' <summary>Người lập</summary>
    Public Property NGUOI_LAP As String

    ''' <summary>Trạng thái gửi</summary>
    Public Property TRANG_THAI As Decimal?

    ''' <summary>Số phiên bản</summary>
    Public Property PHIEN_BAN As Decimal?

End Class
