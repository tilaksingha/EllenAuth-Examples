# EllenAuth — VB.NET Form Example Project

A complete, buildable **Visual Basic WinForms desktop app** — the VB
counterpart of the [C# Form example](../../csharp/form), mirroring
the classic VB Form pattern (a Form GUI over a vendored library file): login
window with username/password/license fields, login/register/license-only
buttons, a user panel (username, subscription, expiry), and per-user
variables.

## Build & run

Requirements: Windows, .NET 9 SDK.

1. Put your credentials in the `CONFIG` block at the top of `Form1.vb`:
   `AppName / OwnerId / Secret / Version` from your dashboard Application.
2. **Open `EllenAuthVbForm.sln` in Visual Studio 2022 and press F5** — or:

```powershell
dotnet run
```

## How VB consumes the SDK here

VB cannot reference the single-file C# SDK directly, so this project
vendors it as a tiny **C# class library** (`lib/EllenAuthLib.csproj` +
`EllenAuth.cs`, a copy of `sdk/csharp/EllenAuth.cs`) that the VB form
references like any .NET assembly — the same trick VB examples have always used for C# libraries.

One VB-specific wrinkle, handled in `Form1.vb`: VB is case-insensitive,
and the C# SDK exposes case-only pairs (`Init`/`init`, `Login`/`login`, …),
which VB cannot bind by name. The form therefore binds the **async**
overloads with named arguments (`hwid:=…`) and invokes the parameterless
async `Init()` via a small documented reflection helper
(`InitSdkAsync`). Copy that pattern if you call the SDK from VB yourself.

## What it demonstrates

| UI | SDK call | Notes |
|---|---|---|
| (startup) | `auth.Init()` (via `InitSdkAsync`) | Status line shows the init result |
| Login | `auth.Login(username:=…, password:=…, hwid:=…)` | Panel: username, IP, subscription + expiry |
| Register | `auth.Register(username:=…, password:=…, key:=…, hwid:=…)` | One-time license key → HWID-bound account |
| License only | `auth.License(key, hwid)` | Key-only session |
| Check session | `auth.Validate()` | Token still valid? |
| Get/Set variable | `auth.getvar(name)` / `auth.setvar(name, data)` | Per-user storage |
| Logout | `auth.logout()` | Server-side session invalidation |

HWID comes from `EllenAuth.GetHWID()` and is shown on the form. Every
failure shows the exact server reason in red:
`Failed: HWID mismatch (code=hwid_mismatch, HTTP 403)`.

## Project layout

```text
vbnet/form/
├── EllenAuthVbForm.sln       solution (open me in Visual Studio)
├── EllenAuthVbForm.vbproj    net9.0-windows WinForms (VB)
├── Program.vb                entry point (template)
├── Form1.vb                  CONFIG + auth logic + event wiring
├── Form1.Designer.vb         visual layout (open in the VS designer)
├── lib/
│   ├── EllenAuthLib.csproj   vendored C# library project (net9.0)
│   └── EllenAuth.cs          SDK copy (mirror of ../../../sdk/csharp/)
└── README.md
```

> **Vendored SDK:** `lib/EllenAuth.cs` mirrors
> [`sdk/csharp/EllenAuth.cs`](../../../sdk/csharp/EllenAuth.cs). Refresh it
> from `sdk/` whenever the SDK changes.

Prefer C#? See [`../../csharp/form/`](../../csharp/form) (WinForms),
[`../../csharp/wpf/`](../../csharp/wpf) (WPF), or
[`../../csharp/exe/`](../../csharp/exe) (console).
