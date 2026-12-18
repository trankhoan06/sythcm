''' <summary>API Hoạt động khám, chữa phụ khoa và sàng lọc ung thư cổ tử cung (mục 19)</summary>
Public Class clsPhuKhoaUngThuCTC
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/gynecology-cervical-cancer-screening"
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

    ''' <summary>Tổng số lượt khám phụ khoa</summary>
    Public Property LUOT_KHAM_PHU_KHOA As Decimal?

    ''' <summary>Tổng số lượt điều trị phụ khoa</summary>
    Public Property LUOT_DIEU_TRI_PHU_KHOA As Decimal?

    ''' <summary>Số điều trị giang mai</summary>
    Public Property DIEU_TRI_GIANG_MAI As Decimal?

    ''' <summary>Số điều trị lậu</summary>
    Public Property DIEU_TRI_LAU As Decimal?

    ''' <summary>Số được đốt điện/áp lạnh</summary>
    Public Property DOT_DIEN_AP_LANH As Decimal?

    ''' <summary>Số được thực hiện LEEP</summary>
    Public Property THUC_HIEN_LEEP As Decimal?

    ''' <summary>Số được khoét chóp cổ tử cung</summary>
    Public Property KHOET_CHOP_CTC As Decimal?

    ''' <summary>VIA/VILI - Số lượt được thực hiện</summary>
    Public Property VIA_VILI_THUC_HIEN As Decimal?

    ''' <summary>VIA/VILI - Số (+)</summary>
    Public Property VIA_VILI_DUONG As Decimal?

    ''' <summary>VIA/VILI - Số nghi ngờ ung thư</summary>
    Public Property VIA_VILI_NGHI_K As Decimal?

    ''' <summary>Xét nghiệm tế bào học - Số lượt được xét nghiệm</summary>
    Public Property TE_BAO_HOC_XN As Decimal?

    ''' <summary>Xét nghiệm tế bào học - Số lượt có kết quả bất thường</summary>
    Public Property TE_BAO_HOC_BAT_THUONG As Decimal?

    ''' <summary>Xét nghiệm HPV - Số lượt được xét nghiệm</summary>
    Public Property HPV_XN As Decimal?

    ''' <summary>Xét nghiệm HPV - Số HPV (+)</summary>
    Public Property HPV_DUONG As Decimal?

    ''' <summary>Ngày gửi</summary>
    Public Property NGAY_GUI As String

    ''' <summary>Người lập</summary>
    Public Property NGUOI_LAP As String

    ''' <summary>Trạng thái gửi</summary>
    Public Property TRANG_THAI As Decimal?

    ''' <summary>Số phiên bản</summary>
    Public Property PHIEN_BAN As Decimal?

End Class
