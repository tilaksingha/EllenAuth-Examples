# EllenAuth — JavaScript Website Example Project

A complete, runnable **website** (zero-dependency Node server + browser
page): login, register with license key, and license-only endpoints behind
a single page. The browser never sees your app secret — it talks to this
server's `/api/*` endpoints and the server talks to EllenAuth with the SDK.

## Run

Requirements: Node ≥ 18. No `npm install` needed (zero dependencies).

```bash
# Configure via environment (defaults in server.js are placeholders):
export ELLEN_APP_NAME=MyApp
export ELLEN_OWNER_ID=your_ownerid_here
export ELLEN_SECRET=paste_secret_here
# PowerShell: $env:ELLEN_APP_NAME="MyApp"; $env:ELLEN_OWNER_ID="…"; $env:ELLEN_SECRET="…"

node server.js        # -> http://127.0.0.1:8788
```

## How it works

| Piece | Where |
|---|---|
| `POST /api/login` | `server.js` — `auth.login(...)`, returns `{ok, message, code, user}` |
| `POST /api/register` | `server.js` — `auth.register(...)` + auto-login |
| `POST /api/license` | `server.js` — key-only login |
| Sign-in page | `index.html` — login/register toggle; on success shows a panel with username, subscription, level, expiry from the login response |
| Config | `ELLEN_*` env vars in `server.js` |

Failures return the exact server reason + machine `code`
(`Invalid username or password` / `invalid_login`, …) — display `message`.

## Production notes

- Keep the secret server-side only (this project is the pattern to copy);
  set it via environment/secret-store, never commit it.
- Add cookies/sessions around `/api/login` for persistent sign-ins (store
  the EllenAuth session token server-side, validate with `auth.check()`),
  plus HTTPS and rate limiting, for real deployments.

## Project layout

```text
javascript/website/
├── package.json      npm start shortcut (no dependencies)
├── server.js         API endpoints (/api/login|register|license)
├── EllenAuth.js      vendored SDK copy (mirror of ../../../sdk/javascript/)
├── index.html        sign-in page (login/register + user panel)
└── README.md
```

> **Vendored SDK:** `EllenAuth.js` mirrors
> [`sdk/javascript/EllenAuth.js`](../../../sdk/javascript/EllenAuth.js).
> Refresh copies with the repo-root `scripts/sync-vendored-sdk.ps1`.
