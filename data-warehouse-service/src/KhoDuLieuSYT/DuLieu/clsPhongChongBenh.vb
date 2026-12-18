''' <summary>API Hoạt động phòng chống sốt rét, HIV/AIDS, TNTT, Lao, Phong và Sức khỏe tâm thần (mục 21)</summary>
Public Class clsPhongChongBenh
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/disease-prevention-programs"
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

    ''' <summary>Sốt rét - Tổng số bệnh nhân mới phát hiện</summary>
    Public Property SR_MOI_TONG As Decimal?

    ''' <summary>Sốt rét - Trong đó nữ</summary>
    Public Property SR_MOI_NU As Decimal?

    ''' <summary>Sốt rét - Số bệnh nhân tử vong</summary>
    Public Property SR_TU_VONG As Decimal?

    ''' <summary>HIV/AIDS - Số ca nhiễm HIV mới phát hiện - Tổng số</summary>
    Public Property HIV_MOI_TONG As Decimal?

    ''' <summary>HIV/AIDS - Số ca nhiễm HIV mới phát hiện - Nữ</summary>
    Public Property HIV_MOI_NU As Decimal?

    ''' <summary>HIV/AIDS - Số hiện nhiễm HIV được phát hiện</summary>
    Public Property HIV_HIEN_NHIEM As Decimal?

    ''' <summary>HIV/AIDS - Hiện nhiễm HIV nhóm 15-49 - Tổng số</summary>
    Public Property HIV_15_49_TONG As Decimal?

    ''' <summary>HIV/AIDS - Hiện nhiễm HIV nhóm 15-49 - Nữ</summary>
    Public Property HIV_15_49_NU As Decimal?

    ''' <summary>AIDS - Số hiện mắc - Tổng số</summary>
    Public Property AIDS_HIEN_MAC_TONG As Decimal?

    ''' <summary>AIDS - Số hiện mắc - Nữ</summary>
    Public Property AIDS_HIEN_MAC_NU As Decimal?

    ''' <summary>HIV/AIDS - Số ca tử vong</summary>
    Public Property HIV_AIDS_TU_VONG As Decimal?

    ''' <summary>TNTT - Tai nạn giao thông</summary>
    Public Property TNTT_GIAO_THONG As Decimal?

    ''' <summary>TNTT - Tai nạn lao động</summary>
    Public Property TNTT_LAO_DONG As Decimal?

    ''' <summary>TNTT - Đuối nước</summary>
    Public Property TNTT_DUOI_NUOC As Decimal?

    ''' <summary>TNTT - Ngã</summary>
    Public Property TNTT_NGA As Decimal?

    ''' <summary>TNTT - Bỏng</summary>
    Public Property TNTT_BONG As Decimal?

    ''' <summary>TNTT - Tự tử</summary>
    Public Property TNTT_TU_TU As Decimal?

    ''' <summary>TNTT - Ngộ độc (hóa chất, thực phẩm)</summary>
    Public Property TNTT_NGO_DOC As Decimal?

    ''' <summary>TNTT - Hóc sặc dị vật</summary>
    Public Property TNTT_HOC_SAC As Decimal?

    ''' <summary>TNTT - Động vật cắn, đốt, húc</summary>
    Public Property TNTT_DONG_VAT As Decimal?

    ''' <summary>TNTT - Bạo lực xung đột</summary>
    Public Property TNTT_BAO_LUC As Decimal?

    ''' <summary>TNTT - Tai nạn khác</summary>
    Public Property TNTT_KHAC As Decimal?

    ''' <summary>Sức khỏe tâm thần - Số bệnh nhân hiện mắc động kinh</summary>
    Public Property DONG_KINH_HIEN_MAC As Decimal?

    ''' <summary>Sức khỏe tâm thần - Động kinh được quản lý</summary>
    Public Property DONG_KINH_QUAN_LY As Decimal?

    ''' <summary>Sức khỏe tâm thần - Động kinh mới phát hiện</summary>
    Public Property DONG_KINH_MOI As Decimal?

    ''' <summary>Sức khỏe tâm thần - Tâm thần phân liệt hiện mắc</summary>
    Public Property TTPL_HIEN_MAC As Decimal?

    ''' <summary>Sức khỏe tâm thần - Tâm thần phân liệt mới phát hiện</summary>
    Public Property TTPL_MOI As Decimal?

    ''' <summary>Lao - Lao phổi có bằng chứng vi khuẩn học mới phát hiện</summary>
    Public Property LAO_PHOI_VK_MOI As Decimal?

    ''' <summary>Lao - Lao các thể được phát hiện - Tổng số</summary>
    Public Property LAO_CAC_THE_TONG As Decimal?

    ''' <summary>Lao - Lao các thể được phát hiện - Nữ</summary>
    Public Property LAO_CAC_THE_NU As Decimal?

    ''' <summary>Lao - Lao mới có bằng chứng vi khuẩn học được điều trị khỏi</summary>
    Public Property LAO_VK_DIEU_TRI_KHOI As Decimal?

    ''' <summary>Lao - Tử vong trong thời gian điều trị</summary>
    Public Property LAO_TU_VONG As Decimal?

    ''' <summary>Phong - Số bệnh nhân hiện mắc được phát hiện - Tổng số</summary>
    Public Property PHONG_HIEN_MAC_TONG As Decimal?

    ''' <summary>Phong - Số bệnh nhân hiện mắc được phát hiện - Nữ</summary>
    Public Property PHONG_HIEN_MAC_NU As Decimal?

    ''' <summary>Phong - Số bệnh nhân mới phát hiện - Tổng số</summary>
    Public Property PHONG_MOI_TONG As Decimal?

    ''' <summary>Phong - Số bệnh nhân mới phát hiện - Nữ</summary>
    Public Property PHONG_MOI_NU As Decimal?

    ''' <summary>Phong - Số bệnh nhân mới phát hiện - Trẻ em &lt;15 tuổi</summary>
    Public Property PHONG_MOI_DUOI15 As Decimal?

    ''' <summary>Phong - Số bệnh nhân mới bị tàn tật độ II</summary>
    Public Property PHONG_TAN_TAT_DO_II As Decimal?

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
