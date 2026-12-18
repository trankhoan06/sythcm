''' <summary>API Giấy chứng sinh – Mẫu số 01 (mục 12)</summary>
Public Class clsGiayChungSinhMau01
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/birth-certificates-01"
        End Get
    End Property

    ''' <summary>Tên cơ sở KBCB</summary>
    Public Property TEN_CSKBCB As String

    ''' <summary>Mã cơ sở KBCB</summary>
    Public Property MA_CSKBCB As String

    ''' <summary>Mã giấy chứng sinh</summary>
    Public Property MA_GCS As String

    ''' <summary>Lần cấp</summary>
    Public Property LAN_CAP As String

    ''' <summary>Họ tên mẹ</summary>
    Public Property HOTEN_ME As String

    ''' <summary>Ngày sinh của mẹ</summary>
    Public Property NGAYSINH_ME As String

    ''' <summary>Mã dân tộc của mẹ</summary>
    Public Property MA_DANTOC_ME As String

    ''' <summary>Loại giấy tờ của mẹ</summary>
    Public Property LOAI_GIAYTO_ME As Decimal?

    ''' <summary>Số ĐDCN/giấy tờ của mẹ</summary>
    Public Property SO_DDCN_ME As String

    ''' <summary>Nơi cư trú của mẹ</summary>
    Public Property NOI_CU_TRU_ME As String

    ''' <summary>Mã tỉnh nơi cư trú</summary>
    Public Property MATINH_CU_TRU As String

    ''' <summary>Mã xã nơi cư trú</summary>
    Public Property MAXA_CU_TRU As String

    ''' <summary>Mã số BHXH của mẹ</summary>
    Public Property MA_BHXH_ME As Decimal?

    ''' <summary>Mã thẻ BHYT của mẹ</summary>
    Public Property MA_THE_ME As String

    ''' <summary>Ngày sinh con</summary>
    Public Property NGAY_SINH_CON As String

    ''' <summary>Nơi sinh con</summary>
    Public Property NOI_SINH_CON As String

    ''' <summary>Số con đẻ lần này</summary>
    Public Property SOCON_LANNAY As Decimal?

    ''' <summary>Giới tính con</summary>
    Public Property GIOI_TINH_CON As Decimal?

    ''' <summary>Cân nặng con</summary>
    Public Property CAN_NANG_CON As String

    ''' <summary>Mã thẻ BHYT tạm thời của con</summary>
    Public Property MA_THE_TAM As String

    ''' <summary>Tên dự định đặt cho con</summary>
    Public Property TEN_CON As String

    ''' <summary>Ghi chú</summary>
    Public Property GHI_CHU As String

    ''' <summary>Sinh con phải phẫu thuật</summary>
    Public Property SINHCON_PHAUTHUAT As Decimal?

    ''' <summary>Sinh con dưới 32 tuần tuổi</summary>
    Public Property SINHCON_DUOI32TUAN As Decimal?

    ''' <summary>Sinh con phải phẫu thuật và dưới 32 tuần tuổi</summary>
    Public Property SINHCON_PHAUTHUAT_DUOI32TUAN As Decimal?

    ''' <summary>Tình trạng của trẻ</summary>
    Public Property TINH_TRANG_CON As String

    ''' <summary>Ngày cấp giấy chứng sinh</summary>
    Public Property NGAY_CS As String

    ''' <summary>Thân nhân của trẻ</summary>
    Public Property THAN_NHAN As String

    ''' <summary>Người đỡ đẻ</summary>
    Public Property NGUOI_DO_DE As String

    ''' <summary>Thủ trưởng đơn vị</summary>
    Public Property THU_TRUONG_DVI As String

End Class
