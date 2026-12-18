''' <summary>API Hoạt động tài chính - thu chi ngân sách – Phần chi phí KCB theo đợt điều trị (mục 32)</summary>
Public Class clsChiPhiKCB
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/finance-budget"
        End Get
    End Property

    ''' <summary>Mã cơ sở khám bệnh, chữa bệnh</summary>
    Public Property MA_CSKCB As String

    ''' <summary>Mã liên kết</summary>
    Public Property MA_LK As String

    ''' <summary>Tổng tiền thuốc</summary>
    Public Property T_THUOC As Decimal?

    ''' <summary>Tổng tiền VTYT</summary>
    Public Property T_VTYT As Decimal?

    ''' <summary>Tổng chi phí bệnh viện</summary>
    Public Property T_TONGCHI_BV As Decimal?

    ''' <summary>Tổng chi trong phạm vi BHYT</summary>
    Public Property T_TONGCHI_BH As Decimal?

    ''' <summary>Tổng chi khác</summary>
    Public Property T_TONGCHI_KHAC As Decimal?

    ''' <summary>Người bệnh tự trả</summary>
    Public Property T_BNTT As Decimal?

    ''' <summary>Người bệnh cùng chi trả</summary>
    Public Property T_BNCCT As Decimal?

    ''' <summary>BHYT thanh toán</summary>
    Public Property T_BHTT As Decimal?

    ''' <summary>Nguồn khác</summary>
    Public Property T_NGUONKHAC As Decimal?

    ''' <summary>BHYT thanh toán ngoài định suất/DRG</summary>
    Public Property T_BHTT_GDV As Decimal?

    ''' <summary>Ngày thanh toán</summary>
    Public Property NGAY_TTOAN As String

    ''' <summary>Năm quyết toán</summary>
    Public Property NAM_QT As Decimal?

    ''' <summary>Tháng quyết toán</summary>
    Public Property THANG_QT As Decimal?

End Class
