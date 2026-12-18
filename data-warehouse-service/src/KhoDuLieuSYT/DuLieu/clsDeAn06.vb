''' <summary>API báo cáo theo Đề án 06 của Chính phủ đối với ngành Y tế (mục 34)</summary>
Public Class clsDeAn06
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/project-06-report"
        End Get
    End Property

    ''' <summary>Mã cơ sở KBCB</summary>
    Public Property MA_CSKCB As String

    ''' <summary>Tên cơ sở KBCB</summary>
    Public Property TEN_CSKCB As String

    ''' <summary>Kỳ báo cáo</summary>
    Public Property KY_BAO_CAO As String

    ''' <summary>Số kỳ</summary>
    Public Property SO_KY As Decimal?

    ''' <summary>Năm báo cáo</summary>
    Public Property NAM_BAO_CAO As Decimal?

    ''' <summary>Ngày báo cáo</summary>
    Public Property NGAY_BAO_CAO As String

    ''' <summary>Tổng số lượt KCB BHYT</summary>
    Public Property TONG_LUOT_KCB_BHYT As Decimal?

    ''' <summary>Lượt KCB BHYT bằng thẻ căn cước/CCCD gắn chip</summary>
    Public Property LUOT_KCB_CCCD As Decimal?

    ''' <summary>Lượt KCB BHYT bằng VNeID</summary>
    Public Property LUOT_KCB_VNEID As Decimal?

    ''' <summary>Lượt tra cứu thẻ BHYT thành công</summary>
    Public Property LUOT_TRA_CUU_TC As Decimal?

    ''' <summary>Lượt tra cứu thẻ BHYT không thành công</summary>
    Public Property LUOT_TRA_CUU_LOI As Decimal?

    ''' <summary>Số thiết bị đọc căn cước</summary>
    Public Property SO_THIET_BI_DOC As Decimal?

    ''' <summary>Số giấy chứng sinh đã cấp</summary>
    Public Property GCS_DA_CAP As Decimal?

    ''' <summary>Số giấy chứng sinh đã liên thông</summary>
    Public Property GCS_LIEN_THONG As Decimal?

    ''' <summary>Số giấy chứng sinh liên thông lỗi</summary>
    Public Property GCS_LIEN_THONG_LOI As Decimal?

    ''' <summary>Số giấy báo tử đã cấp</summary>
    Public Property GBT_DA_CAP As Decimal?

    ''' <summary>Số giấy báo tử đã liên thông</summary>
    Public Property GBT_LIEN_THONG As Decimal?

    ''' <summary>Số giấy báo tử liên thông lỗi</summary>
    Public Property GBT_LIEN_THONG_LOI As Decimal?

    ''' <summary>Số giấy KSK lái xe đã cấp</summary>
    Public Property KSK_LX_DA_CAP As Decimal?

    ''' <summary>Số giấy KSK lái xe đã liên thông</summary>
    Public Property KSK_LX_LIEN_THONG As Decimal?

    ''' <summary>Số sổ sức khỏe điện tử đã tạo lập/cập nhật</summary>
    Public Property SSKDT_TAO_LAP As Decimal?

    ''' <summary>Số sổ sức khỏe điện tử đã đồng bộ VNeID</summary>
    Public Property SSKDT_VNEID As Decimal?

    ''' <summary>Tổng số hồ sơ người bệnh</summary>
    Public Property HSBN_TONG As Decimal?

    ''' <summary>Số hồ sơ có số định danh cá nhân</summary>
    Public Property HSBN_CO_DDCN As Decimal?

    ''' <summary>Số hồ sơ đã xác thực với CSDLQG về dân cư</summary>
    Public Property HSBN_XAC_THUC As Decimal?

    ''' <summary>Số giao dịch thanh toán không dùng tiền mặt</summary>
    Public Property GD_KHONG_TM As Decimal?

    ''' <summary>Giá trị thanh toán không dùng tiền mặt</summary>
    Public Property GT_KHONG_TM As Decimal?

    ''' <summary>Tổng giá trị người bệnh thanh toán</summary>
    Public Property TONG_GT_THANH_TOAN As Decimal?

    ''' <summary>Khó khăn, vướng mắc</summary>
    Public Property KHO_KHAN As String

    ''' <summary>Đề xuất, kiến nghị</summary>
    Public Property KIEN_NGHI As String

    ''' <summary>Ngày gửi</summary>
    Public Property NGAY_GUI As String

    ''' <summary>Người lập</summary>
    Public Property NGUOI_LAP As String

    ''' <summary>Trạng thái gửi</summary>
    Public Property TRANG_THAI As Decimal?

    ''' <summary>Số phiên bản</summary>
    Public Property PHIEN_BAN As Decimal?

End Class
