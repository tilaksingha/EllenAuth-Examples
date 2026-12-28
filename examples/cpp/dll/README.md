# EllenAuth — C++ DLL Example Project

A complete, buildable **Windows DLL project**: `EllenAuthDll.dll` exposing a
plain **C ABI** (`Ellen_Init`, `Ellen_Login`, `Ellen_Register`,
`Ellen_Authenticate`, `Ellen_Validate`, `Ellen_GetVar`,
`Ellen_LastMessage/Code`) so any host — console EXE, injected DLL, C# via
P/Invoke, Python via ctypes — can authenticate through EllenAuth without
linking the C++ SDK. Includes a `LoadLibrary` host demo that proves the DLL
works standalone.

## Build & run

Requirements: Windows, Visual Studio 2022. The SDK header uses WinHTTP
only — no curl/JSON dependencies.

**Fastest — open the solution directly:** double-click
**`EllenAuthCppDllExample.sln`**, select **Release | x64** (or **Release |
Win32** for x86 — one solution, both platforms), Build.
It builds both `EllenAuthDll.dll` and the `EllenAuthHostExample.exe` demo
into `build\x64\Release\`. Put your credentials in `src/host.cpp`
(CONFIG block), then run the host exe (F5 with the host set as startup
project, or from a terminal in that folder).

Headless build (how the sln was verified):

```powershell
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" `
  EllenAuthCppDllExample.sln /p:Configuration=Release /p:Platform=x64
.\build\x64\Release\EllenAuthHostExample.exe
```

CMake alternative: `cmake -B build -G "Visual Studio 17 2022" -A x64 && cmake --build build --config Release`.

## Using it from your own host

Link-time (C/C++): include [`include/ellen_auth_dll.h`](include/ellen_auth_dll.h),
link `EllenAuthDll.lib` from the build output, copy the DLL next to your exe.

Runtime (any language): resolve exports by name — see `src/host.cpp`:

```cpp
HMODULE m = LoadLibraryA("EllenAuthDll.dll");
auto init  = (int(*)(const char*,const char*,const char*,const char*,const char*))
             GetProcAddress(m, "Ellen_Init");
auto login = (int(*)(const char*,const char*))GetProcAddress(m, "Ellen_Login");
init("MyApp", "OWNERID", "secret", "1.0", "https://auth.ellencloud.app");
if (!login("user", "pass")) { /* show Ellen_LastMessage() */ }
```

C# P/Invoke: `[DllImport("EllenAuthDll.dll")] static extern bool Ellen_Login(string user, string pass);`
(the exports return 1/0 as `int`; declare `bool` with the default 4-byte
bool marshaling, or `int` to be exact).

Python ctypes: `ctypes.CDLL("EllenAuthDll.dll").Ellen_Login(b"user", b"pass")`.

For an **injected DLL**, resolve the exports once during your init thread,
call `Ellen_Init`, then gate your feature code on `Ellen_Login` /
`Ellen_Authenticate` + `Ellen_Validate`.

## Project layout

```text
cpp/dll/
├── CMakeLists.txt              targets: EllenAuthDll (SHARED) + EllenAuthHostExample
├── include/
│   ├── EllenAuth.hpp           vendored SDK copy (mirror of ../../../sdk/cpp/)
│   └── ellen_auth_dll.h        documented C ABI for hosts
├── src/
│   ├── dll_main.cpp            the DLL (C exports over the SDK)
│   └── host.cpp                LoadLibrary host demo (interactive)
└── README.md
```

> **Vendored SDK:** `include/EllenAuth.hpp` mirrors
> [`sdk/cpp/EllenAuth.hpp`](../../../sdk/cpp/EllenAuth.hpp) so this folder
> builds on its own. Refresh it from `sdk/` whenever the SDK changes.

## Failure reasons

Every fallible export returns `0` on failure; `Ellen_LastMessage()` /
`Ellen_LastCode()` then hold the exact server reason, e.g.
`Invalid username or password` / `invalid_login`, `HWID mismatch` /
`hwid_mismatch`. Check them after every call — never swallow them silently.
