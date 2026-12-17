# KhoDuLieuSYT

DLL VB.NET để phần mềm HIS gửi dữ liệu lên Kho dữ liệu ngành Y tế SYTHCM theo tài liệu
KDL-YT-API-POST v1.0. Cấu trúc source và cách dùng: [docs/source-structure.md](docs/source-structure.md).

## Build

Cần .NET SDK 10 (xem `global.json`). Build ra cả bản `net45` (cho HIS chạy .NET Framework 4.5 → 4.8)
và `netstandard2.0`:

```sh
dotnet build KhoDuLieuSYT.sln -c Release
```

HIS add reference tới `src/KhoDuLieuSYT/bin/Release/net45/KhoDuLieuSYT.dll`, chép kèm
`Newtonsoft.Json.dll` và `KhoDuLieuSYT.xml` (gợi ý IntelliSense).

### Newtonsoft.Json

DLL dùng Newtonsoft.Json 13.0.0.0. Nếu HIS đã có Newtonsoft.Json bản khác thì **không** chép đè lung tung:
dùng bản 13.0.3 (tương thích ngược với bản cũ) và thêm binding redirect vào file `.exe.config` của HIS,
để cả HIS và DLL cùng dùng một bản:

```xml
<runtime>
  <assemblyBinding xmlns="urn:schemas-microsoft-com:asm.v1">
    <dependentAssembly>
      <assemblyIdentity name="Newtonsoft.Json" publicKeyToken="30ad4fe6b2a6aeed" culture="neutral" />
      <bindingRedirect oldVersion="0.0.0.0-13.0.0.0" newVersion="13.0.0.0" />
    </dependentAssembly>
  </assemblyBinding>
</runtime>
```

## Cấu hình

Chép [.env.example](.env.example) thành `.env`, đặt cùng thư mục file `.exe` của HIS, điền `KDL_BASE_URL`,
`KDL_USERNAME`, `KDL_PASSWORD`. Không commit file `.env`.
Mật khẩu có dấu `#` hoặc khoảng trắng thì bọc trong nháy đơn: `KDL_PASSWORD='Abc #2025'`.

## Kiểm tra

```sh
sh ci/verify.sh
```
