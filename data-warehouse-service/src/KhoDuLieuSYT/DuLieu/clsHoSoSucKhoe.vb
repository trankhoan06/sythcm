' Theo bảng trường mục 25 tài liệu KDL-YT-API-POST v1.0: tên trường, kiểu và thứ tự giữ đúng như tài liệu.

''' <summary>
''' Mục 25. API Hồ sơ sức khỏe điện tử: POST /api/v1/electronic-health-records (51 trường).
''' </summary>
Public Class clsHoSoSucKhoe
    Inherits clsKDLBase

    Protected Friend Overrides ReadOnly Property ENDPOINT As String
        Get
            Return "/api/v1/electronic-health-records"
        End Get
    End Property

    ''' <summary>
    ''' 1. Mã cơ sở khám bệnh, chữa bệnh (Chuỗi, tối đa 5). Mã cơ sở KCB do cơ quan có thẩm quyền cấp.
    ''' Theo Bảng 1 (XML1) chuẩn dữ liệu đầu ra QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ
    ''' 3176/QĐ-BYT.
    ''' </summary>
    Public Property MA_CSKCB As String

    ''' <summary>
    ''' 2. Mã người bệnh (Chuỗi, tối đa 100). Mã người bệnh do cơ sở KCB quy định, duy nhất trong cơ sở.
    ''' Theo Bảng 1 (XML1) chuẩn dữ liệu đầu ra QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ
    ''' 3176/QĐ-BYT.
    ''' </summary>
    Public Property MA_BN As String

    ''' <summary>
    ''' 3. Mã hồ sơ sức khỏe (Chuỗi, tối đa 50). Số hồ sơ quản lý sức khỏe cá nhân tại cơ sở quản lý
    ''' (trạm y tế/cơ sở KCB ban đầu). Mã trường/kiểu/kích thước là đề xuất kỹ thuật; nội dung chỉ tiêu
    ''' bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property MA_HSSK As String

    ''' <summary>
    ''' 4. Họ và tên (Chuỗi, tối đa 255). Họ và tên người bệnh. Theo Bảng 1 (XML1) chuẩn dữ liệu đầu ra
    ''' QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ 3176/QĐ-BYT.
    ''' </summary>
    Public Property HO_TEN As String

    ''' <summary>
    ''' 5. Số căn cước/định danh cá nhân (Chuỗi). Số định danh cá nhân hoặc số căn cước/CCCD/hộ chiếu
    ''' của người bệnh. Theo Bảng 1 (XML1) chuẩn dữ liệu đầu ra QĐ 130/QĐ-BYT, sửa đổi bởi QĐ
    ''' 4750/QĐ-BYT, QĐ 3176/QĐ-BYT.
    ''' </summary>
    Public Property SO_CCCD As String

    ''' <summary>
    ''' 6. Ngày sinh (Chuỗi, tối đa 12). Định dạng yyyymmddHHmm; trường hợp không rõ ngày/tháng ghi theo
    ''' quy ước của chuẩn dữ liệu. Theo Bảng 1 (XML1) chuẩn dữ liệu đầu ra QĐ 130/QĐ-BYT, sửa đổi bởi QĐ
    ''' 4750/QĐ-BYT, QĐ 3176/QĐ-BYT.
    ''' </summary>
    Public Property NGAY_SINH As String

    ''' <summary>
    ''' 7. Giới tính (Số, tối đa 1). 1: Nam; 2: Nữ; 3: Chưa xác định. Theo Bảng 1 (XML1) chuẩn dữ liệu
    ''' đầu ra QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ 3176/QĐ-BYT.
    ''' </summary>
    Public Property GIOI_TINH As Decimal?

    ''' <summary>
    ''' 8. Nhóm máu (Chuỗi, tối đa 5). Nhóm máu ABO và Rh (nếu có). Theo Bảng 1 (XML1) chuẩn dữ liệu đầu
    ''' ra QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ 3176/QĐ-BYT.
    ''' </summary>
    Public Property NHOM_MAU As String

    ''' <summary>
    ''' 9. Mã quốc tịch (Chuỗi, tối đa 3). Theo danh mục quốc tịch dùng chung. Theo Bảng 1 (XML1) chuẩn
    ''' dữ liệu đầu ra QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ 3176/QĐ-BYT.
    ''' </summary>
    Public Property MA_QUOCTICH As String

    ''' <summary>
    ''' 10. Mã dân tộc (Chuỗi, tối đa 2). Theo danh mục dân tộc dùng chung. Theo Bảng 1 (XML1) chuẩn dữ
    ''' liệu đầu ra QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ 3176/QĐ-BYT.
    ''' </summary>
    Public Property MA_DANTOC As String

    ''' <summary>
    ''' 11. Mã nghề nghiệp (Chuỗi, tối đa 2). Theo danh mục nghề nghiệp dùng chung. Theo Bảng 1 (XML1)
    ''' chuẩn dữ liệu đầu ra QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ 3176/QĐ-BYT.
    ''' </summary>
    Public Property MA_NGHE_NGHIEP As String

    ''' <summary>
    ''' 12. Địa chỉ cư trú (Chuỗi, tối đa 1024). Địa chỉ nơi cư trú hiện tại. Theo Bảng 1 (XML1) chuẩn
    ''' dữ liệu đầu ra QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ 3176/QĐ-BYT.
    ''' </summary>
    Public Property DIA_CHI As String

    ''' <summary>
    ''' 13. Mã tỉnh cư trú (Chuỗi, tối đa 3). Mã đơn vị hành chính cấp tỉnh. Theo Bảng 1 (XML1) chuẩn dữ
    ''' liệu đầu ra QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ 3176/QĐ-BYT. Áp dụng danh mục đơn vị
    ''' hành chính sau sắp xếp từ 01/7/2025.
    ''' </summary>
    Public Property MATINH_CU_TRU As String

    ''' <summary>
    ''' 14. Mã huyện cư trú (Chuỗi, tối đa 3). Mã đơn vị hành chính cấp huyện. Từ 01/7/2025 (thực hiện
    ''' mô hình chính quyền địa phương 2 cấp) trường này được phép để trống (null). Theo Bảng 1 (XML1)
    ''' chuẩn dữ liệu đầu ra QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ 3176/QĐ-BYT.
    ''' </summary>
    Public Property MAHUYEN_CU_TRU As String

    ''' <summary>
    ''' 15. Mã xã cư trú (Chuỗi, tối đa 5). Mã đơn vị hành chính cấp xã. Theo Bảng 1 (XML1) chuẩn dữ
    ''' liệu đầu ra QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ 3176/QĐ-BYT. Áp dụng danh mục đơn vị
    ''' hành chính sau sắp xếp từ 01/7/2025.
    ''' </summary>
    Public Property MAXA_CU_TRU As String

    ''' <summary>
    ''' 16. Điện thoại (Chuỗi, tối đa 15). Số điện thoại liên hệ. Theo Bảng 1 (XML1) chuẩn dữ liệu đầu
    ''' ra QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ 3176/QĐ-BYT.
    ''' </summary>
    Public Property DIEN_THOAI As String

    ''' <summary>
    ''' 17. Mã thẻ BHYT (Chuỗi). Mã thẻ BHYT của người bệnh; nhiều thẻ cách nhau bằng dấu chấm phẩy.
    ''' Theo Bảng 1 (XML1) chuẩn dữ liệu đầu ra QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ
    ''' 3176/QĐ-BYT.
    ''' </summary>
    Public Property MA_THE_BHYT As String

    ''' <summary>
    ''' 18. Họ tên cha (Chuỗi, tối đa 255). Áp dụng với trẻ em. Theo Bảng 8 (XML8 - chỉ tiêu dữ liệu tóm
    ''' tắt hồ sơ bệnh án) QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ 3176/QĐ-BYT.
    ''' </summary>
    Public Property HO_TEN_CHA As String

    ''' <summary>
    ''' 19. Họ tên mẹ (Chuỗi, tối đa 255). Áp dụng với trẻ em. Theo Bảng 8 (XML8 - chỉ tiêu dữ liệu tóm
    ''' tắt hồ sơ bệnh án) QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ 3176/QĐ-BYT.
    ''' </summary>
    Public Property HO_TEN_ME As String

    ''' <summary>
    ''' 20. Người giám hộ (Chuỗi, tối đa 255). Họ tên người giám hộ (nếu có). Theo Bảng 8 (XML8 - chỉ
    ''' tiêu dữ liệu tóm tắt hồ sơ bệnh án) QĐ 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ 3176/QĐ-BYT.
    ''' </summary>
    Public Property NGUOI_GIAM_HO As String

    ''' <summary>
    ''' 21. Tình trạng lúc sinh (Chuỗi, tối đa 255). Đẻ thường/đẻ mổ/đẻ khó; đẻ đủ tháng/thiếu tháng; bị
    ''' ngạt lúc đẻ. Mã trường/kiểu/kích thước là đề xuất kỹ thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản
    ''' lý sức khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property TT_LUC_SINH As String

    ''' <summary>
    ''' 22. Cân nặng lúc sinh (Số, tối đa 6). Đơn vị gam. Mã trường/kiểu/kích thước là đề xuất kỹ thuật;
    ''' nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property CAN_NANG_LUC_SINH As Decimal?

    ''' <summary>
    ''' 23. Dị tật bẩm sinh (Chuỗi, tối đa 1024). Mô tả dị tật bẩm sinh (nếu có). Mã trường/kiểu/kích
    ''' thước là đề xuất kỹ thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm
    ''' QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property DI_TAT_BAM_SINH As String

    ''' <summary>
    ''' 24. Hút thuốc lá, thuốc lào (Chuỗi, tối đa 255). Tình trạng hút thuốc (có/không/đã bỏ) và mức
    ''' độ. Mã trường/kiểu/kích thước là đề xuất kỹ thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức
    ''' khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property HUT_THUOC As String

    ''' <summary>
    ''' 25. Uống rượu, bia (Chuỗi, tối đa 255). Tình trạng và mức độ sử dụng rượu, bia. Mã
    ''' trường/kiểu/kích thước là đề xuất kỹ thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá
    ''' nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property RUOU_BIA As String

    ''' <summary>
    ''' 26. Sử dụng ma túy (Chuỗi, tối đa 255). Tình trạng sử dụng ma túy. Mã trường/kiểu/kích thước là
    ''' đề xuất kỹ thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ
    ''' 831/QĐ-BYT.
    ''' </summary>
    Public Property MA_TUY As String

    ''' <summary>
    ''' 27. Hoạt động thể lực (Chuỗi, tối đa 255). Mức độ hoạt động thể lực thường xuyên. Mã
    ''' trường/kiểu/kích thước là đề xuất kỹ thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá
    ''' nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property HOAT_DONG_THE_LUC As String

    ''' <summary>
    ''' 28. Yếu tố tiếp xúc nghề nghiệp, môi trường (Chuỗi, tối đa 1024). Yếu tố nguy cơ tiếp xúc tại
    ''' nơi làm việc/môi trường sống và thời gian tiếp xúc. Mã trường/kiểu/kích thước là đề xuất kỹ
    ''' thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property YT_TIEP_XUC As String

    ''' <summary>
    ''' 29. Dị ứng thuốc (Chuỗi, tối đa 1024). Tên thuốc gây dị ứng và biểu hiện. Mã trường/kiểu/kích
    ''' thước là đề xuất kỹ thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm
    ''' QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property DI_UNG_THUOC As String

    ''' <summary>
    ''' 30. Dị ứng hóa chất, mỹ phẩm (Chuỗi, tối đa 1024). Tác nhân và biểu hiện dị ứng. Mã
    ''' trường/kiểu/kích thước là đề xuất kỹ thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá
    ''' nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property DI_UNG_HOA_CHAT As String

    ''' <summary>
    ''' 31. Dị ứng thực phẩm (Chuỗi, tối đa 1024). Tác nhân và biểu hiện dị ứng. Mã trường/kiểu/kích
    ''' thước là đề xuất kỹ thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm
    ''' QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property DI_UNG_THUC_PHAM As String

    ''' <summary>
    ''' 32. Dị ứng khác (Chuỗi, tối đa 1024). Các dị ứng khác. Mã trường/kiểu/kích thước là đề xuất kỹ
    ''' thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property DI_UNG_KHAC As String

    ''' <summary>
    ''' 33. Khuyết tật (Chuỗi, tối đa 1024). Khuyết tật thính lực, thị lực, tay, chân, cong vẹo cột
    ''' sống, khe hở môi/vòm miệng, khác. Mã trường/kiểu/kích thước là đề xuất kỹ thuật; nội dung chỉ
    ''' tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property KHUYET_TAT As String

    ''' <summary>
    ''' 34. Tiền sử bệnh tật bản thân (Chuỗi). Các bệnh đã mắc; khuyến nghị kèm mã ICD-10, nhiều mã cách
    ''' nhau bằng dấu chấm phẩy. Mã trường/kiểu/kích thước là đề xuất kỹ thuật; nội dung chỉ tiêu bám
    ''' mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property TIEN_SU_BAN_THAN As String

    ''' <summary>
    ''' 35. Tiền sử phẫu thuật (Chuỗi). Loại phẫu thuật, năm phẫu thuật. Mã trường/kiểu/kích thước là đề
    ''' xuất kỹ thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ
    ''' 831/QĐ-BYT.
    ''' </summary>
    Public Property TIEN_SU_PHAU_THUAT As String

    ''' <summary>
    ''' 36. Tiền sử gia đình (Chuỗi). Bệnh của người thân trong gia đình và quan hệ với người được quản
    ''' lý. Mã trường/kiểu/kích thước là đề xuất kỹ thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức
    ''' khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property TIEN_SU_GIA_DINH As String

    ''' <summary>
    ''' 37. Tiền sử sản phụ khoa (Chuỗi). Áp dụng với nữ: số lần có thai, đẻ đủ tháng, đẻ non, sảy thai,
    ''' phá thai, số con hiện sống; bệnh phụ khoa. Mã trường/kiểu/kích thước là đề xuất kỹ thuật; nội
    ''' dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property TIEN_SU_SAN_PHU_KHOA As String

    ''' <summary>
    ''' 38. Biện pháp tránh thai (Chuỗi, tối đa 255). Biện pháp tránh thai đang sử dụng. Mã
    ''' trường/kiểu/kích thước là đề xuất kỹ thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá
    ''' nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property BIEN_PHAP_TRANH_THAI As String

    ''' <summary>
    ''' 39. Tiêm chủng (Chuỗi (JSON)). Không bắt buộc. Kho dữ liệu ưu tiên lấy thông tin tiêm chủng từ
    ''' Hệ thống thông tin tiêm chủng quốc gia; cơ sở chỉ gửi khi hệ thống này chưa có dữ liệu, dạng
    ''' chuỗi JSON (mảng các mũi tiêm: vắc xin, mũi, ngày tiêm, phản ứng). Mã trường/kiểu/kích thước là
    ''' đề xuất kỹ thuật.
    ''' </summary>
    Public Property TIEM_CHUNG As String

    ''' <summary>
    ''' 40. Ngày khám gần nhất (Chuỗi, tối đa 12). Định dạng yyyymmddHHmm. Mã trường/kiểu/kích thước là
    ''' đề xuất kỹ thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ
    ''' 831/QĐ-BYT.
    ''' </summary>
    Public Property NGAY_KHAM As String

    ''' <summary>
    ''' 41. Chiều cao (Số, tối đa 5). Đơn vị cm. Mã trường/kiểu/kích thước là đề xuất kỹ thuật; nội dung
    ''' chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property CHIEU_CAO As Decimal?

    ''' <summary>
    ''' 42. Cân nặng (Chuỗi, tối đa 6). Đơn vị kg. Theo Bảng 1 (XML1) chuẩn dữ liệu đầu ra QĐ
    ''' 130/QĐ-BYT, sửa đổi bởi QĐ 4750/QĐ-BYT, QĐ 3176/QĐ-BYT.
    ''' </summary>
    Public Property CAN_NANG As String

    ''' <summary>
    ''' 43. Mạch (Số, tối đa 3). Đơn vị lần/phút. Mã trường/kiểu/kích thước là đề xuất kỹ thuật; nội
    ''' dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property MACH As Decimal?

    ''' <summary>
    ''' 44. Nhiệt độ (Số, tối đa 4). Đơn vị độ C. Mã trường/kiểu/kích thước là đề xuất kỹ thuật; nội
    ''' dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property NHIET_DO As Decimal?

    ''' <summary>
    ''' 45. Huyết áp tâm thu (Số, tối đa 3). Đơn vị mmHg. Mã trường/kiểu/kích thước là đề xuất kỹ thuật;
    ''' nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property HA_TAM_THU As Decimal?

    ''' <summary>
    ''' 46. Huyết áp tâm trương (Số, tối đa 3). Đơn vị mmHg. Mã trường/kiểu/kích thước là đề xuất kỹ
    ''' thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property HA_TAM_TRUONG As Decimal?

    ''' <summary>
    ''' 47. Nhịp thở (Số, tối đa 3). Đơn vị lần/phút. Mã trường/kiểu/kích thước là đề xuất kỹ thuật; nội
    ''' dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property NHIP_THO As Decimal?

    ''' <summary>
    ''' 48. Mã bệnh (kết luận khám) (Chuỗi, tối đa 100). Mã ICD-10 các bệnh được phát hiện, cách nhau
    ''' bằng dấu chấm phẩy. Mã trường/kiểu/kích thước là đề xuất kỹ thuật; nội dung chỉ tiêu bám mẫu Hồ
    ''' sơ quản lý sức khỏe cá nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property MA_BENH As String

    ''' <summary>
    ''' 49. Kết luận và tư vấn (Chuỗi). Kết luận khám và nội dung tư vấn, hẹn quản lý/điều trị. Mã
    ''' trường/kiểu/kích thước là đề xuất kỹ thuật; nội dung chỉ tiêu bám mẫu Hồ sơ quản lý sức khỏe cá
    ''' nhân ban hành kèm QĐ 831/QĐ-BYT.
    ''' </summary>
    Public Property KET_LUAN_TU_VAN As String

    ''' <summary>
    ''' 50. Mã cơ sở quản lý hồ sơ (Chuỗi, tối đa 5). Cơ sở đang quản lý hồ sơ sức khỏe. Mã
    ''' trường/kiểu/kích thước là đề xuất kỹ thuật phục vụ quản lý API.
    ''' </summary>
    Public Property MA_CSYT_QUAN_LY As String

    ''' <summary>
    ''' 51. Thời điểm cập nhật (Chuỗi, tối đa 12). Thời điểm cập nhật hồ sơ gần nhất, định dạng
    ''' yyyymmddHHmm. Mã trường/kiểu/kích thước là đề xuất kỹ thuật phục vụ quản lý API.
    ''' </summary>
    Public Property NGAY_CAP_NHAT As String

End Class
