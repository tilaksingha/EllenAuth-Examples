//! EllenAuth — Rust EXE example: full console project.
//!
//! A complete, runnable CLI app: init -> login / register / license -> user
//! panel -> session check -> app variable -> app info.
//! The SDK is vendored in ../ellenauth (a copy of ../../../sdk/rust) and
//! referenced by path from Cargo.toml, so the project builds standalone:
//!
//!   cargo run                 (interactive menu)
//!   cargo run -- login <username> <password>
//!   cargo run -- register <username> <password> <license-key>
//!   cargo run -- license <license-key>
//!
//! On failure the Err(String) carries the real server reason
//! (e.g. "Invalid username or password", "HWID mismatch").

use ellen_auth_sdk::EllenAuth;
use serde_json::Value;
use std::io::{self, Write};

// ---- CONFIG: replace with your app's values from the dashboard --------------
const APP_NAME: &str = "MyApp";
const OWNERID: &str = "your_ownerid_here";
const SECRET: &str = "paste_secret_here";
const VERSION: &str = "1.0";
const API_URL: &str = "https://auth.ellencloud.app";
// ------------------------------------------------------------------------------

fn ask(label: &str) -> String {
    print!("{}", label);
    let _ = io::stdout().flush();
    let mut line = String::new();
    let _ = io::stdin().read_line(&mut line);
    line.trim().to_string()
}

fn report(action: &str, result: &Result<Value, String>) {
    match result {
        Ok(d) => {
            let msg = d.get("message").and_then(|m| m.as_str()).unwrap_or("OK");
            println!("{} OK: {}", action, msg);
        }
        Err(e) => println!("{} failed: {}", action, e),
    }
}

fn info_str(info: &Option<Value>, key: &str) -> String {
    info.as_ref()
        .and_then(|i| i.get(key))
        .and_then(|v| v.as_str())
        .unwrap_or("")
        .to_string()
}

fn show_panel(auth: &EllenAuth, info: &Option<Value>) {
    let username = info_str(info, "username");
    let subscription = info_str(info, "subscription");
    let mut expiry = info_str(info, "user_expires_at");
    if expiry.is_empty() {
        expiry = info_str(info, "expires_at");
    }
    println!("\n--- User panel ------------------------------------------------");
    println!("Username     : {}", if username.is_empty() { "(license session)" } else { &username });
    println!("Subscription : {}", subscription);
    println!("Status       : {}", {
        let s = info_str(info, "status");
        if s.is_empty() { "active".to_string() } else { s }
    });
    println!("Expiry       : {}", if expiry.is_empty() { "lifetime (no expiry)".to_string() } else { expiry });
    println!("HWID         : {}", auth.hwid);
    println!("----------------------------------------------------------------\n");
}

fn remember(resp: &Value) -> Option<Value> {
    resp.get("info").cloned()
}

fn main() {
    let mut auth = EllenAuth::new(APP_NAME, OWNERID, SECRET, VERSION, API_URL);

    if let Err(e) = auth.init() {
        println!("Init failed: {}", e);
        println!("Check the CONFIG values at the top of src/main.rs, then re-run.");
        return;
    }
    println!("Init OK");

    // One-shot argv mode (same calls the menu makes).
    let args: Vec<String> = std::env::args().collect();
    match args.get(1).map(|s| s.as_str()) {
        Some("login") if args.len() >= 4 => {
            let r = auth.login(&args[2], &args[3]);
            report("Login", &r);
            if let Ok(d) = &r {
                show_panel(&auth, &remember(d));
            }
            return;
        }
        Some("register") if args.len() >= 5 => {
            let r = auth.register(&args[2], &args[3], &args[4]);
            report("Register", &r);
            if let Ok(d) = &r {
                show_panel(&auth, &remember(d));
            }
            return;
        }
        Some("license") if args.len() >= 3 => {
            let r = auth.license(&args[2]);
            report("License", &r);
            if let Ok(d) = &r {
                show_panel(&auth, &remember(d));
            }
            return;
        }
        Some(other) => {
            println!("unknown command: {} (try login/register/license, or no args for the menu)", other);
            return;
        }
        None => {}
    }

    let mut logged_in = false;
    let mut info: Option<Value> = None;
    loop {
        println!(
            "({}) [1] Login [2] Register [3] License only [4] Check session [5] My info [6] App variable [7] App info [0] Exit",
            if logged_in { "logged in" } else { "not logged in" }
        );
        match ask("Choice: ").as_str() {
            "1" => {
                let u = ask("Username: ");
                let p = ask("Password: ");
                let r = auth.login(&u, &p);
                report("Login", &r);
                if let Ok(d) = &r {
                    info = remember(d);
                    logged_in = true;
                    show_panel(&auth, &info);
                }
            }
            "2" => {
                let u = ask("Username: ");
                let p = ask("Password: ");
                let k = ask("License key: ");
                let r = auth.register(&u, &p, &k);
                report("Register", &r);
                if let Ok(d) = &r {
                    info = remember(d);
                    logged_in = true;
                    show_panel(&auth, &info);
                }
            }
            "3" => {
                let k = ask("License key: ");
                let r = auth.license(&k);
                report("License", &r);
                if let Ok(d) = &r {
                    info = remember(d);
                    logged_in = true;
                    show_panel(&auth, &info);
                }
            }
            "4" => match auth.check() {
                Ok(_) => println!("Session valid (check OK).\n"),
                Err(e) => {
                    logged_in = false;
                    println!("Session invalid: {}\n", e);
                }
            },
            "5" => {
                if logged_in {
                    show_panel(&auth, &info);
                } else {
                    println!("(log in first — user info arrives with the login response)\n");
                }
            }
            "6" => {
                let id = ask("Variable id: ");
                match auth.var(&id) {
                    Ok(v) => println!("var({}) = {}\n", id, v),
                    Err(e) => println!("var failed: {}\n", e),
                }
            }
            "7" => match auth.fetch_stats() {
                Ok(v) => println!("App info (fetchStats): {}\n", v),
                Err(e) => println!("fetchStats failed: {}\n", e),
            },
            "0" => break,
            "" => {}
            _ => println!("Unknown choice.\n"),
        }
    }
}
