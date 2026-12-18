''' <summary>API Tình hình mắc và tử vong bệnh truyền nhiễm gây dịch (mục 22)</summary>
Public Class clsBenhTruyenNhiem
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/communicable-disease-morbidity-mortality"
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

    ''' <summary>Mã bệnh truyền nhiễm</summary>
    Public Property MA_BENH_TN As String

    ''' <summary>Tên bệnh truyền nhiễm</summary>
    Public Property TEN_BENH As String

    ''' <summary>Mã bệnh ICD-10</summary>
    Public Property MA_ICD10 As String

    ''' <summary>Số mắc (M)</summary>
    Public Property SO_MAC As Decimal?

    ''' <summary>Số tử vong (TV)</summary>
    Public Property SO_TU_VONG As Decimal?

    ''' <summary>Nguồn dữ liệu</summary>
    Public Property NGUON_DU_LIEU As Decimal?

    ''' <summary>Ngày gửi</summary>
    Public Property NGAY_GUI As String

    ''' <summary>Người lập</summary>
    Public Property NGUOI_LAP As String

    ''' <summary>Trạng thái gửi</summary>
    Public Property TRANG_THAI As Decimal?

    ''' <summary>Số phiên bản</summary>
    Public Property PHIEN_BAN As Decimal?

End Class
