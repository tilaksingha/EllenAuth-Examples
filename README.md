<p align="center">
  <img src="assets/hero.svg" alt="EllenAuth — One SDK file per language: EXE · DLL · APK · Website" width="100%">
</p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-yellow.svg" alt="License: MIT"></a>
  <a href="#-examples-matrix"><img src="https://img.shields.io/badge/Projects-24%20segregated-success.svg" alt="24 segregated projects"></a>
  <a href="#-console-apps-every-language"><img src="https://img.shields.io/badge/Console%20apps-10%20languages-blue.svg" alt="Console apps in 10 languages"></a>
  <a href="#-sdk-contract"><img src="https://img.shields.io/badge/SDK-1%20file%20per%20language-informational.svg" alt="Single-file SDKs"></a>
  <a href="#-independent--self-made"><img src="https://img.shields.io/badge/Independent-self--made-lightgrey.svg" alt="Independent and self-made"></a>
  <a href="https://auth.ellencloud.app"><img src="https://img.shields.io/website?url=https%3A%2F%2Fauth.ellencloud.app&label=Production%20API&up_message=online&down_message=offline&up_color=2ea043&down_color=ef2b2b" alt="Production API status"></a>
  <a href="https://github.com/tilaksingha/EllenAuth-Examples/stargazers"><img src="https://img.shields.io/github/stars/tilaksingha/EllenAuth-Examples?style=social" alt="Star this repo"></a>
</p>

<p align="center">
  <b>Authentication for desktop apps, injected DLLs, Android APKs and websites</b> — license-key login,<br>
  username/password accounts, HWID locking, sessions, variables, chat &amp; more. One production API. Zero friction.<br><br>
  <a href="https://auth.ellencloud.app">🌐 Dashboard</a> ·
  <a href="https://auth.ellencloud.app/docs">📖 Documentation</a> ·
  <a href="https://auth.ellencloud.app/blog/license-key-authentication-guide-2027">📝 2027 licensing guide</a> ·
  <a href="#-sdks-in-this-repo">📦 SDKs</a> ·
  <a href="#-examples-matrix">🎯 Examples</a> ·
  <a href="#-console-apps-every-language">🖥️ Console apps</a> ·
  <a href="#-quickstart-60-seconds">🚀 Quickstart</a> ·
  <a href="#-sdk-contract">📜 SDK contract</a>
</p>

---

## 📖 Documentation & 2027 guides

