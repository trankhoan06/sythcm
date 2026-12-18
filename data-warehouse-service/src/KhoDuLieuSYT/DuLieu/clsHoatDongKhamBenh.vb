''' <summary>API Hoạt động khám bệnh (mục 8)</summary>
Public Class clsHoatDongKhamBenh
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/medical-care"
        End Get
    End Property

    ''' <summary>Mã lượt khám chữa bệnh</summary>
    Public Property MA_LK As String

    ''' <summary>Số thứ tự bản ghi</summary>
    Public Property STT As Decimal?

    ''' <summary>Mã người bệnh</summary>
    Public Property MA_BN As String

    ''' <summary>Họ và tên người bệnh</summary>
    Public Property HO_TEN As String

    ''' <summary>Số căn cước công dân</summary>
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

    ''' <summary>Địa chỉ</summary>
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

    ''' <summary>Mã đăng ký khám chữa bệnh ban đầu</summary>
    Public Property MA_DKBD As String

    ''' <summary>Giá trị thẻ BHYT từ ngày</summary>
    Public Property GT_THE_TU As String

    ''' <summary>Giá trị thẻ BHYT đến ngày</summary>
    Public Property GT_THE_DEN As String

    ''' <summary>Ngày miễn cùng chi trả</summary>
    Public Property NGAY_MIEN_CCT As String

    ''' <summary>Lý do vào viện</summary>
    Public Property LY_DO_VV As String

    ''' <summary>Lý do vào nội trú</summary>
    Public Property LY_DO_VNT As String

    ''' <summary>Mã lý do vào nội trú</summary>
    Public Property MA_LY_DO_VNT As String

    ''' <summary>Chẩn đoán vào</summary>
    Public Property CHAN_DOAN_VAO As String

    ''' <summary>Chẩn đoán ra viện</summary>
    Public Property CHAN_DOAN_RV As String

    ''' <summary>Mã bệnh chính</summary>
    Public Property MA_BENH_CHINH As String

    ''' <summary>Mã bệnh kèm theo</summary>
    Public Property MA_BENH_KT As String

    ''' <summary>Mã bệnh YHCT</summary>
    Public Property MA_BENH_YHCT As String

    ''' <summary>Mã phẫu thuật, thủ thuật quốc tế</summary>
    Public Property MA_PTTT_QT As String

    ''' <summary>Mã đối tượng KCB</summary>
    Public Property MA_DOITUONG_KCB As String

    ''' <summary>Mã nơi đi</summary>
    Public Property MA_NOI_DI As String

    ''' <summary>Mã nơi đến</summary>
    Public Property MA_NOI_DEN As String

    ''' <summary>Mã tai nạn</summary>
    Public Property MA_TAI_NAN As Decimal?

    ''' <summary>Ngày vào</summary>
    Public Property NGAY_VAO As String

    ''' <summary>Ngày vào nội trú</summary>
    Public Property NGAY_VAO_NOI_TRU As String

    ''' <summary>Ngày ra</summary>
    Public Property NGAY_RA As String

    ''' <summary>Giấy chuyển tuyến</summary>
    Public Property GIAY_CHUYEN_TUYEN As String

    ''' <summary>Số ngày điều trị</summary>
    Public Property SO_NGAY_DTRI As Decimal?

    ''' <summary>Phương pháp điều trị</summary>
    Public Property PP_DIEU_TRI As String

    ''' <summary>Kết quả điều trị</summary>
    Public Property KET_QUA_DTRI As Decimal?

    ''' <summary>Mã loại ra viện</summary>
    Public Property MA_LOAI_RV As Decimal?

    ''' <summary>Ghi chú</summary>
    Public Property GHI_CHU As String

    ''' <summary>Ngày thanh toán</summary>
    Public Property NGAY_TTOAN As String

    ''' <summary>Mã đơn thuốc</summary>
    Public Property DON_THUOC As String

    ''' <summary>Tổng tiền thuốc</summary>
    Public Property T_THUOC As Decimal?

    ''' <summary>Tổng tiền vật tư y tế</summary>
    Public Property T_VTYT As Decimal?

    ''' <summary>Tổng chi phí bệnh viện</summary>
    Public Property T_TONGCHI_BV As Decimal?

    ''' <summary>Tổng chi phí BHYT</summary>
    Public Property T_TONGCHI_BH As Decimal?

    ''' <summary>Tiền bệnh nhân tự trả</summary>
    Public Property T_BNTT As Decimal?

    ''' <summary>Tiền bệnh nhân cùng chi trả</summary>
    Public Property T_BNCCT As Decimal?

    ''' <summary>Tiền BHYT thanh toán</summary>
    Public Property T_BHTT As Decimal?

    ''' <summary>Tiền nguồn khác</summary>
    Public Property T_NGUONKHAC As Decimal?

    ''' <summary>Tiền BHYT thanh toán giám định</summary>
    Public Property T_BHTT_GDV As Decimal?

    ''' <summary>Năm quyết toán</summary>
    Public Property NAM_QT As Decimal?

    ''' <summary>Tháng quyết toán</summary>
    Public Property THANG_QT As Decimal?

    ''' <summary>Mã loại KCB</summary>
    Public Property MA_LOAI_KCB As String

    ''' <summary>Mã khoa</summary>
    Public Property MA_KHOA As String

    ''' <summary>Mã cơ sở KCB</summary>
    Public Property MA_CSKCB As String

    ''' <summary>Mã khu vực</summary>
    Public Property MA_KHUVUC As String

    ''' <summary>Cân nặng</summary>
    Public Property CAN_NANG As String

    ''' <summary>Cân nặng con</summary>
    Public Property CAN_NANG_CON As String

    ''' <summary>Năm nằm liên tục</summary>
    Public Property NAM_NAM_LIEN_TUC As String

    ''' <summary>Ngày tái khám</summary>
    Public Property NGAY_TAI_KHAM As String

    ''' <summary>Mã hồ sơ bệnh án</summary>
    Public Property MA_HSBA As String

    ''' <summary>Mã người ký/định danh TTDV</summary>
    Public Property MA_TTDV As String

    ''' <summary>Dự phòng</summary>
    Public Property DU_PHONG As String

End Class
