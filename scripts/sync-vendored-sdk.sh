#!/usr/bin/env bash
# sync-vendored-sdk.sh — refresh every vendored SDK copy from sdk/ (source of truth).
#
# Run from the repo root after changing anything under sdk/:
#   bash scripts/sync-vendored-sdk.sh
#
# Each segregated example project vendors its own SDK copy so the folder
# builds standalone. This script copies sdk/* over all of them and reports
# which ones changed. (Windows equivalent: scripts/sync-vendored-sdk.ps1)
set -euo pipefail
cd "$(dirname "$0")/.."

copy_one() {
  local src="$1" dst="$2"
  mkdir -p "$(dirname "$dst")"
  if [ -f "$dst" ] && cmp -s "$src" "$dst"; then
    return
  fi
  cp "$src" "$dst"
  echo "updated  $dst"
}

copy_one sdk/cpp/EllenAuth.hpp                  examples/cpp/exe/include/EllenAuth.hpp
copy_one sdk/cpp/EllenAuth.hpp                  examples/cpp/dll/include/EllenAuth.hpp
copy_one sdk/csharp/EllenAuth.cs                examples/csharp/exe/EllenAuth.cs
copy_one sdk/csharp/EllenAuth.cs                examples/csharp/dll/EllenAuth.cs
copy_one sdk/csharp/EllenAuth.cs                examples/csharp/website/EllenAuth.cs
copy_one sdk/python/EllenAuth/__init__.py       examples/python/exe/EllenAuth/__init__.py
copy_one sdk/python/EllenAuth/__init__.py       examples/python/dll/EllenAuth/__init__.py
copy_one sdk/python/EllenAuth/__init__.py       examples/python/website/EllenAuth/__init__.py
copy_one sdk/javascript/EllenAuth.js            examples/javascript/node/EllenAuth.js
copy_one sdk/javascript/EllenAuth.js            examples/javascript/website/EllenAuth.js
copy_one sdk/go/EllenAuth.go                    examples/go/exe/ellenauth/EllenAuth.go
copy_one sdk/go/go.mod                          examples/go/exe/ellenauth/go.mod
copy_one sdk/go/EllenAuth.go                    examples/go/website/ellenauth/EllenAuth.go
copy_one sdk/go/go.mod                          examples/go/website/ellenauth/go.mod
copy_one sdk/php/EllenAuth.php                  examples/php/website/lib/EllenAuth.php
copy_one sdk/php/EllenAuth.php                  examples/php/cli/EllenAuth.php
copy_one sdk/java/com/ellenauth/EllenAuth.java  examples/java/exe/src/main/java/com/ellenauth/EllenAuth.java
copy_one sdk/java/com/ellenauth/EllenAuth.java  examples/java/apk/app/src/main/java/com/ellenauth/EllenAuth.java
copy_one sdk/rust/Cargo.toml                    examples/rust/exe/ellenauth/Cargo.toml
copy_one sdk/rust/src/lib.rs                    examples/rust/exe/ellenauth/src/lib.rs

echo "Done."
