# Cấu trúc source

DLL `KhoDuLieuSYT.dll` để phần mềm HIS (VB.NET) add reference, gửi dữ liệu lên Kho dữ liệu ngành Y tế
SYTHCM theo tài liệu [Đặc tả API Kho dữ liệu SYTHCM.docx](Đặc%20tả%20API%20Kho%20dữ%20liệu%20SYTHCM.docx)
(KDL-YT-API-POST v1.0).

## Thư mục

```text
data-warehouse-service/
├── KhoDuLieuSYT.sln
├── Directory.Build.props          # Option Strict/Explicit On, lock file NuGet
├── global.json                    # SDK dùng để build
├── .env.example                   # mẫu cấu hình: KDL_BASE_URL, KDL_USERNAME, KDL_PASSWORD
├── ci/verify.sh                   # restore → format → build → test (CI chạy đúng script này)
├── docs/
│   ├── Đặc tả API Kho dữ liệu SYTHCM.docx
│   └── source-structure.md        # file này
├── src/KhoDuLieuSYT/              # project DLL (net45 + netstandard2.0)
│   ├── KhoDuLieuSYT.vbproj
│   ├── Core/
│   │   ├── clsAPI.vb              # đọc cấu hình từ .env, lấy và giữ Access Token, gửi request
│   │   ├── DotEnv.vb              # đọc file .env (nội bộ)
│   │   ├── clsKDLBase.vb          # lớp cơ sở, có SEND_DATA()
│   │   ├── clsKetQua.vb           # kết quả Sở trả về: clsKetQua, clsBanGhiLoi, clsLoiTruong
│   │   ├── KdlJson.vb             # đọc/ghi JSON (nội bộ)
│   │   └── HttpTransport.vb       # gửi HTTP POST (nội bộ)
│   └── DuLieu/                    # 29 class, mỗi API trong tài liệu là một class
│       ├── clsHoatDongKhamBenh.vb   # mục 8 – Hoạt động khám bệnh
│       ├── clsBenhTatTuVong.vb      # mục 9 – Tình hình bệnh tật và tử vong tại bệnh viện
│       ├── clsKetQuaXetNghiem.vb    # mục 10 – Hoạt động cận lâm sàng – Phần kết quả xét nghiệm
│       ├── clsChanDoanHinhAnh.vb    # mục 11 – Hoạt động cận lâm sàng – Phần chẩn đoán hình ảnh
│       ├── clsGiayChungSinhMau01.vb # mục 12 – Giấy chứng sinh – Mẫu số 01
│       ├── clsGiayChungSinhMau02.vb # mục 13 – Giấy chứng sinh – Mẫu số 02 (mang thai hộ)
│       ├── clsGiayBaoTu.vb          # mục 14 – Giấy báo tử / Giấy chứng tử
│       ├── clsDanSo.vb              # mục 15 – Thông tin chung (Dân số)
│       ├── clsChamSocBaMe.vb        # mục 16 – Chăm sóc bà mẹ và trẻ em – Phần chăm sóc bà mẹ
│       ├── clsSucKhoeTreEm.vb       # mục 17 – Chăm sóc bà mẹ và trẻ em – Phần sức khỏe trẻ em
│       ├── clsTaiBienSanKhoa.vb     # mục 18 – Tình hình mắc và tử vong do tai biến sản khoa
│       ├── clsPhuKhoaUngThuCTC.vb   # mục 19 – Hoạt động khám, chữa phụ khoa và sàng lọc ung thư cổ tử cung
│       ├── clsKHHGDPhaThai.vb       # mục 20 – Hoạt động KHHGĐ và phá thai
│       ├── clsPhongChongBenh.vb     # mục 21 – Hoạt động phòng chống sốt rét, HIV/AIDS, TNTT, Lao, Phong và Sức khỏe tâm thần
│       ├── clsBenhTruyenNhiem.vb    # mục 22 – Tình hình mắc và tử vong bệnh truyền nhiễm gây dịch
│       ├── clsBenhKhongLayNhiem.vb  # mục 23 – Hoạt động phát hiện, quản lý điều trị bệnh không lây nhiễm
│       ├── clsTuVongCongDong.vb     # mục 24 – Báo cáo tình hình tử vong tại cộng đồng
│       ├── clsHoSoSucKhoe.vb        # mục 25 – Hồ sơ sức khỏe điện tử
│       ├── clsTomTatBenhAn.vb       # mục 26 – Tóm tắt bệnh án
│       ├── clsHoatDongDieuTri.vb    # mục 27 – Hoạt động điều trị
│       ├── clsPhauThuatThuThuat.vb  # mục 28 – Hoạt động phẫu thuật, thủ thuật
│       ├── clsDuocSuDungThuoc.vb    # mục 29 – Dược bệnh viện – Phần sử dụng thuốc theo đợt KCB
│       ├── clsDuocNhapXuatTon.vb    # mục 30 – Dược bệnh viện – Phần nhập, xuất, tồn kho thuốc
│       ├── clsTrangThietBi.vb       # mục 31 – Trang thiết bị y tế
│       ├── clsChiPhiKCB.vb          # mục 32 – Hoạt động tài chính - thu chi ngân sách – Phần chi phí KCB theo đợt điều trị
│       ├── clsThuChiTheoKy.vb       # mục 33 – Hoạt động tài chính - thu chi ngân sách – Phần tổng hợp thu, chi theo kỳ
│       ├── clsDeAn06.vb             # mục 34 – báo cáo theo Đề án 06 của Chính phủ đối với ngành Y tế
│       ├── clsSucKhoeSinhSan.vb     # mục 35 – Hoạt động sức khỏe sinh sản
│       └── clsNhanLucYTe.vb         # mục 36 – Tình hình nhân lực y tế
└── tests/KhoDuLieuSYT.Tests/      # xUnit
    ├── SendDataTests.vb           # luồng token, 401, lỗi, .env
    └── DuLieuTests.vb             # mỗi class đúng endpoint và đúng danh sách trường theo tài liệu
```

