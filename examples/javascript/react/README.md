# EllenAuth — React (Next.js) Example Project

A complete, buildable **React + Next.js (App Router) website** with login,
register and license-only flows — the frontend counterpart of KeyAuth's
React example. The browser never sees your app secret: the page calls
`/api/*` **route handlers** in this same Next app, and those handlers talk
to EllenAuth server-side with the SDK.

## Run

Requirements: Node ≥ 18.

```bash
# Configure the SERVER via environment (defaults in src/lib/ellen.ts are placeholders):
export ELLEN_APP_NAME=MyApp
export ELLEN_OWNER_ID=your_ownerid_here
export ELLEN_SECRET=paste_secret_here
# PowerShell: $env:ELLEN_APP_NAME="MyApp"; $env:ELLEN_OWNER_ID="…"; $env:ELLEN_SECRET="…"

npm install
npm run dev        # http://localhost:3000
# production: npm run build && npm start
```

## How it works

| Piece | Where |
|---|---|
| Login / register / license UI | `src/app/page.tsx` — client component, mode toggle, fetch `/api/*`, shows the signed-in panel |
| `POST /api/login` · `/api/register` · `/api/license` | `src/app/api/*/route.ts` — server-side SDK calls, return `{ok, message, code, user}` |
| Server helper + config | `src/lib/ellen.ts` — `newClient()` from `ELLEN_*` env vars, `toResult()` shaping responses (incl. user info) |
| SDK | `lib/EllenAuth.js` (+ `lib/EllenAuth.d.ts` types), vendored copy of `sdk/javascript/` |

Failures show the exact server reason (`Invalid username or password` /
`invalid_login`, …) — display `message` to your users. Success shows the
panel from the login response (username, subscription, level, expiry).

Verified with `npm run build` (Next.js production build, all routes
generated) in the verification env.

## Production notes

- Keep the secret in env/secret-store only — never `NEXT_PUBLIC_*`, never
  commit it. This server-route pattern is the one to copy.
- Add cookie sessions in the route handlers for persistent sign-ins,
  plus HTTPS + rate limiting, for real deployments.

## Project layout

```text
javascript/react/
├── package.json          next + react + typescript deps, dev/build/start scripts
├── next.config.mjs
├── tsconfig.json
├── lib/
│   ├── EllenAuth.js      vendored SDK copy (mirror of ../../../sdk/javascript/)
│   └── EllenAuth.d.ts    hand-written types for the SDK surface
└── src/
    ├── lib/ellen.ts      server helper (config + result shaping)
    └── app/
        ├── layout.tsx
        ├── page.tsx      login/register/license UI (client component)
        ├── globals.css
        └── api/
            ├── login/route.ts
            ├── register/route.ts
            └── license/route.ts
```

> **Vendored SDK:** `lib/EllenAuth.js` mirrors
> [`sdk/javascript/EllenAuth.js`](../../../sdk/javascript/EllenAuth.js).
> Refresh it from `sdk/` whenever the SDK changes, keeping
> `lib/EllenAuth.d.ts` in step.

Prefer Vue? See [`../vue/`](../vue). Prefer a plain page + Node server?
See [`../website/`](../website).
