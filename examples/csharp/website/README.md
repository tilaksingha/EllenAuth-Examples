# EllenAuth — C# Website Example Project

A complete, buildable **ASP.NET Core (minimal API) website** with login and
register flows. The browser only talks to this server's `/api/*` endpoints;
the server talks to EllenAuth with the SDK — **your app secret never reaches
the browser**.

## Build & run

Requirements: .NET 8 SDK.

1. Configure via environment variables (recommended):

```powershell
$env:ELLEN_APP_NAME = "MyApp"
$env:ELLEN_OWNER_ID = "your_ownerid_here"
$env:ELLEN_SECRET   = "paste_secret_here"
$env:ELLEN_VERSION  = "1.0"   # optional
```

2. **Open `EllenAuthWebsite.sln` in Visual Studio 2022** — or from a terminal:

```powershell
dotnet run
# -> http://localhost:5000  (sign in, or switch to Register with a license key)
```

## How it works

| Piece | Where |
|---|---|
| `POST /api/login` | `Program.cs` — server-side `auth.init()` + `auth.login(...)`, returns `{ok, message, code, user}` |
| `POST /api/register` | `Program.cs` — `auth.register(...)` then auto-login |
| Sign-in page | `wwwroot/index.html` — login/register toggle, shows the user panel (username, subscription, expiry) from the login response |
| Config | env vars read in `Program.cs` (`ELLEN_*`); placeholders are defaults for local tinkering only |

On success the API returns the user info from the EllenAuth login response
(`user.username`, `user.subscriptions[]` with name + expiry, `user.ip`) so
the page can render a signed-in panel. On failure it returns the exact
server reason + machine `code` (`Invalid username or password` /
`invalid_login`, …) — display `message` to your users.

## Production notes

- Set the secret via environment/secret-store only — never commit it, never
  ship it to the browser (this project is the pattern to copy).
- Add cookies/sessions around `/api/login` when you need persistent
  sign-ins (store the EllenAuth session token server-side, validate with
  `auth.check()`), HTTPS, and rate limiting for real deployments.

## Project layout

```text
csharp/website/
├── EllenAuthWebsite.csproj   ASP.NET Core (net8.0)
├── Program.cs                /api/login + /api/register endpoints
├── EllenAuth.cs              vendored SDK copy (mirror of ../../../sdk/csharp/)
├── wwwroot/index.html        sign-in page (login/register + user panel)
└── README.md
```

> **Vendored SDK:** `EllenAuth.cs` mirrors
> [`sdk/csharp/EllenAuth.cs`](../../../sdk/csharp/EllenAuth.cs). Refresh
> copies with the repo-root `scripts/sync-vendored-sdk.ps1`.
