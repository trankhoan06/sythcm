# data-warehouse-service

Kho dữ liệu ngành Y tế – giai đoạn 1 (SYTHCM). Service VB.NET (ASP.NET Core, .NET 10), layout
dựng theo `water-works/reference-data-service`.

## Đọc trước khi làm

1. [README.md](README.md): stack, chạy LOCAL, kiểm tra.
2. [docs/source-structure.md](docs/source-structure.md): layout, hướng phụ thuộc, cách thêm nhóm dữ liệu.
3. [api/openapi/openapi.yaml](api/openapi/openapi.yaml): format response chung.
4. Tài liệu nghiệp vụ gốc: `Đặc tả API Kho dữ liệu SYTHCM.docx` (KDL-YT-API-POST v1.0). Không có
   quy tắc trong tài liệu thì báo lại, không tự đặt ra.

## Local facts

- Kiểm tra: `sh ci/verify.sh` (GitHub Actions `../.github/workflows/verify.yml` ở gốc repo chạy đúng script này).
- VB: `Option Strict On`; build với `-warnaserror`. Không `Await` trong `Catch`/`Finally`.
- Response theo mục 5 tài liệu đặc tả (`code`, `message`, `total`, `totalError`, `data`), không
  dùng D2 envelope.
