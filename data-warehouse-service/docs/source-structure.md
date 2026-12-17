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
│   └── DuLieu/                    # mỗi API trong tài liệu là một class
│       └── clsHoSoSucKhoe.vb      # mục 25 – API Hồ sơ sức khỏe điện tử
└── tests/KhoDuLieuSYT.Tests/      # xUnit
    └── SendDataTests.vb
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
