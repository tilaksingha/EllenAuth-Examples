# EllenAuth — C# DLL Example Project

A complete, buildable **.NET 8 class-library project** that wraps the SDK
for host apps — in two flavours:

1. **.NET hosts** reference the library and call `EllenAuthWrapper`
   (`Init / Login / Register / Authenticate / Validate / GetVar`, bool +
   `LastMessage`/`LastCode` failure reasons).
2. **Native hosts** (C/C++ EXE or injected DLL) P/Invoke the `Ellen_*`
   exports marked `[UnmanagedCallersOnly]` — UTF-8 strings, no extra
   packages. Publish self-contained to get a real native-style DLL.

Includes a runnable sample host (`sample/`) so you can prove the library
works before integrating it.

## Build & run

Requirements: .NET 8 SDK.

1. Put your credentials in `sample/Program.cs` (CONFIG block).
2. **Open `EllenAuthDll.sln` in Visual Studio 2022** (library + sample host) — or from a terminal:

```powershell
# Build the library + run the sample host:
dotnet run --project sample/EllenAuthDllSample.csproj

# (Optional) publish the library as a native-style DLL for native hosts:
dotnet publish EllenAuthDll.csproj -c Release -r win-x64 --self-contained
```

## Consuming it

**.NET host** — add a project reference, then:

```csharp
if (!EllenAuthWrapper.Init("MyApp", "OWNERID", "secret"))
    Show(EllenAuthWrapper.LastMessage);                 // exact server reason
bool ok = EllenAuthWrapper.Login(user, pass);           // or Register / Authenticate(key)
if (!ok) Show($"{EllenAuthWrapper.LastMessage} (code={EllenAuthWrapper.LastCode})");
```

**Native host** — declare and call the exports:

```csharp
[DllImport("EllenAuthDll.dll")] static extern bool Ellen_Init(string name, string ownerid, string secret, string version, string apiUrl);
[DllImport("EllenAuthDll.dll")] static extern bool Ellen_Login(string user, string pass);
[DllImport("EllenAuthDll.dll")] static extern IntPtr Ellen_LastMessage(); // free with Marshal.FreeCoTaskMem
```

> `EllenAuthWrapper` returns `false` (it never throws across the boundary)
> and always leaves the real server reason in `LastMessage`/`LastCode` —
> e.g. `Invalid username or password` / `invalid_login`.

## Project layout

```text
csharp/dll/
├── EllenAuthDll.csproj       class library (net8.0, unsafe allowed)
├── EllenAuth.cs              vendored SDK copy (mirror of ../../../sdk/csharp/)
├── EllenAuthWrapper.cs       bool wrapper + Ellen_* native exports
├── sample/
│   ├── EllenAuthDllSample.csproj   console host referencing the library
│   └── Program.cs                  interactive demo (CONFIG + login/register/license)
└── README.md
```

> **Vendored SDK:** `EllenAuth.cs` mirrors
> [`sdk/csharp/EllenAuth.cs`](../../../sdk/csharp/EllenAuth.cs). Refresh
> copies with the repo-root `scripts/sync-vendored-sdk.ps1`.
