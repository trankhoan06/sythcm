''' <summary>API Hồ sơ sức khỏe điện tử (mục 25)</summary>
Public Class clsHoSoSucKhoe
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/electronic-health-records"
        End Get
    End Property

    ''' <summary>Mã cơ sở khám bệnh, chữa bệnh</summary>
    Public Property MA_CSKCB As String

    ''' <summary>Mã người bệnh</summary>
    Public Property MA_BN As String

    ''' <summary>Mã hồ sơ sức khỏe</summary>
    Public Property MA_HSSK As String

    ''' <summary>Họ và tên</summary>
    Public Property HO_TEN As String

    ''' <summary>Số căn cước/định danh cá nhân</summary>
    Public Property SO_CCCD As String

    ''' <summary>Ngày sinh</summary>
    Public Property NGAY_SINH As String

    ''' <summary>Giới tính</summary>
    Public Property GIOI_TINH As Decimal?

    ''' <summary>Nhóm máu</summary>
    Public Property NHOM_MAU As String

    ''' <summary>Mã quốc tịch</summary>
    Public Property MA_QUOCTICH As String

    ''' <summary>Mã dân tộc</summary>
    Public Property MA_DANTOC As String

    ''' <summary>Mã nghề nghiệp</summary>
    Public Property MA_NGHE_NGHIEP As String

    ''' <summary>Địa chỉ cư trú</summary>
    Public Property DIA_CHI As String

    ''' <summary>Mã tỉnh cư trú</summary>
    Public Property MATINH_CU_TRU As String

    ''' <summary>Mã huyện cư trú</summary>
    Public Property MAHUYEN_CU_TRU As String

    ''' <summary>Mã xã cư trú</summary>
    Public Property MAXA_CU_TRU As String

    ''' <summary>Điện thoại</summary>
    Public Property DIEN_THOAI As String

    ''' <summary>Mã thẻ BHYT</summary>
    Public Property MA_THE_BHYT As String

    ''' <summary>Họ tên cha</summary>
    Public Property HO_TEN_CHA As String

    ''' <summary>Họ tên mẹ</summary>
    Public Property HO_TEN_ME As String

    ''' <summary>Người giám hộ</summary>
    Public Property NGUOI_GIAM_HO As String

    ''' <summary>Tình trạng lúc sinh</summary>
    Public Property TT_LUC_SINH As String

    ''' <summary>Cân nặng lúc sinh</summary>
    Public Property CAN_NANG_LUC_SINH As Decimal?

    ''' <summary>Dị tật bẩm sinh</summary>
    Public Property DI_TAT_BAM_SINH As String

    ''' <summary>Hút thuốc lá, thuốc lào</summary>
    Public Property HUT_THUOC As String

    ''' <summary>Uống rượu, bia</summary>
    Public Property RUOU_BIA As String

    ''' <summary>Sử dụng ma túy</summary>
    Public Property MA_TUY As String

    ''' <summary>Hoạt động thể lực</summary>
    Public Property HOAT_DONG_THE_LUC As String

    ''' <summary>Yếu tố tiếp xúc nghề nghiệp, môi trường</summary>
    Public Property YT_TIEP_XUC As String

    ''' <summary>Dị ứng thuốc</summary>
    Public Property DI_UNG_THUOC As String

    ''' <summary>Dị ứng hóa chất, mỹ phẩm</summary>
    Public Property DI_UNG_HOA_CHAT As String

    ''' <summary>Dị ứng thực phẩm</summary>
    Public Property DI_UNG_THUC_PHAM As String

    ''' <summary>Dị ứng khác</summary>
    Public Property DI_UNG_KHAC As String

    ''' <summary>Khuyết tật</summary>
    Public Property KHUYET_TAT As String

    ''' <summary>Tiền sử bệnh tật bản thân</summary>
    Public Property TIEN_SU_BAN_THAN As String

    ''' <summary>Tiền sử phẫu thuật</summary>
    Public Property TIEN_SU_PHAU_THUAT As String

    ''' <summary>Tiền sử gia đình</summary>
    Public Property TIEN_SU_GIA_DINH As String

    ''' <summary>Tiền sử sản phụ khoa</summary>
    Public Property TIEN_SU_SAN_PHU_KHOA As String

    ''' <summary>Biện pháp tránh thai</summary>
    Public Property BIEN_PHAP_TRANH_THAI As String

    ''' <summary>Tiêm chủng</summary>
    Public Property TIEM_CHUNG As String

    ''' <summary>Ngày khám gần nhất</summary>
    Public Property NGAY_KHAM As String

    ''' <summary>Chiều cao</summary>
    Public Property CHIEU_CAO As Decimal?

    ''' <summary>Cân nặng</summary>
    Public Property CAN_NANG As String

    ''' <summary>Mạch</summary>
    Public Property MACH As Decimal?

    ''' <summary>Nhiệt độ</summary>
    Public Property NHIET_DO As Decimal?

    ''' <summary>Huyết áp tâm thu</summary>
    Public Property HA_TAM_THU As Decimal?

    ''' <summary>Huyết áp tâm trương</summary>
    Public Property HA_TAM_TRUONG As Decimal?

    ''' <summary>Nhịp thở</summary>
    Public Property NHIP_THO As Decimal?

    ''' <summary>Mã bệnh (kết luận khám)</summary>
    Public Property MA_BENH As String

    ''' <summary>Kết luận và tư vấn</summary>
    Public Property KET_LUAN_TU_VAN As String

    ''' <summary>Mã cơ sở quản lý hồ sơ</summary>
    Public Property MA_CSYT_QUAN_LY As String

    ''' <summary>Thời điểm cập nhật</summary>
    Public Property NGAY_CAP_NHAT As String

End Class
