''' <summary>API Chăm sóc bà mẹ và trẻ em – Phần chăm sóc bà mẹ (mục 16)</summary>
Public Class clsChamSocBaMe
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/maternal-child-health"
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

    ''' <summary>Phụ nữ có thai - Tổng số</summary>
    Public Property PN_CO_THAI As Decimal?

    ''' <summary>Phụ nữ có thai – Trong đó: vị thành niên</summary>
    Public Property PN_CO_THAI_VTN As Decimal?

    ''' <summary>Số lượt khám thai</summary>
    Public Property SO_LUOT_KHAM_THAI As Decimal?

    ''' <summary>Trong đó: số lượt xét nghiệm protein niệu</summary>
    Public Property LUOT_XN_PROTEIN_NIEU As Decimal?

    ''' <summary>Tổng số phụ nữ đẻ</summary>
    Public Property PN_DE_TONG_SO As Decimal?

    ''' <summary>Số đẻ tuổi vị thành niên</summary>
    Public Property DE_TUOI_VTN As Decimal?

    ''' <summary>Số được khám thai &gt;=4 lần/3 kỳ</summary>
    Public Property KHAM_THAI_4LAN_3KY As Decimal?

    ''' <summary>Số đẻ được xét nghiệm viêm gan B khi mang thai</summary>
    Public Property XN_VGB_THAI_KY As Decimal?

    ''' <summary>Số đẻ được xét nghiệm giang mai khi mang thai</summary>
    Public Property XN_GIANG_MAI_THAI_KY As Decimal?

    ''' <summary>Số được xét nghiệm HIV khi mang thai</summary>
    Public Property XN_HIV_THAI_KY As Decimal?

    ''' <summary>Số phụ nữ có thai có xét nghiệm khẳng định HIV (+)</summary>
    Public Property HIV_KHANG_DINH_DUONG As Decimal?

    ''' <summary>Số phụ nữ đẻ HIV (+) được điều trị ARV</summary>
    Public Property PN_DE_HIV_ARV As Decimal?

    ''' <summary>Số đẻ được xét nghiệm đường huyết</summary>
    Public Property XN_DUONG_HUYET_THAI_KY As Decimal?

    ''' <summary>Số phụ nữ đẻ được can thiệp FX/GH</summary>
    Public Property CAN_THIEP_FX_GH As Decimal?

    ''' <summary>Số phụ nữ được mổ đẻ</summary>
    Public Property MO_DE As Decimal?

    ''' <summary>Số phụ nữ đẻ được cán bộ có kỹ năng đỡ</summary>
    Public Property DE_CB_KY_NANG_DO As Decimal?

    ''' <summary>Số trẻ được cấp giấy chứng sinh</summary>
    Public Property CAP_GIAY_CHUNG_SINH As Decimal?

    ''' <summary>Phụ nữ đẻ/sơ sinh được chăm sóc sau sinh &lt;2 tuần đầu</summary>
    Public Property CS_SAU_SINH_DUOI_2_TUAN As Decimal?

    ''' <summary>Phụ nữ đẻ/sơ sinh được chăm sóc sau sinh &gt;2 đến 6 tuần</summary>
    Public Property CS_SAU_SINH_2_6_TUAN As Decimal?

    ''' <summary>Số ca tử vong mẹ được thẩm định</summary>
    Public Property TU_VONG_ME_THAM_DINH As Decimal?

    ''' <summary>Ngày gửi</summary>
    Public Property NGAY_GUI As String

    ''' <summary>Người lập</summary>
    Public Property NGUOI_LAP As String

    ''' <summary>Trạng thái gửi</summary>
    Public Property TRANG_THAI As Decimal?

    ''' <summary>Số phiên bản</summary>
    Public Property PHIEN_BAN As Decimal?

End Class
