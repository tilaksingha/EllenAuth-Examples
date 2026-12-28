# EllenAuth — Python EXE Example Project

A complete, runnable **Python console application**: `init → login /
register / license → user panel → session check → variables → upgrade →
log → logout`. PyInstaller-ready for shipping as a single `.exe`.

## Run

Requirements: Python ≥ 3.10.

```bash
# 1. Put your credentials in main.py (CONFIG block at the top):
#    APP_NAME / OWNERID / SECRET / VERSION from your dashboard Application.

pip install -r requirements.txt   # requests — the SDK's only dependency
python main.py
```

Build a single-file exe (optional):

```bash
pip install pyinstaller
pyinstaller --onefile main.py
```

## What it demonstrates

| Menu | SDK call | Notes |
|---|---|---|
| 1 Login | `auth.login(user, pass, hwid)` | Panel: username, subscription, expiry, IP |
| 2 Register | `auth.register(user, pass, key, hwid)` | One-time key → HWID-bound account |
| 3 License only | `auth.license(key, hwid)` | Key-only session |
| 4 Check | `auth.check()` | Session token still valid? |
| 5 My info | `auth.user_data` | Cached from the login response |
| 6 Variables | `auth.getvar(name)` / `auth.setvar(name, data)` | Per-user storage |
| 7 Upgrade | `auth.upgrade(user, newKey)` | Redeem another key |
| 8 Log | `auth.log(message)` | Event visible in the dashboard |
| 9 App info | `auth.fetchStats()` / `auth.fetchOnline()` | App info + who's online |
| 10 Logout | `auth.logout()` | Server-side session invalidation |

HWID comes from `auth.get_hwid()` — a stable per-machine hash built into
the SDK — and is passed explicitly to every auth call.

Every failure raises `EllenAuthError` with the exact server reason shown:
`Action failed: HWID mismatch (code=hwid_mismatch, HTTP 403)`.

## Project layout

```text
python/exe/
├── main.py               the app (CONFIG block + menu)
├── EllenAuth/
│   └── __init__.py       vendored SDK copy (mirror of ../../../sdk/python/)
├── requirements.txt      requests
└── README.md
```

> **Vendored SDK:** `EllenAuth/` mirrors
> [`sdk/python/EllenAuth/`](../../../sdk/python/EllenAuth) so this folder
> runs on its own. Refresh copies with the repo-root
> `scripts/sync-vendored-sdk.ps1`.

## Notes

- `user_data.expires` is a Unix timestamp (`0`/empty = lifetime); the
  `subscriptions` list carries expiry + seconds-left per subscription.
- Passwords typed at the prompt are echoed — a production CLI should use
  `getpass`. The auth calls are unchanged.
