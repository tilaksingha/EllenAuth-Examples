# EllenAuth — Go Website Example Project

A complete, runnable **Go website** (standard-library `net/http` server,
zero dependencies): login, register with license key, license-only login,
and a session-protected dashboard showing subscription + expiry. The
browser never sees your app secret — it talks to this server's `/api/*`
endpoints and the server talks to EllenAuth with the SDK.

## Run

Requirements: Go ≥ 1.21.

```bash
# Configure via environment (defaults in main.go are placeholders):
export ELLEN_APP_NAME=MyApp
export ELLEN_OWNER_ID=your_ownerid_here
export ELLEN_SECRET=paste_secret_here
# PowerShell: $env:ELLEN_APP_NAME="MyApp"; $env:ELLEN_OWNER_ID="…"; $env:ELLEN_SECRET="…"

go run .          # -> http://127.0.0.1:8788
```

## How it works

| Piece | Where |
|---|---|
| `POST /api/login` | `main.go` — fresh SDK client per request (`Init` + `Login`), returns `{ok, message, code, user}` |
| `POST /api/register` | `main.go` — `Register` + auto-login |
| `POST /api/license` | `main.go` — key-only login |
| `/dashboard` | `main.go` — session-cookie protected; shows username, subscription, expiry stored server-side at login |
| `/logout` | `main.go` |
| Sign-in page | inline `page` in `main.go` — login/register toggle + signed-in panel |

Sessions here are a demo-grade in-memory map keyed by a random HttpOnly
cookie id, holding only display info from the login response. For
production, store the EllenAuth session token server-side, validate with
`auth.Check()`, and add HTTPS + rate limiting.

Failures return the exact server reason + machine `code`
(`Invalid username or password` / `invalid_login`, …).

## Project layout

```text
go/website/
├── main.go             server (routes + inline pages + demo sessions)
├── go.mod              module + replace -> ./ellenauth
├── ellenauth/          vendored SDK copy (mirror of ../../../sdk/go/)
│   ├── EllenAuth.go
│   └── go.mod
└── README.md
```

> **Vendored SDK:** `ellenauth/` mirrors
> [`sdk/go/`](../../../sdk/go) so this folder builds on its own. Refresh
> copies with the repo-root `scripts/sync-vendored-sdk.ps1`.
