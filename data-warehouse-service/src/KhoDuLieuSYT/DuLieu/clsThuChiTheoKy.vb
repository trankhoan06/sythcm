''' <summary>API Hoạt động tài chính - thu chi ngân sách – Phần tổng hợp thu, chi theo kỳ (mục 33)</summary>
Public Class clsThuChiTheoKy
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/finance-budget-summary"
        End Get
    End Property

    ''' <summary>Mã cơ sở KCB</summary>
    Public Property MA_CSKCB As String

    ''' <summary>Kỳ báo cáo</summary>
    Public Property KY_BAO_CAO As String

    ''' <summary>Tháng/Quý báo cáo</summary>
    Public Property SO_KY As Decimal?

    ''' <summary>Năm báo cáo</summary>
    Public Property NAM_BAO_CAO As Decimal?

    ''' <summary>Mức tự chủ tài chính</summary>
    Public Property MUC_TU_CHU As Decimal?

    ''' <summary>Dự toán NSNN được giao</summary>
    Public Property DU_TOAN_NSNN As Decimal?

    ''' <summary>NSNN cấp chi thường xuyên</summary>
    Public Property NSNN_CHI_TX As Decimal?

    ''' <summary>NSNN cấp chi đầu tư</summary>
    Public Property NSNN_CHI_DT As Decimal?

    ''' <summary>Thu KCB BHYT</summary>
    Public Property THU_BHYT As Decimal?

    ''' <summary>Thu viện phí người bệnh</summary>
    Public Property THU_VIEN_PHI As Decimal?

    ''' <summary>Thu dịch vụ theo yêu cầu</summary>
    Public Property THU_DV_YEU_CAU As Decimal?

    ''' <summary>Thu liên doanh, liên kết</summary>
    Public Property THU_LDLK As Decimal?

    ''' <summary>Thu khác</summary>
    Public Property THU_KHAC As Decimal?

    ''' <summary>Tổng thu</summary>
    Public Property TONG_THU As Decimal?

    ''' <summary>Chi thanh toán cá nhân</summary>
    Public Property CHI_CA_NHAN As Decimal?

    ''' <summary>Chi chuyên môn</summary>
    Public Property CHI_CHUYEN_MON As Decimal?

    ''' <summary>Chi quản lý, hành chính</summary>
    Public Property CHI_QUAN_LY As Decimal?

    ''' <summary>Chi mua sắm, sửa chữa</summary>
    Public Property CHI_MUA_SAM_SUA_CHUA As Decimal?

    ''' <summary>Chi đầu tư phát triển</summary>
    Public Property CHI_DAU_TU As Decimal?

    ''' <summary>Chi khác</summary>
    Public Property CHI_KHAC As Decimal?

    ''' <summary>Tổng chi</summary>
    Public Property TONG_CHI As Decimal?

    ''' <summary>Chênh lệch thu chi</summary>
    Public Property CHENH_LECH As Decimal?

    ''' <summary>Trích Quỹ phát triển hoạt động sự nghiệp</summary>
    Public Property QUY_PTHDSN As Decimal?

    ''' <summary>Trích Quỹ bổ sung thu nhập</summary>
    Public Property QUY_BSTN As Decimal?

    ''' <summary>Trích Quỹ khen thưởng, phúc lợi</summary>
    Public Property QUY_KT_PL As Decimal?

    ''' <summary>Chi phí BHYT chờ quyết toán</summary>
    Public Property BHYT_CHO_QT As Decimal?

    ''' <summary>Ngày gửi</summary>
    Public Property NGAY_GUI As String

    ''' <summary>Người lập</summary>
    Public Property NGUOI_LAP As String

    ''' <summary>Trạng thái gửi</summary>
    Public Property TRANG_THAI As Decimal?

    ''' <summary>Số phiên bản</summary>
    Public Property PHIEN_BAN As Decimal?

End Class
