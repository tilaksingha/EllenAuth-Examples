//! EllenAuth — Rust EXE example (command-line app).
//! Replace the credentials below with your app's from the EllenAuth dashboard.
//! Run: cargo run
//!   ELLEN_LICENSE=ELLEN-XXXX-XXXX-XXXX-XXXX cargo run   (license check)
//!   cargo run -- login <username> <password>
//!   cargo run -- register <username> <password> <license-key>
//!   cargo run -- license <license-key>
//! On failure the real server reason is printed (e.g. "Invalid username or password").
use ellen_auth_sdk::EllenAuth;

// TODO: your app credentials from the EllenAuth dashboard.
const APP_NAME: &str = "MyApp";
const OWNERID: &str = "your_ownerid_here";
const SECRET: &str = "paste_secret_here";
const VERSION: &str = "1.0";
const API_URL: &str = "https://auth.ellencloud.app";

macro_rules! report {
    ($action:expr, $result:expr) => {
        match $result {
            Ok(d) => {
                let msg = d.get("message").and_then(|m| m.as_str()).unwrap_or("OK");
                println!("{} OK: {}", $action, msg);
            }
            Err(e) => println!("{} failed: {}", $action, e),
        }
    };
}

fn main() {
    let mut auth = EllenAuth::new(APP_NAME, OWNERID, SECRET, VERSION, API_URL);
    if let Err(e) = auth.init() {
        println!("Init failed: {}", e);
        return;
    }
    println!("Init OK");

    let args: Vec<String> = std::env::args().collect();
    match args.get(1).map(|s| s.as_str()) {
        Some("login") if args.len() >= 4 => report!("Login", auth.login(&args[2], &args[3])),
        Some("register") if args.len() >= 5 => {
            report!("Register", auth.register(&args[2], &args[3], &args[4]))
        }
        Some("license") if args.len() >= 3 => report!("License", auth.license(&args[2])),
        _ => {
            // Default demo: license check only when ELLEN_LICENSE is provided.
            match std::env::var("ELLEN_LICENSE") {
                Ok(key) if !key.is_empty() => report!("License", auth.license(&key)),
                _ => println!("initialized: {}", auth.initialized),
            }
        }
    }
}
