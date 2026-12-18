''' <summary>API Thông tin chung (Dân số) (mục 15)</summary>
Public Class clsDanSo
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/population"
        End Get
    End Property

    ''' <summary>Mã tỉnh</summary>
    Public Property MATINH As String

    ''' <summary>Mã xã</summary>
    Public Property MAXA As String

    ''' <summary>Tên xã</summary>
    Public Property TEN_XA As String

    ''' <summary>Tháng báo cáo</summary>
    Public Property THANG_BAO_CAO As Decimal?

    ''' <summary>Năm báo cáo</summary>
    Public Property NAM_BAO_CAO As Decimal?

    ''' <summary>Dân số trung bình</summary>
    Public Property DAN_SO_TB As Decimal?

    ''' <summary>Dân số nữ trung bình</summary>
    Public Property DAN_SO_NU_TB As Decimal?

    ''' <summary>Trẻ em dưới 5 tuổi</summary>
    Public Property TRE_DUOI_5 As Decimal?

    ''' <summary>Trẻ em dưới 15 tuổi</summary>
    Public Property TRE_DUOI_15 As Decimal?

    ''' <summary>Phụ nữ 15-49 tuổi</summary>
    Public Property PN_15_49 As Decimal?

    ''' <summary>Xã đạt Bộ tiêu chí quốc gia về y tế xã</summary>
    Public Property XA_DAT_BTCQG_YT As Decimal?

    ''' <summary>Trạm Y tế triển khai dự phòng, quản lý điều trị bệnh không lây nhiễm</summary>
    Public Property TYT_TRIEN_KHAI_KLN As Decimal?

    ''' <summary>Xã/phường có Trạm Y tế</summary>
    Public Property XA_CO_TYT As Decimal?

    ''' <summary>Bác sĩ định biên</summary>
    Public Property BS_DINH_BIEN As Decimal?

    ''' <summary>Bác sĩ làm việc</summary>
    Public Property BS_LAM_VIEC As Decimal?

    ''' <summary>Tổ y học cổ truyền</summary>
    Public Property TO_YHCT As Decimal?

    ''' <summary>Hộ sinh/y sĩ sản nhi</summary>
    Public Property HS_YS_SAN_NHI As Decimal?

    ''' <summary>Số thôn/khu phố</summary>
    Public Property SO_THON_KP As Decimal?

    ''' <summary>Số thôn/khu phố có nhân viên y tế hoạt động</summary>
    Public Property THON_KP_CO_NVYT As Decimal?

    ''' <summary>Số thôn/khu phố có cô đỡ được đào tạo</summary>
    Public Property THON_KP_CO_CO_DO As Decimal?

    ''' <summary>Tổng số cộng tác viên dân số</summary>
    Public Property CTV_DAN_SO As Decimal?

    ''' <summary>Ngày gửi</summary>
    Public Property NGAY_GUI As String

    ''' <summary>Người lập</summary>
    Public Property NGUOI_LAP As String

    ''' <summary>Trạng thái gửi</summary>
    Public Property TRANG_THAI As Decimal?

    ''' <summary>Số phiên bản</summary>
    Public Property PHIEN_BAN As Decimal?

End Class
