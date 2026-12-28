# EllenAuth — Vue Example Project

A complete, buildable **Vue 3 + Vite single-page app** with login,
register and license-only flows — the frontend counterpart of KeyAuth's
Vue example. The browser never sees your app secret: the Vue app calls
`/api/*`, Vite proxies to a tiny zero-dependency Node server in `server/`,
and that server talks to EllenAuth with the SDK (the same pattern as the
[JavaScript website example](../website)).

## Run

Requirements: Node ≥ 18.

```bash
# Configure the SERVER via environment (defaults in server/server.js are placeholders):
export ELLEN_APP_NAME=MyApp
export ELLEN_OWNER_ID=your_ownerid_here
export ELLEN_SECRET=paste_secret_here
# PowerShell: $env:ELLEN_APP_NAME="MyApp"; $env:ELLEN_OWNER_ID="…"; $env:ELLEN_SECRET="…"

npm install
npm run server     # terminal 1: API proxy on http://127.0.0.1:8788
npm run dev        # terminal 2: Vite dev server on http://localhost:5173
```

Production build of the frontend: `npm run build` (output in `dist/`) —
serve it behind the same `/api` proxy (or any static host + the Node
server as the API backend).

## How it works

| Piece | Where |
|---|---|
| Login / register / license UI | `src/App.vue` — mode toggle, fetch `/api/*`, shows server reason + signed-in panel (username, subscription, level, expiry) |
| `POST /api/login` · `/api/register` · `/api/license` | `server/server.js` — server-side SDK calls, returns `{ok, message, code, user}` |
| Dev proxy | `vite.config.js` — `/api` → `http://127.0.0.1:8788` |
| Config | `ELLEN_*` env vars in `server/server.js` |

Failures show the exact server reason (`Invalid username or password` /
`invalid_login`, …) — display `message` to your users.

## Production notes

- Keep the secret server-side only (this project is the pattern to copy).
- Add cookie sessions around the API endpoints for persistent sign-ins,
  plus HTTPS + rate limiting, for real deployments.

## Project layout

```text
javascript/vue/
├── package.json          scripts: dev / build / server
├── vite.config.js        Vue plugin + /api proxy to :8788
├── index.html            Vite entry
├── src/
│   ├── main.js           app bootstrap
│   ├── App.vue           login/register/license UI + user panel
│   └── style.css
├── server/
│   ├── server.js         /api/login|register|license endpoints
│   └── EllenAuth.js      vendored SDK copy (mirror of ../../../sdk/javascript/)
└── README.md
```

> **Vendored SDK:** `server/EllenAuth.js` mirrors
> [`sdk/javascript/EllenAuth.js`](../../../sdk/javascript/EllenAuth.js).
> Refresh it from `sdk/` whenever the SDK changes.
