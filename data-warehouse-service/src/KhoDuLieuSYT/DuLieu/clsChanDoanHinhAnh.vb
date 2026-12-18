''' <summary>API Hoạt động cận lâm sàng – Phần chẩn đoán hình ảnh (mục 11)</summary>
Public Class clsChanDoanHinhAnh
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/diagnostic-imaging"
        End Get
    End Property

    ''' <summary>Lượt khám</summary>
    Public Property MA_LK As String

    ''' <summary>Số thứ tự</summary>
    Public Property STT As Decimal?

    ''' <summary>Mã dịch vụ kỹ thuật</summary>
    Public Property MA_DICH_VU As String

    ''' <summary>Mã chỉ số cận lâm sàng</summary>
    Public Property MA_CHI_SO As String

    ''' <summary>Tên chỉ số</summary>
    Public Property TEN_CHI_SO As String

    ''' <summary>Mô tả kết quả</summary>
    Public Property MO_TA As String

    ''' <summary>Kết luận</summary>
    Public Property KET_LUAN As String

    ''' <summary>Ngày kết quả</summary>
    Public Property NGAY_KQ As String

    ''' <summary>Mã bác sĩ đọc kết quả</summary>
    Public Property MA_BS_DOC_KQ As String

    ''' <summary>Dữ liệu dự phòng</summary>
    Public Property DU_PHONG As String

    ''' <summary>Chữ ký điện tử bác sỹ khám Cận lâm sàng</summary>
    Public Property CKDT_KET_QUA_CLS As String

    ''' <summary>Mã cơ sở KBCB</summary>
    Public Property MA_CSKCB As String

End Class
