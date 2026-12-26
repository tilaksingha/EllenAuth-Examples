<div align="center">

# ⚡ EllenAuth

### One SDK file per language. EXE · DLL · APK · Website — the same code everywhere.

**Authentication for desktop apps, injected DLLs, Android APKs, and websites —**
license-key login, username/password accounts, HWID locking, sessions, variables, chat and more,
powered by one production API.

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Languages](https://img.shields.io/badge/Languages-8-blue.svg)](#-examples-matrix)
[![SDK style](https://img.shields.io/badge/SDK-1%20file%20per%20language-success.svg)](#-sdk-contract)
[![Production](https://img.shields.io/badge/API-auth.ellencloud.app-2ea043.svg)](https://auth.ellencloud.app)

[🌐 Dashboard](https://auth.ellencloud.app) · [📦 SDKs](#-sdks-in-this-repo) · [🎯 Examples](#-examples-matrix) · [🚀 Quickstart](#-quickstart-60-seconds)

</div>

---

## ✨ Why EllenAuth?

| | |
|---|---|
| 🎯 **One file per language** | `EllenAuth.hpp` / `.cs` / `.js` / `.php` / `.java` / `.go` / `.py` / `.rs` — copy **one file** into your project. No package managers, no vendored folders of headers. |
| 🖥️ **EXE + DLL + APK + Website** | The *same* SDK file works in console apps, injected/class-library DLLs, Android APKs, and web backends. |
| 🔑 **License + account auth** | Key-only license login, full username/password register & login, HWID binding with cooldowns, bans/expiry/blacklists. |
| 💬 **Real failure reasons** | No bland “failed”. Every call surfaces the exact server reason (`Invalid username or password`, `HWID mismatch`, `License already used`, …) plus a stable machine `code`. |
| ⚙️ **Zero/minimal dependencies** | C++ uses built-in WinHTTP on Windows — drop the header in and build. JS is dependency-free. Go is stdlib-only. |
| 🔒 **Self-made & self-hosted** | Fully independent production stack (API + dashboard) at [auth.ellencloud.app](https://auth.ellencloud.app). |

---

## 🚀 Quickstart (60 seconds)

1. **Create your app** — sign up at [auth.ellencloud.app](https://auth.ellencloud.app), create an
   **Application**, and copy its **name**, **ownerid**, **secret**, and **version**.
2. **Copy the one SDK file** for your language from [`sdk/`](#-sdks-in-this-repo) into your project.
3. **Paste your credentials** into the example’s config (marked `TODO` / `paste_secret_here`).
4. **Call `init()` first**, then `login` / `register` / `license` — and read the failure reason
   from `response` when something goes wrong.

<details>
<summary><b>▸ &nbsp;Show me a snippet for my language</b></summary>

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

**C++** (EXE or DLL — same header)
```cpp
#include "EllenAuth.hpp"

EllenAuth::EllenAuth AuthApp("MyApp", "OWNERID", "SECRET", "1.0");
AuthApp.init();
try {
    AuthApp.login(username, password);
} catch (const std::exception& e) {
    // e.what() == AuthApp.response.message — the exact server reason
    printf("Login failed: %s (code=%s)\n", AuthApp.response.message.c_str(), AuthApp.response.code.c_str());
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

---

## 📦 SDKs in this repo

Exactly **one file per language** (plus the language’s own manifest where unavoidable):

| Language | File | Also works as |
|---|---|---|
| C++ | [`sdk/cpp/EllenAuth.hpp`](sdk/cpp/EllenAuth.hpp) | EXE · DLL (header-only, WinHTTP on Windows) |
| C# | [`sdk/csharp/EllenAuth.cs`](sdk/csharp/EllenAuth.cs) | EXE · DLL/Class Library · ASP.NET website · MAUI |
| JavaScript | [`sdk/javascript/EllenAuth.js`](sdk/javascript/EllenAuth.js) | Browser · Node · extensions |
| PHP | [`sdk/php/EllenAuth.php`](sdk/php/EllenAuth.php) | Website backend |
| Java | [`sdk/java/com/ellenauth/EllenAuth.java`](sdk/java/com/ellenauth/EllenAuth.java) | Desktop JAR · Android APK |
| Go | [`sdk/go/EllenAuth.go`](sdk/go/EllenAuth.go) (+ `go.mod`) | EXE · server · website backend |
| Python | [`sdk/python/EllenAuth/__init__.py`](sdk/python/EllenAuth/__init__.py) | EXE (PyInstaller) · DLL/library · Flask website · APK (Kivy) |
| Rust | [`sdk/rust/src/lib.rs`](sdk/rust/src/lib.rs) (+ `Cargo.toml`) | EXE · library |

---

## 🎯 Examples matrix

| Language | EXE (console/desktop) | DLL / Library | APK | Website |
|---|---|---|---|---|
| C++ | [`examples/cpp/exe`](examples/cpp/exe) | [`examples/cpp/dll`](examples/cpp/dll) | via NDK + same header | — |
| C# | [`examples/csharp/exe`](examples/csharp/exe) | [`examples/csharp/dll`](examples/csharp/dll) | MAUI/Xamarin + same file | [`examples/csharp/website`](examples/csharp/website) |
| Python | [`examples/python/exe`](examples/python/exe) | [`examples/python/dll`](examples/python/dll) | Kivy/BeeWare + same package | [`examples/python/website`](examples/python/website) |
| JavaScript | [`examples/javascript/node`](examples/javascript/node) | — | Cordova/WebView + same file | [`examples/javascript/website`](examples/javascript/website) |
| Go | [`examples/go/exe`](examples/go/exe) | — | — | backend + same SDK |
| PHP | CLI + same file | — | — | [`examples/php/website`](examples/php/website) |
| Java | [`examples/java/exe`](examples/java/exe) | JAR + same file | [`examples/java/apk`](examples/java/apk) | Spring + same file |
| Rust | [`examples/rust`](examples/rust) | crate + same `lib.rs` | — | backend + same crate |

Every example covers the same flow: **init → login / register (with license key) / license-only**,
with the exact failure reason shown. Replace the placeholder credentials, build, run.

> **APK example:** open [`examples/java/apk`](examples/java/apk) in Android Studio and press Run
> (API 26+, install the debug APK below or build your own). A prebuilt debug APK from the
> verified build is at `examples/java/apk/app/build/outputs/apk/debug/app-debug.apk` after building.

---

## 📜 SDK contract

Every SDK, every language — same shape:

```text
EllenAuth(name, ownerid, secret, version[, api_url])
  .init()                                  // always first
  .login(username, password[, hwid])       // 2FA code/token where supported
  .register(username, password, licenseKey[, hwid])
  .license(licenseKey[, hwid])             // key-only login
  .check() / .validate()                   // session check
  .var(id) · .getvar(name) · .setvar(name, data)
  .logout() · .fetchStats() · .fetchOnline() · .upgrade() · .log() ...
```

After every call the result object tells you exactly what happened:

| Field | Meaning |
|---|---|
| `success` | Did it work? |
| `message` | Human-readable server reason — **show this to your users** |
| `detail` | Server detail (= `message` on most routes) |
| `code` | Stable machine code: `invalid_login`, `username_taken`, `license_used`, `license_not_found`, `hwid_mismatch`, `banned_user`, `expired_user`, `version_mismatch`, `blacklisted`, `rate_limited`, … |
| `status` | HTTP status (where the platform exposes it) |

Plus `user_data` after login/register/license: `username`, `subscription`, expiry
(field names follow each language’s conventions; Java uses `responseMessage` / `responseCode` /
`responseStatus`, Go/Rust return the full response map/value alongside the error).

Endpoints used: `POST /api/v1/{app}/{init|login|register|license|check|var|getvar|setvar|…}`
with `X-App-Secret` + `X-Owner-Id` headers. The legacy wire formats
(`GET/POST /api/1.3/?type=…`) are also served by the production API.

---

## 🗂️ Repository structure

```text
EllenAuth-Examples/
├── sdk/                        # ← the unified SDKs (one file per language)
│   ├── cpp/        EllenAuth.hpp
│   ├── csharp/     EllenAuth.cs
│   ├── go/         EllenAuth.go + go.mod
│   ├── java/       com/ellenauth/EllenAuth.java
│   ├── javascript/ EllenAuth.js
│   ├── php/        EllenAuth.php
│   ├── python/     EllenAuth/__init__.py
│   └── rust/       Cargo.toml + src/lib.rs
└── examples/
    ├── cpp/{exe,dll}/
    ├── csharp/{exe,dll,website}/
    ├── python/{exe,dll,website}/
    ├── javascript/{node,website}/
    ├── go/exe/
    ├── php/website/
    ├── java/{exe,apk}/
    └── rust/
```

---

## 🔒 Security notes

- **Never ship your app secret in a browser or public client.** Website examples in this repo
  keep the secret **server-side** (Node/ASP.NET/Flask/PHP proxy the calls) — follow that pattern.
- Desktop/DLL/APK examples embed the secret in the app binary like every licensing SDK does;
  treat it as your app credential, rotate it in the dashboard if it ever leaks.
- **Never commit real secrets** to a repo — examples here use placeholders on purpose.

## 🛠️ Troubleshooting

| Symptom | Fix |
|---|---|
| `Call init() first` | Call `init()` once before any other method. |
| `Version mismatch. Server X Client Y` | Set your example’s version to your app’s version in the dashboard. |
| `HWID mismatch` | The account is bound to another device — reset its HWID in the dashboard (cooldown may apply). |
| `License already used` | Keys are one-time by default: register once, then log in with username/password. |
| Network errors | Check internet/API URL (`https://auth.ellencloud.app`); for local dev pass `http://localhost:<port>` as `api_url` where supported. |

---

<div align="center">

**Built to be copied.** Grab the one file for your language, paste your credentials, ship it. ⚡

[Dashboard](https://auth.ellencloud.app) · [SDKs](#-sdks-in-this-repo) · [Examples](#-examples-matrix) · [MIT License](LICENSE)

</div>
