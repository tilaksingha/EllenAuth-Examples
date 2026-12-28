<p align="center">
  <img src="assets/hero.svg" alt="EllenAuth — One SDK file per language: EXE · DLL · APK · Website" width="100%">
</p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-yellow.svg" alt="License: MIT"></a>
  <a href="#-examples-matrix"><img src="https://img.shields.io/badge/Languages-8-blue.svg" alt="8 languages"></a>
  <a href="#-sdk-contract"><img src="https://img.shields.io/badge/SDK-1%20file%20per%20language-success.svg" alt="Single-file SDKs"></a>
  <a href="https://auth.ellencloud.app"><img src="https://img.shields.io/website?url=https%3A%2F%2Fauth.ellencloud.app&label=Production%20API&up_message=online&down_message=offline&up_color=2ea043&down_color=ef2b2b" alt="Production API status"></a>
  <a href="https://github.com/tilaksingha/EllenAuth-Examples/stargazers"><img src="https://img.shields.io/github/stars/tilaksingha/EllenAuth-Examples?style=social" alt="Star this repo"></a>
</p>

<p align="center">
  <b>Authentication for desktop apps, injected DLLs, Android APKs and websites</b> — license-key login,<br>
  username/password accounts, HWID locking, sessions, variables, chat &amp; more. One production API. Zero friction.<br><br>
  <a href="https://auth.ellencloud.app">🌐 Dashboard</a> ·
  <a href="#-sdks-in-this-repo">📦 SDKs</a> ·
  <a href="#-examples-matrix">🎯 Examples</a> ·
  <a href="#-example-used-project">🧩 Example project</a> ·
  <a href="#-quickstart-60-seconds">🚀 Quickstart</a> ·
  <a href="#-sdk-contract">📜 SDK contract</a>
</p>

---

## ✨ Why EllenAuth?

