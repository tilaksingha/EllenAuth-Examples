# EllenAuth — Python Website Example Project

A complete, runnable **Flask website**: login, register with license key,
and a session-protected dashboard showing the user's subscription and
expiry. The browser only talks to this server's `/api/*` JSON endpoints;
the server talks to EllenAuth with the SDK — **your app secret never
reaches the browser**.

## Run

Requirements: Python ≥ 3.10.

```bash
pip install -r requirements.txt

# Configure (environment variables recommended):
export ELLEN_APP_NAME=MyApp
export ELLEN_OWNER_ID=your_ownerid_here
export ELLEN_SECRET=paste_secret_here
# ELLEN_VERSION / ELLEN_API_URL optional. PowerShell: $env:ELLEN_APP_NAME="MyApp" etc.

python app.py          # -> http://127.0.0.1:8788
```

## How it works

| Piece | Where |
|---|---|
| `POST /api/login` | `app.py` — server-side `auth.login(...)`, sets the Flask session |
| `POST /api/register` | `app.py` — `auth.register(...)` + auto-login |
| `/dashboard` | `app.py` — session-protected; shows username, subscription, expiry from the login response |
| `/logout` | `app.py` |
| Sign-in page | inline `PAGE` in `app.py` — login/register toggle |

Failures return the exact server reason + machine `code`
(`Invalid username or password` / `invalid_login`, …), shown on the page.

## Production notes

- Keep the secret in the environment/secret-store only; set a real
  `FLASK_SECRET_KEY`. The single shared SDK client is fine for a demo —
  for real traffic, create a client per request (or pool carefully) and
  store the EllenAuth session token server-side, validated with
  `auth.check()`. Add HTTPS + rate limiting before exposing publicly.

## Project layout

```text
python/website/
├── app.py                Flask app (routes + inline pages)
├── EllenAuth/
│   └── __init__.py       vendored SDK copy (mirror of ../../../sdk/python/)
├── requirements.txt      flask, requests
└── README.md
```

> **Vendored SDK:** `EllenAuth/` mirrors
> [`sdk/python/EllenAuth/`](../../../sdk/python/EllenAuth). Refresh copies
> with the repo-root `scripts/sync-vendored-sdk.ps1`.
