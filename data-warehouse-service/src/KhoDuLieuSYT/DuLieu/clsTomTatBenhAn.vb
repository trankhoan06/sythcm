''' <summary>API Tóm tắt bệnh án (mục 26)</summary>
Public Class clsTomTatBenhAn
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/medical-record-summaries"
        End Get
    End Property

    ''' <summary>Mã cơ sở khám bệnh, chữa bệnh</summary>
    Public Property MA_CSKCB As String

    ''' <summary>Mã liên kết</summary>
    Public Property MA_LK As String

    ''' <summary>Mã loại KCB</summary>
    Public Property MA_LOAI_KCB As String

    ''' <summary>Họ tên cha</summary>
    Public Property HO_TEN_CHA As String

    ''' <summary>Họ tên mẹ</summary>
    Public Property HO_TEN_ME As String

    ''' <summary>Người giám hộ</summary>
    Public Property NGUOI_GIAM_HO As String

    ''' <summary>Đơn vị công tác</summary>
    Public Property DON_VI As String

    ''' <summary>Ngày vào</summary>
    Public Property NGAY_VAO As String

    ''' <summary>Ngày ra</summary>
    Public Property NGAY_RA As String

    ''' <summary>Chẩn đoán vào viện</summary>
    Public Property CHAN_DOAN_VAO As String

    ''' <summary>Chẩn đoán ra viện</summary>
    Public Property CHAN_DOAN_RV As String

    ''' <summary>Quá trình bệnh lý và diễn biến lâm sàng</summary>
    Public Property QT_BENHLY As String

    ''' <summary>Tóm tắt kết quả xét nghiệm, CLS</summary>
    Public Property TOMTAT_KQ As String

    ''' <summary>Phương pháp điều trị</summary>
    Public Property PP_DIEUTRI As String

    ''' <summary>Ngày sinh con</summary>
    Public Property NGAY_SINHCON As String

    ''' <summary>Ngày con chết</summary>
    Public Property NGAY_CONCHET As String

    ''' <summary>Số con chết</summary>
    Public Property SO_CONCHET As Decimal?

    ''' <summary>Kết quả điều trị</summary>
    Public Property KET_QUA_DTRI As Decimal?

    ''' <summary>Ghi chú</summary>
    Public Property GHI_CHU As String

    ''' <summary>Mã thủ trưởng đơn vị</summary>
    Public Property MA_TTDV As String

    ''' <summary>Ngày chứng từ</summary>
    Public Property NGAY_CT As String

    ''' <summary>Mã thẻ tạm</summary>
    Public Property MA_THE_TAM As String

    ''' <summary>Dự phòng</summary>
    Public Property DU_PHONG As String

End Class