| | |
|---|---|
| 🎯 **One file per language** | `EllenAuth.hpp` · `.cs` · `.js` · `.php` · `.java` · `.go` · `.py` · `.rs` — copy **one file** into your project. No package-hunting, no vendored header piles. |
| 🖥️ **EXE + DLL + APK + Website** | The *same* SDK file works in console apps, injected/class-library DLLs, Android APKs and web backends. Learn it once, use it everywhere. |
| 🔑 **License + account auth** | Key-only license login, full username/password register & login, HWID binding with cooldowns, bans, expiry, blacklists. |
| 💬 **Real failure reasons** | No bland “failed”. Every call surfaces the exact server reason — `Invalid username or password`, `HWID mismatch`, `License already used` — plus a stable machine `code`. |
| ⚡ **Zero/minimal dependencies** | C++ rides built-in WinHTTP on Windows (drop-in header, no curl/JSON). JS is dependency-free. Go is stdlib-only. |
| 🔒 **Self-made & self-hosted** | Fully independent production stack (API + dashboard) at [auth.ellencloud.app](https://auth.ellencloud.app). |
| 🗂️ **One repo for everything** | SDKs + per-language examples + a complete example project in a **single clone** — no hunting across a dozen per-language repos (KeyAuth-style), one place to star, file issues, and keep in sync. |

<img src="assets/wave.svg" width="100%" alt="">

---

## 🧩 Example used project

Snippets show one call; this shows a **finished integration**. [`example-project/`](example-project)
is a small but complete Node.js app (zero dependencies, Node ≥ 18) that uses
EllenAuth the way a real product does:

- **First-run setup** — paste your app credentials once (`config.json`, gitignored), or pass them as env vars
- **Register with license key → login → user panel** — username, subscription, level, status, subscription expiry (+ days left / LIFETIME), session expiry, HWID-bound
- **Session restore** — restart the app and it validates the saved token with `check()` — no password needed
- **Upgrade, per-user variables, change/forgot password, HWID reset, app stats, log events, logout** — every menu item is a commented 1:1 SDK call

```bash
cd example-project
node app.js        # Node ≥ 18 — first run asks for your dashboard credentials
```

Full walkthrough, file map, and the gotchas it teaches (stable HWID, password/HWID never being retrievable, `expires_at` vs `user_expires_at`):
**[example-project/README.md](example-project/README.md)** · Code: [`example-project/app.js`](example-project/app.js)

---

## 🚀 Quickstart (60 seconds)

1. 🌐 **Create your app** — sign up at [auth.ellencloud.app](https://auth.ellencloud.app), create an
   **Application**, copy its **name**, **ownerid**, **secret** and **version**.
2. 📦 **Copy the one SDK file** for your language from [`sdk/`](#-sdks-in-this-repo) —
   or skip snippets entirely and run the complete [`example-project/`](example-project) app.
3. ✏️ **Paste your credentials** into the example config (search for `paste_secret_here`).
4. ▶️ **Call `init()` first**, then `login` / `register` / `license` — and when something fails,
   read `response.message` — that’s the exact reason, ready to show your users.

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

## 🎯 Examples matrix

Every project covers the same flow — **init → login / register (with license key) / license-only →
user panel → session check → variables / upgrade / log** (as far as that language's SDK reaches) —
with the exact failure reason shown. Each folder is **segregated and self-contained** (vendored SDK
copy + its own build files + its own README): download one folder, build it, run it — the
EllenAuth equivalent of KeyAuth's per-language example repos, under one roof.
Replace the placeholder credentials, build, run.

> ✅ = build-verified in our env on **2026-12-28**: C++ EXE + DLL solutions build with
> MSBuild/VS2022 (DLL host demo runs; CMake builds work too), all C# solutions build clean
> (`dotnet build`, 0 errors), Java EXE
> compiles and runs (with the documented Gson jar), JS/Python/PHP projects are
> syntax-checked and smoke-run against the live API (placeholder credentials are correctly
> rejected with the exact server reason). Go, Rust and the APK project are written against
> the same SDKs but were **not compiled in that env** (no Go/Rust toolchain or Android SDK
> there) — build them with `go build` / `cargo run` / Android Studio respectively.

| Language | EXE (console/desktop) | DLL / Library | APK | Website |
|---|---|---|---|---|
| C++ | [`examples/cpp/exe`](examples/cpp/exe) ✅ CMake + VS | [`examples/cpp/dll`](examples/cpp/dll) ✅ DLL + host demo | via NDK + same header | — |
| C# | [`examples/csharp/exe`](examples/csharp/exe) ✅ | [`examples/csharp/dll`](examples/csharp/dll) ✅ library + sample host | MAUI/Xamarin + same file | [`examples/csharp/website`](examples/csharp/website) ✅ |
| Python | [`examples/python/exe`](examples/python/exe) ✅ | [`examples/python/dll`](examples/python/dll) ✅ library + host | Kivy/BeeWare + same package | [`examples/python/website`](examples/python/website) ✅ |
| JavaScript | [`examples/javascript/node`](examples/javascript/node) ✅ | — | Cordova/WebView + same file | [`examples/javascript/website`](examples/javascript/website) ✅ |
| Go | [`examples/go/exe`](examples/go/exe) | — | — | [`examples/go/website`](examples/go/website) stdlib server |
| PHP | [`examples/php/cli`](examples/php/cli) ✅ | — | — | [`examples/php/website`](examples/php/website) ✅ |
| Java | [`examples/java/exe`](examples/java/exe) ✅ | JAR + same file | [`examples/java/apk`](examples/java/apk) full Gradle app | Spring + same file |
| Rust | [`examples/rust/exe`](examples/rust/exe) | crate + same `lib.rs` | — | backend + same crate |

> 🧩 **Want the whole flow, not a snippet?** Run the complete
> [**example-project/**](example-project) app (Node.js): setup → register → login →
> user panel → session restore → upgrade → variables → logout.
>
> 📱 **APK example:** open [`examples/java/apk`](examples/java/apk) in Android Studio → ▶ Run
> (API 26+), or build the debug APK at `app/build/outputs/apk/debug/app-debug.apk` after a build.
> HWID is the device `ANDROID_ID`, passed via the SDK’s hwid overloads.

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
│   │                           KeyAuth's per-language example repos:
│   ├── cpp/{exe,dll}/        ready .sln/.vcxproj (open in VS2022 → F5) + CMakeLists;
│   │                         dll = EllenAuthDll + host demo in one solution
│   ├── csharp/{exe,dll,website}/  .sln per project (dotnet); dll = library + sample host
│   ├── python/{exe,dll,website}/  exe = PyInstaller-ready CLI; dll = library + host
│   ├── javascript/{node,website}/ zero-dependency Node projects
│   ├── go/{exe,website}/     go.mod with replace -> ./ellenauth (vendored)
│   ├── php/{cli,website}/    CLI menu app + framework-free website
│   ├── java/{exe,apk}/       javac+Gson console · full Gradle Android app
│   └── rust/exe/             Cargo app + vendored ellenauth crate (path dep)
├── scripts/
│   └── sync-vendored-sdk.ps1(.sh)  refresh all vendored SDK copies from sdk/
├── example-project/              🧩 complete used project (Node.js app: setup →
│                                 register → login → user panel → variables →
│                                 upgrade → logout; see its own README)
└── assets/                     🎨 hero + wave (this README)
```

---

## 🔒 Security notes

- 🔐 **Never ship your app secret in a browser or public client.** The website examples here keep
  the secret **server-side** (Node / ASP.NET / Flask / PHP proxy the calls) — follow that pattern.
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
Example projects vendor a copy of their SDK (so each folder builds standalone, KeyAuth-repo style):
after changing anything under `sdk/`, run `scripts/sync-vendored-sdk.ps1` (or `.sh`) to refresh all
20 vendored copies, and keep [`example-project/`](example-project) running against the JS SDK as-is.
Examples must build as-is (with placeholder credentials) and show the real failure reason.

<div align="center">

⭐ **Star this repo** if EllenAuth powers your app — it genuinely helps.

**Built to be copied.** Grab the one file for your language, paste your credentials, ship it. ⚡

[🌐 Dashboard](https://auth.ellencloud.app) · [📦 SDKs](#-sdks-in-this-repo) · [🎯 Examples](#-examples-matrix) · [🧩 Example project](example-project) · [📜 License](LICENSE)

<img src="assets/wave.svg" width="100%" alt="">

</div>
