#!/usr/bin/env bash
set -euo pipefail

script_dir="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
app_project="$script_dir/../IronmanApp/IronmanApp.csproj"

dotnet ef database update \
  --project "$app_project" \
  --startup-project "$app_project" \
  --context ApplicationDbContext \
  -- \
  --environment Development

  # now go run CreateTables.sql