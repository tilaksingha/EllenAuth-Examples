# EllenAuth — PHP CLI Example Project

A complete, runnable **PHP console application**: `init → login / register /
license → user panel → session check → variables → upgrade → password
tools → logout`. Useful for admin scripts, bots, and server-side tooling —
and as the CLI counterpart of the [PHP website example](../website).

## Run

Requirements: PHP ≥ 8.0 with the cURL + OpenSSL extensions enabled
(`extension=curl`, `extension=openssl` in php.ini — default on standard
hosting and most packages; a bare PHP-for-Windows zip needs them enabled
manually, plus a CA bundle for HTTPS verification).

```bash
# 1. Put your credentials in cli.php (CONFIG block at the top):
#    APP_NAME / OWNERID / SECRET (or ELLEN_SECRET env) / VERSION

php cli.php            # interactive menu
php cli.php login <user> <pass>
php cli.php register <user> <pass> <license-key>
php cli.php license <license-key>
```

## What it demonstrates

| Menu | SDK call | Notes |
|---|---|---|
| 1 Login | `$auth->login($user, $pass, $hwid)` | Panel: subscription, level, status, expiry |
| 2 Register | `$auth->register($user, $pass, $key, $email, $hwid)` | One-time key → HWID-bound account |
| 3 License only | `$auth->license($key, $hwid)` | Key-only session |
| 4 Check | `$auth->check()` | Session token still valid? |
| 5 My info | `response['info']` | Cached from the login response |
| 6 Variables | `$auth->getvar($name)` / `$auth->setvar($name, $data)` | Per-user storage |
| 7 Upgrade | `$auth->upgrade($user, $newKey)` | Redeem another key |
| 8 Log | `$auth->log($message)` | Event visible in the dashboard |
| 9/10 Password | `$auth->forgot(...)` / `$auth->changePassword(...)` | Email reset / authenticated change |
| 11 App info | `$auth->fetchStats()` / `$auth->fetchOnline()` | App info + who's online |
| 12/13 | `$auth->resetHwid()` / `$auth->logout()` | Unbind device / end session |

HWID comes from `$auth->getHWID()` and is passed explicitly to every auth
call. Every failure prints the exact server reason:
`Login failed: HWID mismatch (code=hwid_mismatch, HTTP 403)`.

## Project layout

```text
php/cli/
├── cli.php         the app (CONFIG block + menu + argv mode)
├── EllenAuth.php   vendored SDK copy (mirror of ../../../sdk/php/)
└── README.md
```

> **Vendored SDK:** `EllenAuth.php` mirrors
> [`sdk/php/EllenAuth.php`](../../../sdk/php/EllenAuth.php). Refresh copies
> with the repo-root `scripts/sync-vendored-sdk.ps1`.

## Notes

- This is a CLI app: prompts read from STDIN (passwords echoed). For a web
  UI use the [PHP website example](../website) instead — same SDK calls,
  secret stays server-side.
