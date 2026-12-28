# EllenAuth — Java APK Example Project

A complete, buildable **Android app project** (Gradle wrapper included,
framework-only UI, no AndroidX) showing the EllenAuth flow on mobile:
`init → login / register / license-only`, with the user's subscription and
expiry displayed after sign-in. HWID is the device `ANDROID_ID`.

## Build & run

Requirements: Android Studio (AGP in `app/build.gradle.kts`), JDK 17,
Android SDK API 26+ (emulator or real device).

1. Put your credentials in
   `app/src/main/java/com/ellenauth/apktest/MainActivity.java`
   (`APP_NAME / OWNERID / SECRET / VERSION` constants).
2. Open this folder in Android Studio → **Open**, wait for Gradle sync
   (downloads AGP + Gson once; needs internet first time).
3. Run on a device/emulator (API 26+), or **Build → Build APK(s)**.

Command line (needs `local.properties` with `sdk.dir`, or `ANDROID_HOME`):

```powershell
.\gradlew.bat assembleDebug
# -> app\build\outputs\apk\debug\app-debug.apk
```

## What it demonstrates

| Button | SDK call | Notes |
|---|---|---|
| LOGIN | `auth.login(user, pass, hwid)` | Success shows subscription + expiry from the `info` object |
| REGISTER | `auth.register(user, pass, key, hwid)` + auto-login | One-time license key → HWID-bound account |
| LICENSE ONLY | `auth.license(key, hwid)` | Key-only session (no account) |

- `init()` runs automatically on start; the status line shows the result.
- HWID is `Settings.Secure.ANDROID_ID`, passed via the SDK's hwid overloads.
- Every failure shows the real server reason in red (`Invalid username or
  password`, `Username already taken`, `HWID mismatch`,
  `License already used`, …); success shows green.
- All network work runs on a background executor; UI updates via
  `runOnUiThread`.

## Project layout

```text
java/apk/
├── build.gradle.kts / settings.gradle.kts   root Gradle build
├── gradle/wrapper/                          Gradle wrapper (use gradlew*)
├── app/
│   ├── build.gradle.kts                     app module (Gson only dependency)
│   └── src/main/
│       ├── AndroidManifest.xml
│       └── java/com/ellenauth/
│           ├── EllenAuth.java               vendored SDK copy (mirror of ../../../sdk/java/)
│           └── apktest/MainActivity.java    the test UI (CONFIG constants at top)
└── README.md
```

> **Vendored SDK:** `app/src/main/java/com/ellenauth/EllenAuth.java` mirrors
> [`sdk/java/com/ellenauth/EllenAuth.java`](../../../sdk/java/com/ellenauth/EllenAuth.java).
> Refresh copies with the repo-root `scripts/sync-vendored-sdk.ps1`.
>
> The copy in this project was originally named "APK Live-Test Source 1";
> it is the same project, renamed to match the other segregated examples.
