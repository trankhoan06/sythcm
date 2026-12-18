''' <summary>API Hoạt động điều trị (mục 27)</summary>
Public Class clsHoatDongDieuTri
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/treatment-activities"
        End Get
    End Property

    ''' <summary>Mã cơ sở khám bệnh, chữa bệnh</summary>
    Public Property MA_CSKCB As String

    ''' <summary>Mã liên kết</summary>
    Public Property MA_LK As String

    ''' <summary>Số thứ tự</summary>
    Public Property STT As Decimal?

    ''' <summary>Diễn biến lâm sàng</summary>
    Public Property DIEN_BIEN_LS As String

    ''' <summary>Giai đoạn bệnh</summary>
    Public Property GIAI_DOAN_BENH As String

    ''' <summary>Hội chẩn</summary>
    Public Property HOI_CHAN As String

    ''' <summary>Phẫu thuật</summary>
    Public Property PHAU_THUAT As String

    ''' <summary>Thời điểm diễn biến lâm sàng</summary>
    Public Property THOI_DIEM_DBLS As String

    ''' <summary>Người thực hiện</summary>
    Public Property NGUOI_THUC_HIEN As String

    ''' <summary>Dự phòng</summary>
    Public Property DU_PHONG As String

End Class