- **Documentation** — getting started, full API table, code examples, Seller API: [auth.ellencloud.app/docs](https://auth.ellencloud.app/docs)
- **License Key Authentication Guide for 2027** — one-time keys, HWID locking, subscriptions: [auth.ellencloud.app/blog/license-key-authentication-guide-2027](https://auth.ellencloud.app/blog/license-key-authentication-guide-2027)
- **KeyAuth Alternative in 2027** — pricing, migration by changing only the domain: [auth.ellencloud.app/blog/keyauth-alternative-2027](https://auth.ellencloud.app/blog/keyauth-alternative-2027)
- **How to Add HWID Locking in 2027** (C#, Python, C++): [auth.ellencloud.app/blog/add-hwid-lock-to-your-app-2027](https://auth.ellencloud.app/blog/add-hwid-lock-to-your-app-2027)
- **Protecting .exe, Android & script apps in 2027**: [auth.ellencloud.app/blog/protect-exe-android-script-apps-with-license-keys-2027](https://auth.ellencloud.app/blog/protect-exe-android-script-apps-with-license-keys-2027)

---

## ✨ Why EllenAuth?

| | |
|---|---|
| 🎯 **One file per language** | `EllenAuth.hpp` · `.cs` · `.js` · `.php` · `.java` · `.go` · `.py` · `.rs` — copy **one file** into your project. No package-hunting, no vendored header piles. |
| 🖥️ **EXE + DLL + APK + Website** | The *same* SDK file works in console apps, injected/class-library DLLs, Android APKs and web backends. Learn it once, use it everywhere. |
| 🔑 **License + account auth** | Key-only license login, full username/password register & login, HWID binding with cooldowns, bans, expiry, blacklists. |
| 💬 **Real failure reasons** | No bland “failed”. Every call surfaces the exact server reason — `Invalid username or password`, `HWID mismatch`, `License already used` — plus a stable machine `code`. |
| ⚡ **Zero/minimal dependencies** | C++ rides built-in WinHTTP on Windows (drop-in header, no curl/JSON). JS is dependency-free. Go is stdlib-only. |
| 🛡️ **Independent & self-made** | Our own API, dashboard, SDKs and database at [auth.ellencloud.app](https://auth.ellencloud.app) — no third-party auth provider underneath. Your apps talk to **EllenCloud**, full stop. |
| 🗂️ **One repo for everything** | SDKs + segregated per-language/type projects (console, DLL, APK, website) in a **single clone** — no hunting across a dozen per-language repos, one place to star, file issues, and keep in sync. |

<img src="assets/wave.svg" width="100%" alt="">

---

## 🛡️ Independent & self-made

EllenAuth is **our own work, end to end** — the API, the dashboard, every
SDK in [`sdk/`](sdk), and every example in [`examples/`](examples) were
built in-house for EllenCloud. There is no rented auth middleman between
your app and your users:

<p align="center">
  <img src="assets/architecture.svg" alt="EllenAuth architecture: your app → one-file SDK → EllenCloud API → dashboard and data" width="100%">
</p>

- 🌐 **Own production API** — [auth.ellencloud.app](https://auth.ellencloud.app), operated by us
- 🎛️ **Own dashboard** — applications, licenses, users, HWID resets, logs, variables, all in one EllenCloud panel
- 📦 **Own SDKs** — one self-contained file per language in [`sdk/`](sdk), vendored into every example project
- 🗄️ **Own data** — your keys, subscriptions and users live in your EllenCloud account, not in someone else's auth database
- 🧩 **No lock-in layers** — any HTTPS+JSON client can talk to the API directly; see the [SDK contract](#-sdk-contract)

The only names you need here are **EllenAuth** (the SDKs and examples) and
**EllenCloud** (the hosted API + dashboard). Everything else is your stack
and your choice of language/platform.

---

## 🚀 Quickstart (60 seconds)

1. 🌐 **Create your app** — sign up at [auth.ellencloud.app](https://auth.ellencloud.app), create an
   **Application**, copy its **name**, **ownerid**, **secret** and **version**.
2. 📦 **Copy the one SDK file** for your language from [`sdk/`](#-sdks-in-this-repo) —
   or open a ready project under [`examples/`](#-examples-matrix) and build it as-is.
3. ✏️ **Paste your credentials** into the example config (search for `paste_secret_here`).
4. ▶️ **Call `init()` first**, then `login` / `register` / `license` — and when something fails,
   read `response.message` — that’s the exact reason, ready to show your users.

```text
$ dotnet run            # or: node cli.js · python main.py · cargo run · php cli.php …
Init OK: Application initialized
Login [1], Register [2], License only [3]? 1
Username: kaneki
Password: ••••••••
Login OK: Login successful
Access granted — run your protected code here.

--- User panel (from the login response) -------------------------------
Username     : kaneki
Subscription : premium · expiry: 2027-01-28 (30 day(s) left)
Level        : 7 · Status: active · HWID bound: yes
-------------------------------------------------------------------------
```

<details>
<summary><b>▸ &nbsp;👀 Show me a snippet for my language</b></summary>

<br>

**C#**
```csharp
using EllenAuthSDK;

var auth = new EllenAuth("MyApp", "OWNERID", "SECRET", "1.0");
auth.init();
try {
    auth.login(username, password);
    Console.WriteLine($"Welcome {auth.user_data.username} — {auth.response.message}");
} catch (Exception e) {
    Console.WriteLine($"Login failed: {auth.response.message ?? e.Message} (code={auth.response.code})");
}
```

**C++** *(EXE or DLL — same header)*
```cpp
#include "EllenAuth.hpp"

EllenAuth::EllenAuth AuthApp("MyApp", "OWNERID", "SECRET", "1.0");
AuthApp.init();
try {
    AuthApp.login(username, password);
} catch (const std::exception& e) {
    // e.what() == AuthApp.response.message — the exact server reason
    printf("Login failed: %s (code=%s)\n",
           AuthApp.response.message.c_str(), AuthApp.response.code.c_str());
}
```

**Python**
```python
from EllenAuth import EllenAuth, EllenAuthError

auth = EllenAuth("MyApp", "OWNERID", "SECRET", "1.0")
auth.init()
try:
    auth.login(username, password)
except EllenAuthError as e:
    print(f"Login failed: {auth.response['message']} (code={auth.response['code']})")
```

**JavaScript / Node**
```js
const { EllenAuth } = require("./EllenAuth");

const auth = new EllenAuth("MyApp", "OWNERID", "SECRET", "1.0");
await auth.init();
try {
  await auth.login(username, password);
} catch (e) {
  console.log(`Login failed: ${auth.response.message} (code=${auth.response.code})`);
}
```

**PHP**
```php
$auth = new EllenAuth("MyApp", "OWNERID", "SECRET", "1.0");
$auth->init();
try {
    $auth->login($username, $password);
} catch (EllenAuthException $e) {
    echo "Login failed: " . $auth->response["message"] . " (code=" . $auth->response["code"] . ")";
}
```

**Go**
```go
auth := ellenauth.New("MyApp", "OWNERID", "SECRET", "1.0", "https://auth.ellencloud.app")
_ = auth.Init()
if _, err := auth.Login(username, password); err != nil {
    fmt.Println("Login failed:", err) // server reason included
}
```

**Java / Android**
```java
EllenAuth auth = new EllenAuth("MyApp", "OWNERID", "SECRET", "1.0", "https://auth.ellencloud.app");
auth.init();
try {
    auth.login(username, password, androidId);
} catch (EllenAuth.EllenAuthBaseException e) {
    System.out.println("Login failed: " + auth.responseMessage + " (code=" + auth.responseCode + ")");
}
```

**Rust**
```rust
let mut auth = EllenAuth::new("MyApp", "OWNERID", "SECRET", "1.0", "https://auth.ellencloud.app");
auth.init()?;
auth.login(username, password)?; // Err(String) carries the server reason
```

</details>

<img src="assets/wave.svg" width="100%" alt="">

---

## 📦 SDKs in this repo

Exactly **one file per language** (plus the language’s own manifest where unavoidable):

| Language | File | Also works as |
|---|---|---|
| C++ | [`sdk/cpp/EllenAuth.hpp`](sdk/cpp/EllenAuth.hpp) | EXE · DLL (header-only, WinHTTP on Windows — zero deps) |
| C# | [`sdk/csharp/EllenAuth.cs`](sdk/csharp/EllenAuth.cs) | EXE · DLL/Class Library · ASP.NET website · MAUI |
| JavaScript | [`sdk/javascript/EllenAuth.js`](sdk/javascript/EllenAuth.js) | Browser · Node · extensions |
| PHP | [`sdk/php/EllenAuth.php`](sdk/php/EllenAuth.php) | Website backend (cURL or streams) |
| Java | [`sdk/java/com/ellenauth/EllenAuth.java`](sdk/java/com/ellenauth/EllenAuth.java) | Desktop JAR · Android APK |
| Go | [`sdk/go/EllenAuth.go`](sdk/go/EllenAuth.go) (+ `go.mod`) | EXE · server · website backend |
| Python | [`sdk/python/EllenAuth/__init__.py`](sdk/python/EllenAuth/__init__.py) | EXE (PyInstaller) · DLL/library · Flask website · APK (Kivy) |
| Rust | [`sdk/rust/src/lib.rs`](sdk/rust/src/lib.rs) (+ `Cargo.toml`) | EXE · library crate |

---

## 🖥️ Console apps (every language)

Every supported language has a **console app** — a full menu-driven CLI
project (init → login/register/license → user panel → check → variables →
upgrade/log → logout, via argv mode too where it makes sense). All are
segregated, buildable folders under [`examples/`](examples):

| Language | Console project | Open / build / run |
|---|---|---|
| C++ | [`examples/cpp/exe`](examples/cpp/exe) | Open `EllenAuthCppExeExample.sln` in VS2022 → F5 · or `cmake -B build && cmake --build build` |
| C# | [`examples/csharp/exe`](examples/csharp/exe) | Open `EllenAuthExe.sln` → F5 · or `dotnet run` |
| Python | [`examples/python/exe`](examples/python/exe) | `pip install -r requirements.txt` · `python main.py` |
| JavaScript | [`examples/javascript/node`](examples/javascript/node) | `node cli.js` (Node ≥ 18, zero deps) |
| Go | [`examples/go/exe`](examples/go/exe) | `go run .` |
| PHP | [`examples/php/cli`](examples/php/cli) | `php cli.php` |
| Java | [`examples/java/exe`](examples/java/exe) | Open folder in IntelliJ/Android Studio → run `Main` · or `gradle run` · or the documented `javac` line |
| Rust | [`examples/rust/exe`](examples/rust/exe) | `cargo run` |

Fill in the `CONFIG` block at the top of each project's entry file with
your dashboard credentials first. DLL, APK and website variants of the
same flows are in the [examples matrix](#-examples-matrix) below — a
console app is the right choice for CLIs, bots, admin tools and native
desktop/loader-style apps in every language.

---

## 🎯 Examples matrix

Every project covers the same flow — **init → login / register (with license key) / license-only →
user panel → session check → variables / upgrade / log** (as far as that language's SDK reaches) —
with the exact failure reason shown. Each folder is **segregated and self-contained** (vendored SDK
copy + its own build files + its own README): download one folder, build it, run it — the
every major app type as a segregated project, under one roof.
Replace the placeholder credentials, build, run.

> ✅ = build-verified in our env on **2026-12-28**: C++ solutions build for **x64 and Win32**
> with MSBuild/VS2022 (DLL host demo runs; CMake works too), all .NET solutions (console,
> Form, WPF, DLL+sample, website, VB.NET form) build clean on **.NET 9** (`dotnet build`,
> 0 errors — .NET 9 is the newest target Visual Studio 2022 opens), Java EXE compiles and
> runs (documented Gson jar), TypeScript passes `tsc`, Vue passes `vite build` (+ API
> server smoke), React passes `next build` (all routes), Go passes `go vet` + `go build`
> (both projects, website smoke-served), Rust passes `cargo build` + smoke-run,
> JS/Python/PHP projects are syntax-checked and smoke-run against the live API.
> The APK and Unity projects are written against the same SDKs and audited against
> their platform requirements, but were **not compiled in that env** (no Android SDK or
> Unity editor there) — build them with Android Studio / Unity Hub respectively.

| Language | Console | GUI (Form / WPF / Unity) | DLL / Library | APK / Game | Website / Frontend |
|---|---|---|---|---|---|
| C++ | [`cpp/exe`](examples/cpp/exe) ✅ .sln x64+Win32 | — | [`cpp/dll`](examples/cpp/dll) ✅ .sln x64+Win32 + host | via NDK + same header | — |
| C# | [`csharp/exe`](examples/csharp/exe) ✅ | [`form`](examples/csharp/form) ✅ · [`wpf`](examples/csharp/wpf) ✅ | [`dll`](examples/csharp/dll) ✅ library + sample | MAUI/Xamarin + same file | [`website`](examples/csharp/website) ✅ |
| VB.NET | — | [`vbnet/form`](examples/vbnet/form) ✅ | via vendored C# lib | — | — |
| Python | [`python/exe`](examples/python/exe) ✅ | — | [`dll`](examples/python/dll) ✅ library + host | Kivy/BeeWare + same package | [`website`](examples/python/website) ✅ |
| JavaScript | [`node`](examples/javascript/node) ✅ | — | — | Cordova/WebView + same file | [`website`](examples/javascript/website) ✅ · [`react`](examples/javascript/react) ✅ Next.js · [`vue`](examples/javascript/vue) ✅ Vite |
| TypeScript | [`typescript`](examples/javascript/typescript) ✅ | — | — | — | same SDK, typed (pair with React/Vue TS apps) |
| Go | [`go/exe`](examples/go/exe) | — | — | — | [`go/website`](examples/go/website) stdlib server |
| PHP | [`php/cli`](examples/php/cli) ✅ | — | — | — | [`php/website`](examples/php/website) ✅ |
| Java | [`java/exe`](examples/java/exe) ✅ | — | JAR + same file | [`java/apk`](examples/java/apk) full Gradle app | Spring + same file |
| Rust | [`rust/exe`](examples/rust/exe) | — | crate + same `lib.rs` | — | backend + same crate |
| Unity (C#) | — | [`csharp/unity`](examples/csharp/unity) project | — | Unity Android/iOS build from same scripts | — |

> 📱 **APK example:** open [`examples/java/apk`](examples/java/apk) in Android Studio → ▶ Run
> (API 26+), or build the debug APK at `app/build/outputs/apk/debug/app-debug.apk` after a build.
> HWID is the device `ANDROID_ID`, passed via the SDK’s hwid overloads.

### 🧭 App-type coverage — every type, one repo

Whatever you're shipping, the matching segregated project is here:

| App type | EllenAuth project |
|---|---|
| C++ console (x86 + x64) | [`cpp/exe`](examples/cpp/exe) — one `.sln`, **Win32 and x64** platforms |
| C++ DLL / library + host | [`cpp/dll`](examples/cpp/dll) — C-ABI `EllenAuthDll` + `LoadLibrary` host demo |
| C# console | [`csharp/exe`](examples/csharp/exe) |
| C# WinForms GUI | [`csharp/form`](examples/csharp/form) |
| C# WPF GUI | [`csharp/wpf`](examples/csharp/wpf) |
| VB.NET WinForms GUI | [`vbnet/form`](examples/vbnet/form) |
| C# class library / DLL | [`csharp/dll`](examples/csharp/dll) — wrapper + native exports + sample host |
| Unity game | [`csharp/unity`](examples/csharp/unity) — Unity project, manager + login UI scripts |
| Python console / library / website | [`python/exe`](examples/python/exe) · [`python/dll`](examples/python/dll) · [`python/website`](examples/python/website) |
| JavaScript console / website | [`javascript/node`](examples/javascript/node) · [`javascript/website`](examples/javascript/website) |
| TypeScript console | [`javascript/typescript`](examples/javascript/typescript) — typed SDK declarations |
| React (Next.js) | [`javascript/react`](examples/javascript/react) — App Router + API routes |
| Vue (Vite) | [`javascript/vue`](examples/javascript/vue) — Vue 3 SPA + proxy server |
| Go console / website backend | [`go/exe`](examples/go/exe) · [`go/website`](examples/go/website) |
| PHP CLI / website | [`php/cli`](examples/php/cli) · [`php/website`](examples/php/website) |
| Java desktop console | [`java/exe`](examples/java/exe) — Gradle layout |
| Java Android APK | [`java/apk`](examples/java/apk) — full Gradle Android app |
| Rust console (+ library crate) | [`rust/exe`](examples/rust/exe) — app + vendored `ellenauth` crate |
| ASP.NET website | [`csharp/website`](examples/csharp/website) |

<img src="assets/wave.svg" width="100%" alt="">

---

## 📜 SDK contract

Every SDK, every language — same shape, same endpoints, same semantics:

```text
EllenAuth(name, ownerid, secret, version[, api_url])
  .init()                                  ← always first
  .login(username, password[, hwid])       ← 2FA code/token where supported
  .register(username, password, licenseKey[, hwid])
  .license(licenseKey[, hwid])             ← key-only login
  .check() / .validate()                   ← session check
  .var(id) · .getvar(name) · .setvar(name, data)
  .logout() · .fetchStats() · .fetchOnline() · .upgrade() · .log() …
```

After every call, the result object tells you exactly what happened:

| Field | Meaning |
|---|---|
| `success` | Did it work? |
| `message` | Human-readable server reason — **show this to your users** |
| `detail` | Server detail (= `message` on most routes) |
| `code` | Stable machine code: `invalid_login` · `username_taken` · `license_used` · `license_not_found` · `hwid_mismatch` · `banned_user` · `expired_user` · `version_mismatch` · `blacklisted` · `rate_limited` · … |
| `status` | HTTP status (where the platform exposes it) |

Plus `user_data` after login/register/license — `username`, `subscription`, `level`, `status`,
`user_expires_at` (the **subscription** expiry; `null` = lifetime — note the top-level
`expires_at` in the same response is the **session token's** expiry), `hwid_bound`
(field spellings follow each language’s conventions; Java uses `responseMessage` / `responseCode` /
`responseStatus`, Go/Rust return the full response value alongside the error).

**Wire format:** `POST /api/v1/{app}/{init|login|register|license|check|var|getvar|setvar|…}`
with `X-App-Secret` + `X-Owner-Id` headers. The legacy format is served too:
`GET/POST /api/1.3/?type=…`. Any language with HTTPS JSON can talk to the API directly — no SDK required.

---

## 🗂️ Repository structure

```text
EllenAuth-Examples/
├── sdk/                        📦 the unified SDKs (one file per language)
│   ├── cpp/        EllenAuth.hpp
│   ├── csharp/     EllenAuth.cs
│   ├── go/         EllenAuth.go + go.mod
│   ├── java/       com/ellenauth/EllenAuth.java
│   ├── javascript/ EllenAuth.js
│   ├── php/        EllenAuth.php
│   ├── python/     EllenAuth/__init__.py
│   └── rust/       Cargo.toml + src/lib.rs
├── examples/                   🎯 segregated full projects per language × target —
│   │                           each folder builds standalone (vendored SDK
│   │                           copy + own build files + own README), like
│   │                           per-language example repos:
│   ├── cpp/{exe,dll}/        ready .sln/.vcxproj x64+Win32 (VS2022 → F5) + CMakeLists;
│   │                         dll = EllenAuthDll + host demo in one solution
│   ├── csharp/{exe,form,wpf,dll,website,unity}/  .sln per project (dotnet);
│   │                         form/wpf = GUI apps, dll = library + sample host,
│   │                         unity = Unity project (Assets/EllenAuth scripts)
│   ├── vbnet/form/           VB.NET WinForms app + vendored C# lib/ project
│   ├── python/{exe,dll,website}/  exe = PyInstaller-ready CLI; dll = library + host
│   ├── javascript/{node,typescript,website,react,vue}/  Node CLI · TS CLI ·
│   │                         plain website · Next.js React · Vite Vue (+proxy servers)
│   ├── go/{exe,website}/     go.mod with replace -> ./ellenauth (vendored)
│   ├── php/{cli,website}/    CLI menu app + framework-free website
│   ├── java/{exe,apk}/       Gradle-layout console · full Gradle Android app
│   └── rust/exe/             Cargo app + vendored ellenauth crate (path dep)
└── assets/                     🎨 hero + architecture + wave (this README)
```

---

## 🔒 Security notes

- 🔐 **Never ship your app secret in a browser or public client.** The website examples here keep
  the secret **server-side** (Node / ASP.NET / Flask / PHP / Next.js route handlers proxy the calls) — follow that pattern.
- 🖥️ Desktop/DLL/APK examples embed the secret in the app binary, like every licensing SDK does.
  Treat it as your app credential; rotate it in the dashboard if it ever leaks.
- 🚫 **Never commit real secrets** to a repo — examples here use placeholders on purpose.

## 🛠️ Troubleshooting

| Symptom | Fix |
|---|---|
| `Call init() first` | Call `init()` once before any other method. |
| `Version mismatch. Server X Client Y` | Set your example’s version to your app’s version in the dashboard. |
| `HWID mismatch` | The account is bound to another device — reset its HWID in the dashboard (a cooldown may apply). |
| `License already used` | Keys are one-time by default: register once, then log in with username/password. |
| Network errors | Check internet + API URL (`https://auth.ellencloud.app`). For local dev, many SDKs accept `http://localhost:<port>` as `api_url`. |

---

## 🤝 Contributing

Issues and PRs welcome! Keep the contract sacred: **one file per language, same constructor,
same endpoints, same `response` semantics** — if you touch one SDK, mirror the change in the others.
Example projects vendor a copy of their SDK (so each folder builds standalone):
after changing anything under `sdk/`, copy the updated SDK file over each project's vendored copy
(they must stay identical to `sdk/`).
Examples must build as-is (with placeholder credentials) and show the real failure reason.

<div align="center">

⭐ **Star this repo** if EllenAuth powers your app — it genuinely helps.

**Built to be copied.** Grab the one file for your language, paste your credentials, ship it. ⚡

[🌐 Dashboard](https://auth.ellencloud.app) · [📦 SDKs](#-sdks-in-this-repo) · [🎯 Examples](#-examples-matrix) · [🖥️ Console apps](#-console-apps-every-language) · [📜 License](LICENSE)

<img src="assets/wave.svg" width="100%" alt="">

</div>
