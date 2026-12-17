# KhoDuLieuSYT

DLL VB.NET cho HIS gửi dữ liệu lên Kho dữ liệu SYTHCM. Đây là phía gửi, không phải server nhận.

## Đọc trước khi làm

1. [docs/source-structure.md](docs/source-structure.md): cấu trúc, luồng gửi, quy ước, cách thêm API.
2. Tài liệu gốc: `docs/Đặc tả API Kho dữ liệu SYTHCM.docx`. Không có trong tài liệu thì hỏi lại, không tự đặt ra.

## Local facts

- Kiểm tra: `sh ci/verify.sh` (GitHub Actions `../.github/workflows/verify.yml` chạy đúng script này).
- VB `Option Strict On`, build `-warnaserror`. DLL phải chạy được trên .NET Framework 4.5: không dùng API chỉ có ở .NET mới.
- `SEND_DATA()` trả nguyên kết quả Sở trả về; không tự kiểm tra trùng/danh mục.
