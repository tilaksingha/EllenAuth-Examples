# EllenAuth — C++ EXE Example Project

A complete, buildable **Windows console application** showing the full
EllenAuth flow: `init → login / register / license → user panel → session
check → app variables`. This is the C++ counterpart of the KeyAuth CPP
example (menu-driven console, real server failure reasons), against the
EllenAuth API.

## Build & run

Requirements: Windows, Visual Studio 2022. The SDK header uses WinHTTP
only — no curl/JSON dependencies to install.

**Fastest — open the solution directly:**

1. Put your credentials in `src/main.cpp` (CONFIG block at the top):
   `APP_NAME / OWNERID / SECRET / VERSION` from your dashboard Application.
2. Double-click **`EllenAuthCppExeExample.sln`** (or open it in VS 2022),
   select **Release | x64** (or **Release | Win32** for the x86 build — one
solution carries both platforms, like KeyAuth's separate x86/x64 folders),
press **F5**.

Before writing any code, MSBuild can build it headlessly (this is how the
sln was verified):

```powershell
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" `
  EllenAuthCppExeExample.sln /p:Configuration=Release /p:Platform=x64
.\build\x64\Release\EllenAuthExeExample.exe
```

**CMake alternative** (any generator/compiler): `cmake -B build && cmake --build build`.

## What it demonstrates

| Menu | SDK call | Notes |
|---|---|---|
| 1 Login | `auth.login(user, pass, hwid)` | Panel shows username, subscription, expiry, IP |
| 2 Register | `auth.registerUser(user, pass, key, hwid)` | One-time license key → account bound to this PC |
| 3 License only | `auth.license(key, hwid)` | Key-only session (trial/demo builds) |
| 4 Check session | `auth.validate()` | Session still valid after restart of your logic |
| 5 My info | `auth.user_data` | Cached from the login response |
| 6 App variable | `auth.var(id)` | App-level variable from the dashboard |

Every failure prints the exact server reason:
`Login failed: HWID mismatch (code=hwid_mismatch, HTTP 403)` — read
`auth.response.message` / `.code` in your own app the same way.

## Project layout

```text
cpp/exe/
├── CMakeLists.txt          build definition (VS / Ninja / MSVC)
├── include/
│   └── EllenAuth.hpp       vendored SDK copy (mirror of ../../../sdk/cpp/)
├── src/
│   ├── main.cpp            the app (CONFIG block + menu)
│   └── hwid.hpp            stable per-machine HWID (persisted in .hwid)
└── README.md
```

> **Vendored SDK:** `include/EllenAuth.hpp` is a copy of
> [`sdk/cpp/EllenAuth.hpp`](../../../sdk/cpp/EllenAuth.hpp) so this folder
> builds on its own. When the SDK changes, copy the updated file over from `sdk/`.

## Notes

- `.hwid` (created next to the exe on first run) stores this machine's HWID.
  A real app derives it from the machine (volume serial, MachineGuid, …) —
  it just has to be stable, or every run looks like a new device.
- Passwords typed at the console are echoed. The auth calls are unchanged;
  a production app would mask input (`_getch`) or use a GUI.
- Get a license key for Register from your dashboard:
  Application → Licenses → Generate.
