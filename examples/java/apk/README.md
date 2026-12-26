# EllenAuth APK Live-Test Source 1

Android (Java) live-test app for the unified EllenAuth Java SDK — the Android
counterpart of the C# / C++ / Python reference sources.

## Open & run in Android Studio

1. Open Android Studio → **Open** → select this folder (`APK source 1 - EllenAuth Test`).
2. Wait for Gradle sync (it downloads AGP 8.7.3 + Gson once; needs internet first time).
3. Run on a device/emulator (API 26+), or **Build → Build APK(s)**.

## What it tests

- Auto `init()` on start (status line shows the result).
- **LOGIN** with username/password.
- **REGISTER** with username/password/license key (then auto-login).
- HWID is the device `ANDROID_ID`, passed via the SDK’s hwid overloads.
- Every failure shows the real server reason (e.g. `Invalid username or password`,
  `Username already taken`, `HWID mismatch`, `License already used`) in red;
  success shows green. Set your own app credentials in `MainActivity.java` first.

## Layout

- `app/src/main/java/com/ellenauth/EllenAuth.java` — the unified SDK (copy of production).
- `app/src/main/java/com/ellenauth/apktest/MainActivity.java` — framework-only test UI (no AndroidX).
