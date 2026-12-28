# EllenAuth — C# Form (WinForms GUI) Example Project

A complete, buildable **Windows Forms desktop app** — the GUI counterpart
of the [C# console example](../exe):
login window with username/password/license fields, login/register/
license-only buttons, a user panel (username, subscription, expiry), and
per-user variables.

## Build & run

Requirements: Windows, .NET 9 SDK (Desktop workload not required for the
SDK template used here; Visual Studio 2022 with the .NET desktop
development workload is the smoothest path).

1. Put your credentials in the `CONFIG` block at the top of `Form1.cs`:
   `AppName / OwnerId / Secret / Version` from your dashboard Application.
2. **Open `EllenAuthForm.sln` in Visual Studio 2022 and press F5** — or:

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
| Get/Set variable | `auth.getvar(name)` / `auth.setvar(name, data)` | Per-user storage (leave value empty = get) |
| Logout | `auth.logout()` | Server-side session invalidation |

HWID comes from `EllenAuth.GetHWID()` and is shown on the form. Every
failure shows the exact server reason in red:
`Failed: HWID mismatch (code=hwid_mismatch, HTTP 403)` — read
`auth.response.message` / `.code` in your own app the same way.

The layout lives in **`Form1.Designer.cs`** — open `Form1.cs` in the
Visual Studio designer to see or rearrange the controls visually; the
auth logic (event wiring + SDK calls) stays in `Form1.cs`.

## Project layout

```text
csharp/form/
├── EllenAuthForm.sln       solution (open me in Visual Studio)
├── EllenAuthForm.csproj    net9.0-windows WinForms project
├── Program.cs              entry point (template)
├── Form1.cs                the login form (CONFIG + auth logic + event wiring)
├── Form1.Designer.cs       visual layout (open in the VS designer)
├── EllenAuth.cs            vendored SDK copy (mirror of ../../../sdk/csharp/)
└── README.md
```

> **Vendored SDK:** `EllenAuth.cs` mirrors
> [`sdk/csharp/EllenAuth.cs`](../../../sdk/csharp/EllenAuth.cs). Refresh it
> from `sdk/` whenever the SDK changes.

Prefer XAML/WPF? See [`../wpf/`](../wpf). Prefer the terminal? See
[`../exe/`](../exe).
