''' <summary>API Tình hình bệnh tật và tử vong tại bệnh viện (mục 9)</summary>
Public Class clsBenhTatTuVong
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/morbidity-mortality"
        End Get
    End Property

    ''' <summary>STT</summary>
    Public Property STT As Decimal?

    ''' <summary>Ngày báo cáo</summary>
    Public Property NGAY_BAO_CAO As String

    ''' <summary>Tên bệnh/nhóm bệnh</summary>
    Public Property TEN_BENH_NHOM_BENH As String

    ''' <summary>Mã ICD-10</summary>
    Public Property MA_ICD10 As String

    ''' <summary>Tại khoa khám bệnh - Tổng số</summary>
    Public Property KB_TONG_SO As Decimal?

    ''' <summary>Tại khoa khám bệnh - Nữ</summary>
    Public Property KB_NU As Decimal?

    ''' <summary>Tại khoa khám bệnh - Trẻ em &lt;15 tuổi</summary>
    Public Property KB_TE_DUOI_15 As Decimal?

    ''' <summary>Tại khoa khám bệnh - Bệnh nhân nặng xin về</summary>
    Public Property KB_NANG_XIN_VE As Decimal?

    ''' <summary>Tại khoa khám bệnh - Tử vong trước viện</summary>
    Public Property KB_TU_VONG_TRUOC_VIEN As Decimal?

    ''' <summary>Tại khoa khám bệnh - Tử vong tại viện</summary>
    Public Property KB_TU_VONG_TAI_VIEN As Decimal?

    ''' <summary>Điều trị nội trú - Mắc - Tổng số</summary>
    Public Property NT_MAC_TONG_SO As Decimal?

    ''' <summary>Điều trị nội trú - Mắc - Nữ</summary>
    Public Property NT_MAC_NU As Decimal?

    ''' <summary>Điều trị nội trú - Bệnh nhân nặng xin về - Tổng số</summary>
    Public Property NT_NANG_XIN_VE_TONG_SO As Decimal?

    ''' <summary>Điều trị nội trú - Bệnh nhân nặng xin về - Nữ</summary>
    Public Property NT_NANG_XIN_VE_NU As Decimal?

    ''' <summary>Điều trị nội trú - Số tử vong - Tổng số</summary>
    Public Property NT_TU_VONG_TONG_SO As Decimal?

    ''' <summary>Điều trị nội trú - Số tử vong - Nữ</summary>
    Public Property NT_TU_VONG_NU As Decimal?

    ''' <summary>Điều trị nội trú - Trẻ em &lt;15 tuổi - Mắc - Tổng số</summary>
    Public Property NT_TE15_MAC_TONG_SO As Decimal?

    ''' <summary>Điều trị nội trú - Trẻ em &lt;5 tuổi - Mắc – Tổng số</summary>
    Public Property NT_TE5_MAC_TONG_SO As Decimal?

    ''' <summary>Điều trị nội trú - Trẻ em &lt;15 tuổi - Số tử vong - Tổng số</summary>
    Public Property NT_TE15_TU_VONG_TONG_SO As Decimal?

    ''' <summary>Điều trị nội trú - Trẻ em &lt;5 tuổi - Số tử vong – Tổng số</summary>
    Public Property NT_TE5_TU_VONG_TONG_SO As Decimal?

    ''' <summary>Số lượng tử vong tại ICU</summary>
    Public Property ICU_TU_VONG_TONG_SO As Decimal?

    ''' <summary>Số trường hợp tử vong được cấp giấy báo tử</summary>
    Public Property SO_CAP_GIAY_BAO_TU As Decimal?

    ''' <summary>Mã cơ sở y tế</summary>
    Public Property MA_CSYT As String

    ''' <summary>Tên cơ sở</summary>
    Public Property TEN_CSYT As String

    ''' <summary>Mã xã nơi cơ sở đóng trụ sở</summary>
    Public Property MAXA_CSYT As String

    ''' <summary>Phân loại cơ sở</summary>
    Public Property LOAI_CSYT As Decimal?

    ''' <summary>Ngày gửi</summary>
    Public Property NGAY_GUI As String

    ''' <summary>Người lập</summary>
    Public Property NGUOI_LAP As String

    ''' <summary>Trạng thái gửi</summary>
    Public Property TRANG_THAI As Decimal?

    ''' <summary>Số phiên bản</summary>
    Public Property PHIEN_BAN As Decimal?

End Class
