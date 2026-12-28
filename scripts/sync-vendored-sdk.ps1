# sync-vendored-sdk.ps1 — refresh every vendored SDK copy from sdk/ (source of truth).
#
# Run from the repo root after changing anything under sdk/:
#   powershell -File scripts/sync-vendored-sdk.ps1
#
# Each segregated example project vendors its own SDK copy so the folder
# builds standalone (download-one-folder-and-build, like the KeyAuth
# example repos). This script copies sdk/* over all of them and reports
# which ones changed, so SDK fixes never silently drift between projects.

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot

$map = @(
    @('sdk/cpp/EllenAuth.hpp',                       'examples/cpp/exe/include/EllenAuth.hpp'),
    @('sdk/cpp/EllenAuth.hpp',                       'examples/cpp/dll/include/EllenAuth.hpp'),
    @('sdk/csharp/EllenAuth.cs',                     'examples/csharp/exe/EllenAuth.cs'),
    @('sdk/csharp/EllenAuth.cs',                     'examples/csharp/dll/EllenAuth.cs'),
    @('sdk/csharp/EllenAuth.cs',                     'examples/csharp/website/EllenAuth.cs'),
    @('sdk/python/EllenAuth/__init__.py',            'examples/python/exe/EllenAuth/__init__.py'),
    @('sdk/python/EllenAuth/__init__.py',            'examples/python/dll/EllenAuth/__init__.py'),
    @('sdk/python/EllenAuth/__init__.py',            'examples/python/website/EllenAuth/__init__.py'),
    @('sdk/javascript/EllenAuth.js',                 'examples/javascript/node/EllenAuth.js'),
    @('sdk/javascript/EllenAuth.js',                 'examples/javascript/website/EllenAuth.js'),
    @('sdk/go/EllenAuth.go',                         'examples/go/exe/ellenauth/EllenAuth.go'),
    @('sdk/go/go.mod',                               'examples/go/exe/ellenauth/go.mod'),
    @('sdk/go/EllenAuth.go',                         'examples/go/website/ellenauth/EllenAuth.go'),
    @('sdk/go/go.mod',                               'examples/go/website/ellenauth/go.mod'),
    @('sdk/php/EllenAuth.php',                       'examples/php/website/lib/EllenAuth.php'),
    @('sdk/php/EllenAuth.php',                       'examples/php/cli/EllenAuth.php'),
    @('sdk/java/com/ellenauth/EllenAuth.java',       'examples/java/exe/src/main/java/com/ellenauth/EllenAuth.java'),
    @('sdk/java/com/ellenauth/EllenAuth.java',       'examples/java/apk/app/src/main/java/com/ellenauth/EllenAuth.java'),
    @('sdk/rust/Cargo.toml',                         'examples/rust/exe/ellenauth/Cargo.toml'),
    @('sdk/rust/src/lib.rs',                         'examples/rust/exe/ellenauth/src/lib.rs')
)

$updated = 0; $unchanged = 0
foreach ($pair in $map) {
    $src = Join-Path $root $pair[0]
    $dst = Join-Path $root $pair[1]
    if (-not (Test-Path $src)) { throw "missing source: $($pair[0])" }
    New-Item -ItemType Directory -Force (Split-Path $dst) | Out-Null
    $srcHash = (Get-FileHash $src).Hash
    $dstHash = if (Test-Path $dst) { (Get-FileHash $dst).Hash } else { '' }
    if ($srcHash -ne $dstHash) {
        Copy-Item $src $dst -Force
        Write-Host "updated  $($pair[1])"
        $updated++
    } else {
        $unchanged++
    }
}
Write-Host "`nDone: $updated updated, $unchanged already in sync ($($map.Count) vendored copies)."
