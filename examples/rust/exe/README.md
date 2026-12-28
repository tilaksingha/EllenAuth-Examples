# EllenAuth — Rust EXE Example Project

A complete, runnable **Rust console application**: `init → login /
register / license → user panel → session check → app variable → app
info`. The SDK is a vendored crate in `./ellenauth` (reqwest blocking +
serde_json), referenced by path — the project builds standalone with
`cargo run`.

## Run

Requirements: Rust (stable, edition 2021). Internet on first build to
fetch the SDK's crates (reqwest/serde_json).

```bash
# 1. Put your credentials in src/main.rs (CONFIG block at the top):
#    APP_NAME / OWNERID / SECRET / VERSION from your dashboard Application.

cargo run                          # interactive menu
cargo run -- login <user> <pass>
cargo run -- register <user> <pass> <license-key>
cargo run -- license <license-key>
```

## What it demonstrates

| Menu | SDK call | Notes |
|---|---|---|
| 1 Login | `auth.login(user, pass)` | Panel parsed from the returned `info` object |
| 2 Register | `auth.register(user, pass, key)` | One-time key → HWID-bound account |
| 3 License only | `auth.license(key)` | Key-only session |
| 4 Check | `auth.check()` | Session token still valid? |
| 5 My info | cached `info` Value | username, subscription, status, expiry |
| 6 App variable | `auth.var(id)` | App-level variable from the dashboard |
| 7 App info | `auth.fetch_stats()` | App info (`appinfo` object) |

The SDK binds HWID internally (`auth.hwid`, a stable per-machine hash of
the hostname) and attaches it to every auth call. On failure each method
returns `Err(String)` carrying the exact server reason — e.g.
`Login failed: Invalid username or password`, `HWID mismatch`.

## Project layout

```text
rust/exe/
├── Cargo.toml            app crate (path-depends on ./ellenauth)
├── src/main.rs           the app (CONFIG block + menu + argv mode)
├── ellenauth/            vendored SDK crate (mirror of ../../../sdk/rust/)
│   ├── Cargo.toml
│   └── src/lib.rs
└── README.md
```

> **Vendored SDK:** `ellenauth/` mirrors
> [`sdk/rust/`](../../../sdk/rust) so this folder builds on its own.
> Refresh copies with the repo-root `scripts/sync-vendored-sdk.ps1`.
> Using the SDK in your own crate is the same one line:
> `ellen-auth-sdk = { path = "ellenauth" }` (or point it at a clone of
> `sdk/rust/`).
