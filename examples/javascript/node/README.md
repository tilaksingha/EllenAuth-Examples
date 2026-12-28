# EllenAuth — JavaScript (Node) EXE Example Project

A complete, runnable **Node.js console application** (zero dependencies,
Node ≥ 18): `init → login / register / license → user panel → session check
→ variables → upgrade → password tools → logout`.

## Run

```bash
# 1. Put your credentials in cli.js (CONFIG block at the top):
#    APP_NAME / OWNERID / SECRET / VERSION from your dashboard Application.

node cli.js            # interactive menu
node cli.js login <user> <pass>
node cli.js register <user> <pass> <license-key>
node cli.js license <license-key>
```

## What it demonstrates

| Menu | SDK call | Notes |
|---|---|---|
| 1 Login | `auth.login(user, pass, hwid)` | Panel: subscription, level, status, expiry |
| 2 Register | `auth.register(user, pass, key, email, hwid)` | One-time key → HWID-bound account |
| 3 License only | `auth.license(key, hwid)` | Key-only session |
| 4 Check | `auth.check()` | Validate the current session token |
| 5 My info | cached `info` | From the login response — see note below |
| 6 Variables | `auth.getvar(name)` / `auth.setvar(name, data)` | Per-user storage (e.g. settings) |
| 7 Upgrade | `auth.upgrade(user, newKey)` | Redeem another key on the account |
| 8 Log | `auth.log(message)` | Event visible in the dashboard |
| 9/10 Password | `auth.forgot(...)` / `auth.changePassword(...)` | Email reset / authenticated change |
| 11 App info | `auth.fetchStats()` / `auth.fetchOnline()` | App info + who's online |
| 12/13 | `auth.resetHwid()` / `auth.logout()` | Unbind device / end session |

Every failure prints the exact server reason
(`Login failed: HWID mismatch (code=hwid_mismatch)`).

## Project layout

```text
javascript/node/
├── package.json      npm start shortcut (no dependencies)
├── cli.js            the app (CONFIG block + menu + argv mode)
├── EllenAuth.js      vendored SDK copy (mirror of ../../../sdk/javascript/)
└── README.md
```

> **Vendored SDK:** `EllenAuth.js` mirrors
> [`sdk/javascript/EllenAuth.js`](../../../sdk/javascript/EllenAuth.js).
> Refresh it from `sdk/` whenever the SDK changes.

## Notes

- **Stable HWID:** the SDK's default Node HWID is random per process, so this
  project persists one in `.hwid` (created on first run, gitignored) and
  passes it explicitly — otherwise every restart looks like a new device.
  Real apps derive it from a machine/install id or a stored cookie value.
- **User info is a login-time snapshot:** `check()` only confirms the session
  is alive. Subscription/expiry refresh at the next login.
- **Staying logged in:** persist `auth.sessionToken` plus the login
  `info` object (e.g. in a local JSON file), restore them on startup, and
  call `auth.check()` — that is the whole pattern real apps use.
