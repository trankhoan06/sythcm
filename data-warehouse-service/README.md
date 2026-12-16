# data-warehouse-service

Kho dữ liệu ngành Y tế – giai đoạn 1 (SYTHCM): tiếp nhận dữ liệu từ các đơn vị y tế qua API POST
theo tài liệu **Đặc tả API POST Kho dữ liệu SYTHCM** (KDL-YT-API-POST v1.0).

## Trạng thái

Mới dựng khung ứng dụng VB.NET và môi trường LOCAL. Chưa có API nghiệp vụ: `/auth/token` và 30
API dữ liệu (mục 6 tài liệu đặc tả) làm ở các ticket sau.

**Nguồn khung:** `water-works/reference-data-service` (Go). Lấy lại phần khung: config, router,
middleware request id, bắt lỗi tập trung, kết nối PostgreSQL/Redis, migration SQL, Dockerfile và
CI verify. Viết lại bằng VB.NET. Format response đổi sang format của tài liệu đặc tả.

## Stack

- .NET 10 (LTS), VB.NET, ASP.NET Core (Kestrel).
- PostgreSQL 16 (`Npgsql`), Redis 7 (`StackExchange.Redis`, tuỳ chọn).
- Migration SQL chạy bằng golang-migrate.
- Test: xUnit + `Microsoft.AspNetCore.TestHost`.
- Docker.

## Tài liệu

- Cấu trúc source: [docs/source-structure.md](docs/source-structure.md)
- Hợp đồng HTTP: [api/openapi/openapi.yaml](api/openapi/openapi.yaml)

## Chạy LOCAL

### 1. Yêu cầu

- .NET SDK 10.0 (xem [global.json](global.json)).
- Docker và Docker Compose.

### 2. Biến môi trường

```bash
cp .env.example .env
```

| Biến | Mặc định | Ý nghĩa |
| --- | --- | --- |
| `PORT_APP` | `8080` | Cổng HTTP |
| `HOST_POSTGRES`, `PORT_POSTGRES` | `localhost`, `5432` | PostgreSQL |
| `USER_POSTGRES` | `postgres` | User PostgreSQL |
| `PASSWORD_POSTGRES` | **bắt buộc**, không có mặc định | Thiếu hoặc rỗng thì service không khởi động |
| `DB_POSTGRES` | `data_warehouse` | Tên database |
| `SSLMODE_POSTGRES` | `require` | `disable`, `allow`, `prefer`, `require`, `verify-ca`, `verify-full`; chỉ LOCAL đặt `disable` |
| `HOST_REDIS` | rỗng | Rỗng thì không kết nối Redis; có giá trị thì startup ping và dừng nếu không kết nối được |
| `PORT_REDIS` | `6379` | Cổng Redis |
| `PASSWORD_REDIS` | rỗng | Mật khẩu Redis |
| `DB_REDIS` | `0` | Số database Redis |

Không commit `.env`. Cổng phải là số 1–65535. Lỗi cấu hình chỉ nêu tên biến, không in giá trị.
File `.env` tồn tại nhưng không đọc được hoặc sai cú pháp thì service dừng. Biến đã có trong môi
trường được ưu tiên hơn `.env`.

### 3. Chạy PostgreSQL và Redis

```bash
docker compose up -d
```

### 4. Migration

```bash
docker run --rm -v "$(pwd)/db/migrations:/migrations" --network host migrate/migrate:v4.18.1 \
  -path /migrations -database "postgres://postgres:postgres@localhost:5432/data_warehouse?sslmode=disable" up
```

Tạo migration mới: `migrate create -ext sql -dir db/migrations -seq <migration_name>`.

### 5. Chạy API

```bash
dotnet run --project src/DataWarehouse.Api
```

### 6. Health check

```bash
curl http://localhost:8080/health
```

```json
{"status":"ok","service":"data-warehouse-service","req_id":"<uuid>"}
```

## Format response

Mọi response, kể cả 404, 405, 415, 413 và 500, dùng chung format ở mục 5 tài liệu đặc tả:

```json
{"code":404,"message":"Endpoint không tồn tại","total":0,"totalError":0,"data":[]}
```

Header `X-Request-Id` luôn có trong response: lặp lại giá trị gửi lên nếu hợp lệ, nếu không thì
sinh UUID. Lỗi 500 không trả chi tiết nội bộ; chi tiết chỉ ghi log kèm request id. Request quá 30
giây trả 503.

## Kiểm tra

```bash
sh ci/verify.sh
```

Script chạy lần lượt: `dotnet restore`, `dotnet format whitespace --verify-no-changes`, `dotnet build
-warnaserror`, `dotnet test`. Bước nào lỗi thì dừng và in thông báo riêng.

Build image:

```bash
docker build -t data-warehouse-service:local .
```

## CI (GitHub Actions)

[.github/workflows/verify.yml](../.github/workflows/verify.yml) ở gốc repo chạy khi mở pull request và khi
push lên `dev` hoặc `main`:

1. `dotnet-verify`: cài SDK theo `global.json` rồi chạy `sh ci/verify.sh`.
2. `docker-build`: build Docker image (chạy song song, có cache layer) để chắc Dockerfile còn chạy được.

Job release image (đẩy lên registry) chưa có.
