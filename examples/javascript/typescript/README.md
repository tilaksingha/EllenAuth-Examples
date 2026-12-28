# EllenAuth — TypeScript Example Project

A complete, buildable **TypeScript console application** — the typed
counterpart of the [JavaScript Node example](../node), mirroring
KeyAuth's JavaScript/TypeScript example pair. The vendored JavaScript SDK
ships with hand-written declarations (`src/EllenAuth.d.ts`) so the menu
app in `src/main.ts` is fully typed end to end.

## Build & run

Requirements: Node ≥ 18. TypeScript + Node types are the only dev
dependencies; the runtime has zero dependencies (the SDK is vendored JS).

```bash
# 1. Put your credentials in src/main.ts (CONFIG block at the top):
#    APP_NAME / OWNERID / SECRET / VERSION from your dashboard Application.

npm install
npm start            # tsc + node dist/main.js (interactive menu)
npm run build        # typecheck + emit to dist/
npm run typecheck    # tsc --noEmit only
node dist/main.js login <user> <pass>    # one-shot argv mode also available
```

## What it demonstrates

| Menu | SDK call (typed) | Notes |
|---|---|---|
| 1 Login | `auth.login(user, pass, hwid)` | Panel: subscription, level, status, expiry |
| 2 Register | `auth.register(user, pass, key, email, hwid)` | One-time key → HWID-bound account |
| 3 License only | `auth.license(key, hwid)` | Key-only session |
| 4 Check | `auth.check()` | Validate the current session token |
| 5 My info | cached `response.info` | Typed as `EllenAuthResponse["info"]` |
| 6 Variables | `auth.getvar(name)` / `auth.setvar(name, data)` | Per-user storage |
| 7 Upgrade | `auth.upgrade(user, newKey)` | Redeem another key |
| 8 Log | `auth.log(message)` | Event visible in the dashboard |
| 9/10 Password | `auth.forgot(...)` / `auth.changePassword(...)` | Email reset / authenticated change |
| 11 Logout | `auth.logout()` | Server-side session invalidation |

Every failure prints the exact server reason
(`Login failed: HWID mismatch (code=hwid_mismatch)`), typed via
`auth.response` (`EllenAuthResponse` in `EllenAuth.d.ts`).

HWID handling matches the Node example: a stable id persisted in `.hwid`
is passed explicitly (the SDK's default Node HWID is per-process random).

## Project layout

```text
javascript/typescript/
├── package.json          scripts: start / build / typecheck
├── tsconfig.json         ES2022 + CommonJS, allowJs (emits the vendored SDK too)
├── src/
│   ├── main.ts           the app (CONFIG block + menu + argv mode)
│   ├── EllenAuth.js      vendored SDK copy (mirror of ../../../sdk/javascript/)
│   └── EllenAuth.d.ts    hand-written types for the SDK surface
└── README.md
```

> **Vendored SDK:** `src/EllenAuth.js` mirrors
> [`sdk/javascript/EllenAuth.js`](../../../sdk/javascript/EllenAuth.js).
> Refresh it from `sdk/` whenever the SDK changes, and keep
> `src/EllenAuth.d.ts` in step with its public methods.

Prefer plain JavaScript? See [`../node/`](../node).
