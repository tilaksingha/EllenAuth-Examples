# EllenAuth — Go EXE Example Project

A complete, runnable **Go command-line application** (standard library
only — the SDK has zero dependencies beyond the Go toolchain):
`init → login / register / license → user panel → session check →
variables → upgrade → log → logout`.

## Run

Requirements: Go ≥ 1.21.

```bash
# 1. Put your credentials in main.go (CONFIG block at the top):
#    appName / ownerID / secret / version from your dashboard Application.

go run .                # interactive menu
go run . login <user> <pass>
go run . register <user> <pass> <license-key>
go run . license <license-key>

go build -o ellenauth-go-example .   # standalone binary
```

## What it demonstrates

| Menu | SDK call | Notes |
|---|---|---|
| 1 Login | `auth.Login(user, pass, hwid)` | Panel parsed from the response `info` object |
| 2 Register | `auth.Register(user, pass, key, email, hwid)` | One-time key → HWID-bound account |
| 3 License only | `auth.License(key, hwid)` | Key-only session |
| 4 Check | `auth.Check()` | Session token still valid? |
| 5 My info | cached `info` | username, subscription, level, status, expiry |
| 6 Variables | `auth.GetVar(name)` / `auth.SetVar(name, data)` | Per-user storage |
| 7 Upgrade | `auth.Upgrade(user, newKey)` | Redeem another key |
| 8 Log | `auth.Log(message, pcuser)` | Event visible in the dashboard |
| 9 Forgot | `auth.Forgot(user, email)` | Reset link/code by email |
| 10 App info | `auth.FetchStats()` | App info from the server |
| 11 Logout | `auth.Logout()` | Server-side session invalidation |

HWID comes from `auth.HWID()` (stable per-machine value in the SDK) and is
passed explicitly. Every failure prints the exact server reason from the
error/response: `Login failed: HWID mismatch (code=hwid_mismatch)`.

## Project layout

```text
go/exe/
├── main.go             the app (CONFIG block + menu + argv mode)
├── go.mod              module + replace -> ./ellenauth
├── ellenauth/          vendored SDK copy (mirror of ../../../sdk/go/)
│   ├── EllenAuth.go
│   └── go.mod
└── README.md
```

> **Vendored SDK:** `ellenauth/` mirrors
> [`sdk/go/`](../../../sdk/go) so this folder builds on its own. Refresh
> copies with the repo-root `scripts/sync-vendored-sdk.ps1`.
