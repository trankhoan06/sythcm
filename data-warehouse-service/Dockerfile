# syntax=docker/dockerfile:1
# Bump the SDK and runtime tags together with the SDK version in global.json
# (used by ../.github/workflows/verify.yml at the repo root). Pin them by digest (tag@sha256:...) before the first release.

# The SDK runs on the build host and publishes a portable, framework-dependent
# app, so the arm64 and amd64 images are built without emulating the compiler.
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY global.json Directory.Build.props ./
COPY src/DataWarehouse.Api/DataWarehouse.Api.vbproj src/DataWarehouse.Api/
RUN dotnet restore src/DataWarehouse.Api/DataWarehouse.Api.vbproj
COPY src/ src/
RUN dotnet publish src/DataWarehouse.Api/DataWarehouse.Api.vbproj -c Release --no-restore -o /out \
    -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
# The base image ships a non-root "app" user with a numeric UID ($APP_UID), so
# Kubernetes runAsNonRoot can verify it.
USER $APP_UID
WORKDIR /app
COPY --from=build /out/ ./
EXPOSE 8080
ENTRYPOINT ["dotnet", "DataWarehouse.Api.dll"]
