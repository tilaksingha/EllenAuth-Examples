//! EllenAuth — Rust SDK (single-file library, reqwest blocking).
//!
//! Usage:
//! ```ignore
//! let mut auth = EllenAuth::new("myapp", "OWNER_ID", "APP_SECRET", "1.0", "https://auth.ellencloud.app");
//! auth.init()?;
//! auth.login("username", "password")?;
//! // on failure: Err(server_message) — e.g. "Invalid username or password"
//! ```
//! Add to your Cargo.toml: `ellen-auth-sdk = { path = "../sdk/rust" }`
//! (or copy this file + Cargo.toml into your project).
use reqwest::blocking::Client;
use serde_json::{json, Value};
use std::time::Duration;

pub struct EllenAuth {
    name: String,
    ownerid: String,
    secret: String,
    version: String,
    api_url: String,
    http: Client,
    pub session_token: Option<String>,
    pub initialized: bool,
    pub hwid: String,
}

impl EllenAuth {
    pub fn new(name: &str, ownerid: &str, secret: &str, version: &str, api_url: &str) -> Self {
        // Windows sets COMPUTERNAME, Linux/macOS shells often HOSTNAME.
        let host = std::env::var("COMPUTERNAME")
            .or_else(|_| std::env::var("HOSTNAME"))
            .unwrap_or_else(|_| "rust-client".to_string());
        let mut hasher = std::collections::hash_map::DefaultHasher::new();
        use std::hash::{Hash, Hasher};
        host.hash(&mut hasher);
        Self {
            name: name.to_string(),
            ownerid: ownerid.to_string(),
            secret: secret.to_string(),
            version: if version.is_empty() { "1.0".to_string() } else { version.to_string() },
            api_url: api_url.trim_end_matches('/').to_string(),
            http: Client::builder().timeout(Duration::from_secs(15)).build().expect("http client"),
            session_token: None,
            initialized: false,
            hwid: format!("{:016x}", hasher.finish()),
        }
    }

    fn check_init(&self) -> Result<(), String> {
        if self.initialized {
            Ok(())
        } else {
            Err("Call init() first".to_string())
        }
    }

    fn post(&self, action: &str, mut payload: Value) -> Result<Value, String> {
        if payload.get("ownerid").is_none() {
            payload["ownerid"] = json!(self.ownerid);
        }
        let url = format!("{}/api/v1/{}/{}", self.api_url, self.name, action);
        let resp = self
            .http
            .post(&url)
            .header("Content-Type", "application/json")
            .header("X-App-Secret", &self.secret)
            .header("X-Owner-Id", &self.ownerid)
            .json(&payload)
            .send()
            .map_err(|e| e.to_string())?;
        let v: Value = resp.json().map_err(|e| e.to_string())?;
        if v.get("success").and_then(|s| s.as_bool()) != Some(true) {
            let msg = v
                .get("message")
                .and_then(|m| m.as_str())
                .or_else(|| v.get("detail").and_then(|m| m.as_str()))
                .unwrap_or("Request failed");
            return Err(msg.to_string());
        }
        Ok(v)
    }

    pub fn init(&mut self) -> Result<bool, String> {
        self.post("init", json!({ "version": self.version, "secret": self.secret }))?;
        self.initialized = true;
        Ok(true)
    }

    pub fn license(&mut self, key: &str) -> Result<Value, String> {
        self.check_init()?;
        let d = self.post("license", json!({ "key": key, "hwid": self.hwid, "version": self.version }))?;
        self.session_token = d.get("session_token").and_then(|s| s.as_str()).map(|s| s.to_string());
        Ok(d)
    }

    pub fn register(&mut self, username: &str, password: &str, key: &str) -> Result<Value, String> {
        self.check_init()?;
        let d = self.post("register", json!({ "username": username, "pass": password, "key": key, "hwid": self.hwid }))?;
        self.session_token = d.get("session_token").and_then(|s| s.as_str()).map(|s| s.to_string());
        Ok(d)
    }

    pub fn login(&mut self, username: &str, password: &str) -> Result<Value, String> {
        self.check_init()?;
        let d = self.post("login", json!({ "username": username, "pass": password, "hwid": self.hwid }))?;
        self.session_token = d.get("session_token").and_then(|s| s.as_str()).map(|s| s.to_string());
        Ok(d)
    }

    pub fn check(&self) -> Result<bool, String> {
        self.check_init()?;
        if self.session_token.is_none() {
            return Err("Session invalid: not logged in".to_string());
        }
        self.post("check", json!({ "session_token": self.session_token.clone().unwrap_or_default() }))?;
        Ok(true)
    }

    pub fn var(&self, var_id: &str) -> Result<String, String> {
        self.check_init()?;
        let d = self.post("var", json!({ "var_id": var_id, "session_token": self.session_token.clone().unwrap_or_default() }))?;
        Ok(d.get("data").and_then(|x| x.get("value")).and_then(|v| v.as_str()).unwrap_or("").to_string())
    }

    pub fn fetch_stats(&self) -> Result<Value, String> {
        self.check_init()?;
        let d = self.post("fetchStats", json!({ "secret": self.secret }))?;
        Ok(d.get("appinfo").cloned().unwrap_or(Value::Null))
    }
}
