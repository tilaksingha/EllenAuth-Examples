# EllenAuth — PHP Website Example Project

A complete, runnable **PHP website** (no framework): login, register with
license key, and a session-protected dashboard showing the user's
subscription and expiry. All EllenAuth calls happen server-side — **your
app secret never reaches the browser**.

## Run

Requirements: PHP ≥ 8.0 with the cURL + OpenSSL extensions enabled
(`extension=curl`, `extension=openssl` in php.ini — default on standard
hosting and most packages; a bare PHP-for-Windows zip needs them enabled
manually, plus a CA bundle for HTTPS verification).

```bash
# 1. Put your credentials in config.php (or set ELLEN_SECRET in the environment):
#    ELLEN_APP_NAME / ELLEN_OWNER_ID / ELLEN_SECRET / ELLEN_VERSION

php -S localhost:8788
# -> http://localhost:8788/login.php
```

Any PHP host (Apache/Nginx/FPM, XAMPP, shared hosting) works the same way —
serve this folder as the document root.

## How it works

| Page | File | What it does |
|---|---|---|
| Sign in | `login.php` | `$auth->login(...)`, then PHP session + redirect |
| Register | `register.php` | `$auth->register(...)` with license key, auto-login |
| Dashboard | `dashboard.php` | Session-protected; shows username, subscription, expiry from the login response |
| Log out | `logout.php` | Destroys the PHP session |
| Config | `config.php` | Credentials + SDK bootstrap (`ellen_auth()`, `ellen_reason()`) |

Failures show the exact server reason on the page
(`Invalid username or password`, `HWID mismatch`, …).

## Production notes

- Keep the secret in the environment (config.php already reads
  `ELLEN_SECRET` from it) — never commit a real secret.
- Add HTTPS, CSRF tokens on the forms, and rate limiting before exposing
  publicly. For persistent EllenAuth sessions, store the token server-side
  and validate with `$auth->check()`.

## Project layout

```text
php/website/
├── config.php        credentials + ellen_auth() bootstrap
├── login.php         sign-in page
├── register.php      register page (license key)
├── dashboard.php     session-protected dashboard
├── logout.php
├── lib/
│   └── EllenAuth.php vendored SDK copy (mirror of ../../../sdk/php/)
└── README.md
```

> **Vendored SDK:** `lib/EllenAuth.php` mirrors
> [`sdk/php/EllenAuth.php`](../../../sdk/php/EllenAuth.php). Refresh copies
> with the repo-root `scripts/sync-vendored-sdk.ps1`.
