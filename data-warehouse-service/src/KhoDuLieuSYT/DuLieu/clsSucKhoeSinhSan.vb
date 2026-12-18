''' <summary>API Hoạt động sức khỏe sinh sản (mục 35)</summary>
Public Class clsSucKhoeSinhSan
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/reproductive-health"
        End Get
    End Property

    ''' <summary>Mã cơ sở KBCB</summary>
    Public Property MA_CSKCB As String

    ''' <summary>Mã liên kết</summary>
    Public Property MA_LK As String

    ''' <summary>Mã bệnh nhân</summary>
    Public Property MA_BN As String

    ''' <summary>Ngày sinh</summary>
    Public Property NGAY_SINH As String

    ''' <summary>Giới tính</summary>
    Public Property GIOI_TINH As Decimal?

    ''' <summary>Mã tỉnh cư trú</summary>
    Public Property MATINH_CU_TRU As String

    ''' <summary>Mã xã cư trú</summary>
    Public Property MAXA_CU_TRU As String

    ''' <summary>Nhóm dịch vụ SKSS</summary>
    Public Property NHOM_DV_SKSS As Decimal?

    ''' <summary>Thời điểm thực hiện</summary>
    Public Property NGAY_TH As String

    ''' <summary>Mã dịch vụ</summary>
    Public Property MA_DICH_VU As String

    ''' <summary>Mã bệnh</summary>
    Public Property MA_BENH As String

    ''' <summary>Tiền sử sản khoa (PARA)</summary>
    Public Property PARA As String

    ''' <summary>Tuổi thai</summary>
    Public Property TUOI_THAI As Decimal?

    ''' <summary>Lần khám thai</summary>
    Public Property LAN_KHAM_THAI As Decimal?

    ''' <summary>Ngày dự kiến sinh</summary>
    Public Property NGAY_DU_SINH As String

    ''' <summary>Xét nghiệm HIV</summary>
    Public Property XN_HIV As Decimal?

    ''' <summary>Xét nghiệm viêm gan B</summary>
    Public Property XN_VGB As Decimal?

    ''' <summary>Xét nghiệm giang mai</summary>
    Public Property XN_GIANG_MAI As Decimal?

    ''' <summary>Phương pháp đẻ</summary>
    Public Property PP_DE As Decimal?

    ''' <summary>Số con sinh ra</summary>
    Public Property SO_CON_SINH As Decimal?

    ''' <summary>Tai biến sản khoa</summary>
    Public Property TAI_BIEN_SK As Decimal?

    ''' <summary>Biện pháp tránh thai</summary>
    Public Property BPTT As Decimal?

    ''' <summary>Phương pháp phá thai</summary>
    Public Property PP_PHA_THAI As Decimal?

    ''' <summary>Phương pháp sàng lọc</summary>
    Public Property PP_SANG_LOC As Decimal?

    ''' <summary>Kết quả sàng lọc</summary>
    Public Property KQ_SANG_LOC As Decimal?

    ''' <summary>Tử vong mẹ</summary>
    Public Property TU_VONG_ME As Decimal?

    ''' <summary>Kết luận</summary>
    Public Property KET_LUAN As String

    ''' <summary>Mã bác sĩ</summary>
    Public Property MA_BAC_SI As String

    ''' <summary>Ghi chú</summary>
    Public Property GHI_CHU As String

End Class
