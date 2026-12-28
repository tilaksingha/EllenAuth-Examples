# EllenAuth — C# WPF Example Project

A complete, buildable **WPF desktop app** — the GUI counterpart of the
[C# console example](../exe), mirroring KeyAuth's WPF example flow:
login window with username/password/license fields, login/register/
license-only buttons, a user panel (username, subscription, expiry), and
per-user variables.

## Build & run

Requirements: Windows, .NET 8 SDK.

1. Put your credentials in the `CONFIG` block at the top of
   `MainWindow.xaml.cs`: `AppName / OwnerId / Secret / Version` from your
   dashboard Application.
2. **Open `EllenAuthWpf.sln` in Visual Studio 2022 and press F5** — or:

```powershell
dotnet run
```

## What it demonstrates

| UI | SDK call | Notes |
|---|---|---|
| (startup) | `auth.Init()` | Status line shows the init result |
| Login | `auth.Login(user, pass, hwid)` | Panel: username, IP, subscription + expiry |
| Register | `auth.Register(user, pass, key, hwid)` | One-time license key → HWID-bound account |
| License only | `auth.License(key, hwid)` | Key-only session (no account) |
| Check session | `auth.Validate()` | Token still valid? |
| Get/Set variable | `auth.getvar(name)` / `auth.setvar(name, data)` | Per-user storage |
| Logout | `auth.logout()` | Server-side session invalidation |

HWID comes from `EllenAuth.GetHWID()` and is shown at the top of the
window. Every failure shows the exact server reason in red:
`Failed: HWID mismatch (code=hwid_mismatch, HTTP 403)`.

Handlers are `async void` (the WPF event-handler pattern) with all
exceptions funnelled into the status line — copy that shape into your own
handlers instead of letting exceptions escape to the UI thread.

## Project layout

```text
csharp/wpf/
├── EllenAuthWpf.sln        solution (open me in Visual Studio)
├── EllenAuthWpf.csproj     net8.0-windows WPF project
├── App.xaml(.cs)           application entry (template)
├── MainWindow.xaml         login window markup
├── MainWindow.xaml.cs      CONFIG + auth logic
├── EllenAuth.cs            vendored SDK copy (mirror of ../../../sdk/csharp/)
└── README.md
```

> **Vendored SDK:** `EllenAuth.cs` mirrors
> [`sdk/csharp/EllenAuth.cs`](../../../sdk/csharp/EllenAuth.cs). Refresh it
> from `sdk/` whenever the SDK changes.

Prefer classic WinForms? See [`../form/`](../form). Prefer the terminal?
See [`../exe/`](../exe).
