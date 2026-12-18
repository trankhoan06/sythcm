''' <summary>API Hoạt động cận lâm sàng – Phần kết quả xét nghiệm (mục 10)</summary>
Public Class clsKetQuaXetNghiem
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/laboratory-results"
        End Get
    End Property

    ''' <summary>Mã lượt khám chữa bệnh</summary>
    Public Property MA_LK As String

    ''' <summary>Số thứ tự bản ghi</summary>
    Public Property STT As Decimal?

    ''' <summary>Dịch vụ cận lâm sàng</summary>
    Public Property MA_DICH_VU As String

    ''' <summary>Tên/Mã chỉ số cận lâm sàng</summary>
    Public Property MA_CHI_SO As String

    ''' <summary>Tên chỉ số xét nghiệm</summary>
    Public Property TEN_CHI_SO As String

    ''' <summary>Giá trị chỉ số cận lâm sàng</summary>
    Public Property GIA_TRI As String

    ''' <summary>Đơn vị đo chỉ số cận lâm sàng</summary>
    Public Property DON_VI_DO As String

    ''' <summary>Kết luận chỉ số cận lâm sàng</summary>
    Public Property KET_LUAN As String

    ''' <summary>Ngày, giờ có kết quả</summary>
    Public Property NGAY_KQ As String

    ''' <summary>Mã người đọc/duyệt kết quả</summary>
    Public Property MA_BS_DOC_KQ As String

    ''' <summary>Dữ liệu dự phòng</summary>
    Public Property DU_PHONG As String

    ''' <summary>Chữ ký điện tử bác sỹ khám Cận lâm sàng</summary>
    Public Property CKDT_KET_QUA_CLS As String

    ''' <summary>Mã cơ sở KBCB</summary>
    Public Property MA_CSKCB As String

End Class
