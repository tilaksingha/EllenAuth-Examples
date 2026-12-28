# EllenAuth — Java EXE Example Project

A complete, buildable **Java desktop console application** in the standard
Gradle layout: `init → login / register / license → user panel → session
check → variables → upgrade → log → logout`. The same SDK file powers the
[Android APK example](../apk).

## Build & run — open it directly

Requirements: JDK 17 (toolchain in `build.gradle.kts`), Gson from Maven
Central (declared in the Gradle build).

**IntelliJ IDEA / Android Studio:** open this folder (`java/exe/`) — it
imports as a Gradle project; run the `Main` main class.

**Command line (Gradle installed):**

```bash
gradle run
```

**Command line (plain javac, no Gradle):**

```bash
# 1. Put your credentials in src/main/java/Main.java (CONFIG block):
#    APP_NAME / OWNERID / SECRET / VERSION from your dashboard Application.
# 2. Get Gson once:
#    https://repo1.maven.org/maven2/com/google/code/gson/gson/2.10.1/gson-2.10.1.jar
javac -cp gson-2.10.1.jar -d out src/main/java/com/ellenauth/EllenAuth.java src/main/java/Main.java
java  -cp gson-2.10.1.jar:out Main
```

## What it demonstrates

| Menu | SDK call | Notes |
|---|---|---|
| 1 Login | `auth.login(user, pass, hwid)` | Panel parsed from the returned `info` object |
| 2 Register | `auth.register(user, pass, key, hwid)` | One-time key → HWID-bound account |
| 3 License only | `auth.license(key, hwid)` | Key-only session |
| 4 Check | `auth.validate()` / `auth.check()` | Session token still valid? |
| 5 My info | cached `info` JsonObject | username, subscription, level, status, expiry |
| 6 Variables | `auth.getvar(name)` / `auth.setvar(name, data)` | Per-user storage (login required) |
| 7 Upgrade | `auth.upgrade(user, newKey)` | Redeem another key |
| 8 Log | `auth.log(message)` | Event visible in the dashboard |
| 9 App variable | `auth.var(id)` | App-level variable (no login needed) |
| 10 Logout | `auth.logout()` | Server-side session invalidation |

HWID comes from `EllenAuth.getHWID()` (stable machine hash) and is passed
explicitly to every auth call. Every failure prints the exact server
reason: `Login failed: HWID mismatch (code=hwid_mismatch, HTTP 403)` —
read `auth.responseMessage` / `auth.responseCode` /
`auth.responseStatus` in your own app the same way.

## Project layout

```text
java/exe/
├── build.gradle.kts            Gradle build (java + application, Gson dep)
├── settings.gradle.kts
├── src/main/java/
│   ├── Main.java               the app (CONFIG block + menu)
│   └── com/ellenauth/EllenAuth.java   vendored SDK copy (mirror of ../../../sdk/java/)
└── README.md
```

> **Vendored SDK:** `src/main/java/com/ellenauth/EllenAuth.java` mirrors
> [`sdk/java/com/ellenauth/EllenAuth.java`](../../../sdk/java/com/ellenauth/EllenAuth.java).
> Refresh copies with the repo-root `scripts/sync-vendored-sdk.ps1`.

## Notes

- Ship as a native exe with `jpackage` (JDK 14+) if you want a standalone
  launcher; include the Gson jar on the module/class path.
- For Android, use the [APK example](../apk) — same SDK file, HWID = ANDROID_ID.
