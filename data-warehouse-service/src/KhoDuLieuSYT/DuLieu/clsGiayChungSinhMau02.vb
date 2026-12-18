''' <summary>API Giấy chứng sinh – Mẫu số 02 (mang thai hộ) (mục 13)</summary>
Public Class clsGiayChungSinhMau02
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/birth-certificates-02"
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

    ''' <summary>Họ tên người vợ bên nhờ mang thai hộ</summary>
    Public Property HOTEN_VO_NMTH As String

    ''' <summary>Ngày sinh người vợ bên nhờ mang thai hộ</summary>
    Public Property NGAYSINH_VO_NMTH As String

    ''' <summary>Mã dân tộc người vợ bên nhờ mang thai hộ</summary>
    Public Property MA_DANTOC_VO_NMTH As String

    ''' <summary>Loại giấy tờ người vợ bên nhờ mang thai hộ</summary>
    Public Property LOAI_GIAYTO_VO_NMTH As Decimal?

    ''' <summary>Số ĐDCN/giấy tờ người vợ bên nhờ mang thai hộ</summary>
    Public Property SO_DDCN_VO_NMTH As String

    ''' <summary>Nơi cư trú người vợ bên nhờ mang thai hộ</summary>
    Public Property NOI_CU_TRU_VO_NMTH As String

    ''' <summary>Mã tỉnh nơi cư trú người vợ bên nhờ mang thai hộ</summary>
    Public Property MATINH_CU_TRU_VO_NMTH As String

    ''' <summary>Mã xã nơi cư trú người vợ bên nhờ mang thai hộ</summary>
    Public Property MAXA_CU_TRU_VO_NMTH As String

    ''' <summary>Mã số BHXH người vợ bên nhờ mang thai hộ</summary>
    Public Property MA_BHXH_ME As Decimal?

    ''' <summary>Mã thẻ BHYT người vợ bên nhờ mang thai hộ</summary>
    Public Property MA_THE_ME As String

    ''' <summary>Họ tên người chồng bên nhờ mang thai hộ</summary>
    Public Property HOTEN_CHONG_NMTH As String

    ''' <summary>Ngày sinh người chồng bên nhờ mang thai hộ</summary>
    Public Property NGAYSINH_CHONG_NMTH As String

    ''' <summary>Mã dân tộc người chồng bên nhờ mang thai hộ</summary>
    Public Property MA_DANTOC_CHONG_NMTH As String

    ''' <summary>Loại giấy tờ người chồng bên nhờ mang thai hộ</summary>
    Public Property LOAI_GIAYTO_CHONG_NMTH As Decimal?

    ''' <summary>Số ĐDCN/giấy tờ người chồng bên nhờ mang thai hộ</summary>
    Public Property SO_DDCN_CHONG_NMTH As String

    ''' <summary>Nơi cư trú người chồng bên nhờ mang thai hộ</summary>
    Public Property NOI_CU_TRU_CHONG_NMTH As String

    ''' <summary>Họ tên người vợ bên mang thai hộ</summary>
    Public Property HOTEN_VO_MTH As String

    ''' <summary>Ngày sinh người vợ bên mang thai hộ</summary>
    Public Property NGAYSINH_VO_MTH As String

    ''' <summary>Mã dân tộc người vợ bên mang thai hộ</summary>
    Public Property MA_DANTOC_VO_MTH As String

    ''' <summary>Loại giấy tờ người vợ bên mang thai hộ</summary>
    Public Property LOAI_GIAYTO_VO_MTH As Decimal?

    ''' <summary>Số ĐDCN/giấy tờ người vợ bên mang thai hộ</summary>
    Public Property SO_DDCN_VO_MTH As String

    ''' <summary>Nơi cư trú người vợ bên mang thai hộ</summary>
    Public Property NOI_CU_TRU_VO_MTH As String

    ''' <summary>Mã tỉnh nơi cư trú người vợ bên mang thai hộ</summary>
    Public Property MATINH_CU_TRU As String

    ''' <summary>Mã xã nơi cư trú người vợ bên mang thai hộ</summary>
    Public Property MAXA_CU_TRU As String

    ''' <summary>Mã số BHXH người vợ bên mang thai hộ</summary>
    Public Property MA_BHXH_ME_MTH As Decimal?

    ''' <summary>Mã thẻ BHYT người vợ bên mang thai hộ</summary>
    Public Property MA_THE_ME_MTH As String

    ''' <summary>Họ tên người chồng bên mang thai hộ</summary>
    Public Property HOTEN_CHONG_MTH As String

    ''' <summary>Ngày sinh người chồng bên mang thai hộ</summary>
    Public Property NGAYSINH_CHONG_MTH As String

    ''' <summary>Mã dân tộc người chồng bên mang thai hộ</summary>
    Public Property MA_DANTOC_CHONG_MTH As String

    ''' <summary>Loại giấy tờ người chồng bên mang thai hộ</summary>
    Public Property LOAI_GIAYTO_CHONG_MTH As Decimal?

    ''' <summary>Số ĐDCN/giấy tờ người chồng bên mang thai hộ</summary>
    Public Property SO_DDCN_CHONG_MTH As String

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

    ''' <summary>Họ tên thân nhân</summary>
    Public Property HOTEN_THAN_NHAN As String

    ''' <summary>Người đỡ đẻ</summary>
    Public Property NGUOI_DO_DE As String

    ''' <summary>Thủ trưởng đơn vị</summary>
    Public Property THU_TRUONG_DVI As String

End Class