## Luồng gửi

```text
HIS gán property → objHoSo.SEND_DATA()
  → đọc .env (KDL_BASE_URL, KDL_USERNAME, KDL_PASSWORD)
  → clsAPI lấy Access Token (POST /auth/token, giữ lại dùng chung, hiệu lực 3 giờ)
  → POST endpoint của class với body {"data":[...]}
  → 401: lấy token mới, gửi lại một lần
  → trả clsKetQua đúng như Sở trả về (code, message, total, totalError, data)
```

## Cách HIS dùng

Chép `.env.example` thành `.env`, đặt cùng thư mục file `.exe` của HIS, điền địa chỉ API, tài khoản, mật khẩu.
Trong code không gán địa chỉ hay tài khoản. Biến môi trường cùng tên (nếu có) được ưu tiên hơn file `.env`.
Giá trị có dấu `#` hoặc khoảng trắng phải bọc trong nháy đơn (`KDL_PASSWORD='Abc #2025'`), không thì phần từ ` #`
trở đi bị coi là chú thích.

```vb
Dim objHoSo As New clsHoSoSucKhoe
objHoSo.MA_CSKCB = "XXXX"
objHoSo.MA_BN = "XXXXWWW"
objHoSo.MA_HSSK = "CCCCCC"
Dim ketQua = objHoSo.SEND_DATA()
If Not ketQua.THANH_CONG Then
    ' ketQua.HTTP_STATUS / ketQua.MESSAGE: lý do (sai tài khoản 401, Kho bận 503...)
    ' ketQua.DATA(i).ERRORS: trường nào lỗi, lý do gì
End If
```

## Quy ước

- Tên class: `cls` + tên nhóm dữ liệu không dấu, ví dụ `clsHoSoSucKhoe`.
- Tên property: đúng tên trường (cột "Chỉ tiêu") trong tài liệu, phân biệt hoa thường.
- Kiểu: "Chuỗi" → `String`, "Số" → `Decimal?`. Trường không có dữ liệu để `Nothing`, gửi lên là `null`.
- Không tự kiểm tra dữ liệu, trùng hay danh mục: Kho dữ liệu kiểm tra và trả lỗi trong `clsKetQua`.

## Thêm một API

1. Tạo `src/KhoDuLieuSYT/DuLieu/cls<TenNhom>.vb`, `Inherits clsKDLBase`.
2. Override `ENDPOINT` bằng endpoint ở mục 6 tài liệu.
3. Mỗi dòng bảng trường của API là một property, giữ đúng tên, kiểu và thứ tự.
