# EllenAuth — C# EXE Example Project

A complete, buildable **.NET 8 console application** showing the full
EllenAuth flow: `init → login / register / license → user panel → session
check → variables → upgrade → log → forgot password → logout`.

## Build & run

Requirements: .NET 8 SDK. No NuGet packages needed (BCL only).

1. Put your credentials in `Program.cs` (CONFIG block at the top):
   `AppName / OwnerId / Secret / Version` from your dashboard Application.
2. **Open `EllenAuthExe.sln` in Visual Studio 2022 (or VS Code) and press F5** — or from a terminal:

```powershell
dotnet run
```

## What it demonstrates

| Menu | SDK call | Notes |
|---|---|---|
| 1 Login | `auth.Login(user, pass, hwid)` | Panel: username, subscription + expiry, IP |
| 2 Register | `auth.Register(user, pass, key, hwid)` | One-time key → account bound to this machine |
| 3 License only | `auth.License(key, hwid)` | Key-only session (trial/demo builds) |
| 4 Check session | `auth.Validate()` | Token still valid? |
| 5 My info | `auth.user_data` | Cached from the login response |
| 6 Variables | `auth.getvar(name)` / `auth.setvar(name, data)` | Per-user server-side storage |
| 7 Upgrade | `auth.upgrade(user, newKey)` | Redeem another key on the account |
| 8 Log event | `auth.log(message)` | Visible in the dashboard |
| 9 Forgot password | `auth.forgot(user, email)` | Reset link/code by email |
| 10 Online users | `auth.fetchOnline()` | Who is authenticated right now |
| 11 Logout | `auth.logout()` | Server-side session invalidation |

HWID comes from `EllenAuth.GetHWID()` (Windows SID-based, stable per
machine/user) and is passed explicitly to every auth call.

Every failure prints the exact server reason:
`Action failed: HWID mismatch (code=hwid_mismatch, HTTP 403)` — read
`auth.response.message` / `.code` in your own app the same way. The
synchronous KeyAuth-style wrappers (`auth.init()`, `auth.login(u,p)` …)
also exist if you prefer non-async code.

## Project layout

```text
csharp/exe/
├── EllenAuthExe.csproj     net8.0 console project
├── Program.cs              the app (CONFIG block + menu)
├── EllenAuth.cs            vendored SDK copy (mirror of ../../../sdk/csharp/)
└── README.md
```

> **Vendored SDK:** `EllenAuth.cs` mirrors
> [`sdk/csharp/EllenAuth.cs`](../../../sdk/csharp/EllenAuth.cs) so this
> folder builds on its own (`dotnet run` anywhere). Refresh copies with the
> repo-root `scripts/sync-vendored-sdk.ps1`.

## Notes

- Publish a single-file exe: `dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true`.
- Get a license key for Register from your dashboard: Application → Licenses → Generate.
