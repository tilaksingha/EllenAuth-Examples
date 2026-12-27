# EllenAuth Example Project 🧩

A small but **complete app that actually uses EllenAuth** — not a snippet.
It models the flow a real product needs: first-run setup, register with a
license key, login, a user panel (username · subscription · level · expiry ·
HWID), session restore on restart, upgrade, per-user variables, password
tools, and logout.

![Node.js >= 18](https://img.shields.io/badge/Node.js-%3E%3D18-339933)
![Dependencies](https://img.shields.io/badge/dependencies-zero-success)
![SDK](../sdk/javascript/EllenAuth.js)

> Want one-call snippets instead? See [`../examples/`](../examples) (per
> language × EXE/DLL/APK/website). Want the SDK alone? [`../sdk/`](../sdk).
> This folder is the “what does a finished integration look like?” answer.

## ▶️ Run it (2 minutes)

**Prerequisite:** Node.js ≥ 18, and an EllenAuth account with one Application
(→ [auth.ellencloud.app](https://auth.ellencloud.app)).

```bash
cd example-project
node app.js
```

First run asks for your app's **name, ownerid, secret, version** (Application
page in the dashboard) and saves them to `config.json`. Prefer files/env?

```bash
# Option A: config file
cp config.example.json config.json   # then fill in your values

# Option B: environment variables (CI / containers)
ELLENAUTH_APP_NAME=MyApp ELLENAUTH_OWNERID=… ELLENAUTH_SECRET=… node app.js
```

Then generate a **license key** for yourself in the dashboard
(Application → Licenses → Generate) and use menu option **2 · Register**.
After that, **1 · Login** shows your user panel. Restart the app any time —
a saved session is restored and validated automatically, no password needed.

Offline check: `node app.js --help` prints usage without any network calls.

## 🎛️ Menu tour

| # | Action | SDK call | What it demonstrates |
|---|---|---|---|
| 1 | Login | `login(user, pass, hwid)` | Username/password auth; panel shows subscription, level, `user_expires_at` (+ days left / LIFETIME), session expiry, HWID-bound |
| 2 | Register | `register(user, pass, key, email, hwid)` | One-time license key → account, bound to this machine's HWID |
| 3 | License only | `license(key, hwid)` | Key-only session (no account), like trial/demo builds |
| 4 | Check session | `check()` | Validate the restored/current token |
| 5 | My info | — (cached) | The user panel, from info cached at login — see note below |
| 6 | Upgrade | `upgrade(user, newKey)` | Redeem a second key on the same account |
| 7 | Variables | `getvar(name)` / `setvar(name, value)` | Per-user server-side storage (e.g. in-app settings) |
| 8 | Change password | `changePassword(newPass)` | Authenticated password change |
| 9 | Forgot password | `forgot(user, email)` | Reset link/code by email |
| 10 | App info | `fetchStats()` / `fetchOnline()` | App info + who's online right now |
| 11 | Log event | `log(message)` | Events visible in the dashboard |
| 12 | Reset HWID | `resetHwid()` | Unbind this account from the device (cooldown may apply server-side) |
| 13 | Logout | `logout()` | Server-side session invalidation + local cleanup |

Every failure prints the **exact server reason + machine code**, e.g.
`✗ Login failed: HWID mismatch (code=hwid_mismatch)` — read
`auth.response.message` / `auth.response.code` in your own app the same way.

## 🗂️ Files

| File | Purpose |
|---|---|
| [`app.js`](app.js) | The whole app — each menu action is a commented 1:1 SDK call |
| [`package.json`](package.json) | `npm start` / `npm run help` shortcuts; **zero dependencies** |
| [`config.example.json`](config.example.json) | Template — copy to `config.json` (gitignored) |
| `.gitignore` | Keeps your real `config.json` out of git |

Created at runtime (all gitignored, machine-local):

| File | What & why |
|---|---|
| `config.json` | Your app credentials from first-run setup |
| `session.json` | Session token + user info cached at login → enables “stay logged in” across restarts |
| `.hwid` | Stable per-machine HWID. **Important:** the SDK's Node HWID is random per process by design, so a real app must pass a stable one explicitly — otherwise every restart looks like a new device and login fails with `hwid_mismatch`. Real apps derive this from a machine/install id. |

## ℹ️ Good to know (true for every EllenAuth app)

- **Password is never retrievable** — not by this app, not by the API. Only a
  bcrypt hash exists server-side; the API verifies candidates, it never
  returns the password (or the hash).
- **Raw HWID is never returned either** — the server stores its SHA-256 hash
  and answers `hwid_bound: true/false`. Your app knows its own HWID locally,
  which is what you display (this project shows it masked).
- **`expires_at` vs `user_expires_at`:** the top-level/login `expires_at` is
  the *session token's* expiry; `info.user_expires_at` is the *subscription's*
  expiry (`null` = lifetime). The panel above shows both, labelled.
- **User info is a login-time snapshot.** `check()` only confirms the session
  is alive; refresh subscription/expiry by logging in again (e.g. after an
  upgrade — menu 6 reminds you).
- **Passwords typed at a plain terminal prompt are echoed.** Fine for a demo;
  a real GUI/CLI app should use masked input. The auth calls don't change.

## 🔧 Adapt it to your app

1. Copy [`../sdk/javascript/EllenAuth.js`](../sdk/javascript/EllenAuth.js)
   into your project (that's the whole SDK — no npm package needed).
2. Swap the prompts in `app.js` for your UI; keep `init()` first, keep the
   stable-HWID logic, keep showing `response.message` on failure.
3. Persist the session token the same way (`session.json` here → your app's
   storage), and restore + `check()` it on startup.

Other languages follow the identical contract — see the
[repo README](../README.md#-sdk-contract) and [`../examples/`](../examples).
