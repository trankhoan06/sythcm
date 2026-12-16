# Cấu trúc source

Khung ứng dụng VB.NET dựng theo layout của `water-works/reference-data-service` (Go), đổi sang
ASP.NET Core. Mỗi thư mục Go có thư mục tương ứng:

```text
src/DataWarehouse.Api/
  Program.vb              composition root (cmd/api): đọc config, mở PostgreSQL/Redis, chạy Kestrel
  Config/                 cấu hình từ biến môi trường, .env cho LOCAL (internal/config)
  Router/                 đăng ký service, middleware chung, /health, 404/405, nhóm /api/v1 (internal/router)
  Middleware/             request id, access log, bắt exception (internal/middleware)
  HandleError/            AppError, ApiResponse theo mục 5 tài liệu đặc tả (internal/handleError)
  Pkg/Db/                 NpgsqlDataSource (internal/pkg/db)
  Pkg/Redis/              StackExchange.Redis (internal/pkg/redis)
  Modules/<Module>/       chưa có; tạo khi làm từng nhóm dữ liệu (internal/modules/<module>)
    Model/                kiểu dữ liệu bản ghi, Validate() theo bảng trường của tài liệu đặc tả
    Business/             use case và quy tắc nghiệp vụ; khai báo interface store, không biết DB
    Repository/           cài đặt interface store bằng Npgsql
  Transport/Http/         handler HTTP; JsonBody đọc {"data":[...]} dùng chung (internal/transport/http)
tests/DataWarehouse.Api.Tests/   xUnit, cùng cây thư mục với src
api/openapi/              hợp đồng HTTP
db/migrations/            migration SQL (golang-migrate)
ci/                       verify.sh dùng chung cho CI và máy local
docs/                     tài liệu thiết kế
```

## Hướng phụ thuộc

`Transport → Business ← Repository`, cả ba dùng `Model`. Business không import Npgsql hay
Repository; Repository tham chiếu Business chỉ để cài đặt interface store.

## Lỗi và response

- Mọi response (thành công, nhận một phần, lỗi) là `ApiResponse`:
  `{"code","message","total","totalError","data"}`. Format này lấy theo tài liệu đặc tả, không
  dùng D2 envelope của reference-data-service.
- Module không định nghĩa kiểu lỗi riêng. Dùng các factory của `HandleError.AppError`
  (`InvalidRequest`, `NoValidRecord`, `Db`, `Internal`, `ForStatus`). `Db(ex)` trả 503 khi lỗi DB là
  tạm thời (mất kết nối, timeout) theo mục 5.4, còn lại 500.
  Transport chỉ `Throw`; `ExceptionMiddleware` ghi response.
- Lỗi từng bản ghi dùng `RecordError`/`FieldError`, `rule` lấy từ `ValidationRules`.
- Thông báo cho client đặt ở `HandleError/Messages.vb`.

## Thêm một nhóm dữ liệu (ví dụ `medical-care`)

1. Migration bảng trong `db/migrations/`.
2. `Modules/MedicalCare/Model`: lớp bản ghi theo bảng trường của tài liệu đặc tả (mục 8.2), và
   `Validate()` trả `RecordError` cho từng bản ghi.
3. `Modules/MedicalCare/Business`: use case "nhận lô bản ghi": validate, kiểm tra trùng, ghi các
   bản ghi hợp lệ, trả `ApiResponse` (200 khi có bản ghi ghi được; `AppError.NoValidRecord` khi
   không bản ghi nào hợp lệ).
4. `Modules/MedicalCare/Repository`: ghi bằng `NpgsqlDataSource` (lấy qua DI).
5. `Transport/Http`: handler gọi `JsonBody.ReadDataAsync` (trả từng bản ghi dạng `JsonElement`), rồi
   gọi use case. Model đọc giá trị từ `JsonElement` trong `Validate()` để sai kiểu chỉ thành lỗi
   `DATA_TYPE` của bản ghi đó, không làm hỏng cả lô.
6. Đăng ký route trong `AppRouter.MapApiV1`, thêm path vào `api/openapi/openapi.yaml`.
