#!/bin/sh
# Single verification entrypoint for the dotnet-verify CI job and for local runs:
#   sh ci/verify.sh
# Every step stops the run with its own message; nothing is skipped silently.
set -eu

cd "$(dirname "$0")/.."

fail() {
  echo "verify: $*" >&2
  exit 1
}

step() {
  printf '\n==> %s\n' "$*"
}

step "dotnet restore"
dotnet restore DataWarehouseService.sln || fail "dotnet restore failed"

step "dotnet format whitespace"
# Syntax-only, no compile; style rules are enforced by the build below
# (EnforceCodeStyleInBuild in Directory.Build.props).
dotnet format whitespace DataWarehouseService.sln --verify-no-changes \
  || fail "files need formatting; run dotnet format whitespace DataWarehouseService.sln"

step "dotnet build"
# Warnings are errors: Option Strict/Explicit problems must not slip through.
dotnet build DataWarehouseService.sln -c Release --no-restore -warnaserror \
  || fail "dotnet build failed"

step "dotnet test"
dotnet test DataWarehouseService.sln -c Release --no-build \
  || fail "dotnet test failed"

echo
echo "verify: all checks passed"
