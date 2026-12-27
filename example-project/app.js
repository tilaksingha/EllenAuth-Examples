// ============================================================================
// EllenAuth Example Project — a small but complete app that USES EllenAuth
// ----------------------------------------------------------------------------
// Unlike the snippet-style examples in ../examples (one call, then exit), this
// project models a real product flow end to end:
//
//   first run        -> configure your app credentials (saved to config.json)
//   register / login -> license-key registration or username/password login
//   user panel       -> shows username, subscription, level, expiry, HWID
//   session restore  -> re-runs check() on startup, no password needed
//   upgrade          -> redeem another license key on the same account
//   variables        -> per-user getvar/setvar (e.g. in-app settings)
//   password tools   -> change password, forgot-password email
//   logout           -> server-side session invalidation + local cleanup
//
// It uses the repo's JavaScript SDK directly (../sdk/javascript/EllenAuth.js)
// so there is exactly one SDK copy to keep in sync. For your own app, copy
// that single file into your project — see the repo README.
//
// Run:  node app.js          (interactive menu)
//       node app.js --help   (usage + config help, no network)
// Requires Node.js >= 18 (global fetch). Zero npm dependencies.
//
// Config (first match wins):
//   1. Environment: ELLENAUTH_APP_NAME, ELLENAUTH_OWNERID, ELLENAUTH_SECRET,
//      ELLENAUTH_VERSION, ELLENAUTH_API_URL
//   2. config.json next to this file (copy config.example.json, or just run
//      the app once and answer the prompts — it saves config.json for you)
// Local state (gitignored): config.json (your secrets), session.json
// (session token + cached user info), .hwid (stable per-machine HWID).
// ============================================================================

const fs = require("fs");
const path = require("path");
const os = require("os");
const readline = require("readline");
const crypto = require("crypto");
const { EllenAuth } = require("../sdk/javascript/EllenAuth.js");

const HERE = __dirname;
const CONFIG_FILE = path.join(HERE, "config.json");
const SESSION_FILE = path.join(HERE, "session.json");
const HWID_FILE = path.join(HERE, ".hwid");

const rl = readline.createInterface({ input: process.stdin, output: process.stdout });
const ask = (q) => new Promise((res) => rl.question(q, res));

// ----------------------------------------------------------------------------
// Config
// ----------------------------------------------------------------------------
function loadConfigFile() {
  try {
    return JSON.parse(fs.readFileSync(CONFIG_FILE, "utf8"));
  } catch {
    return {};
  }
}

function saveConfigFile(cfg) {
  fs.writeFileSync(CONFIG_FILE, JSON.stringify(cfg, null, 2) + "\n", "utf8");
}

async function resolveConfig() {
  const fromFile = loadConfigFile();
  const cfg = {
    appName: process.env.ELLENAUTH_APP_NAME || fromFile.appName || "",
    ownerid: process.env.ELLENAUTH_OWNERID || fromFile.ownerid || "",
    secret: process.env.ELLENAUTH_SECRET || fromFile.secret || "",
    version: process.env.ELLENAUTH_VERSION || fromFile.version || "1.0",
    apiUrl: process.env.ELLENAUTH_API_URL || fromFile.apiUrl || "https://auth.ellencloud.app",
  };

  const isPlaceholder = (v) => !v || /paste_|your_.*_here|^MyApp$/.test(v);
  if (isPlaceholder(cfg.appName) || isPlaceholder(cfg.ownerid) || isPlaceholder(cfg.secret)) {
    console.log("\nFirst-run setup — paste the values from your EllenAuth dashboard");
    console.log("(Application page: name, ownerid, secret, version).");
    console.log("They are saved to config.json (gitignored — never commit it).\n");
    if (isPlaceholder(cfg.appName)) cfg.appName = (await ask("App name: ")).trim();
    if (isPlaceholder(cfg.ownerid)) cfg.ownerid = (await ask("Owner ID: ")).trim();
    if (isPlaceholder(cfg.secret)) cfg.secret = (await ask("App secret: ")).trim();
    if (!cfg.version) cfg.version = (await ask("App version [1.0]: ")).trim() || "1.0";
    saveConfigFile(cfg);
    console.log(`Saved ${CONFIG_FILE}\n`);
  }
  return cfg;
}

// ----------------------------------------------------------------------------
// Stable per-machine HWID
// The SDK's built-in Node HWID is random *per process* — a real app must pass
// a stable one explicitly, or every restart looks like a new device and login
// fails with HWID mismatch. We persist ours in .hwid (machine-local state).
// Real apps typically derive it from a machine id / install id instead.
// ----------------------------------------------------------------------------
function loadOrCreateHwid() {
  try {
    const existing = fs.readFileSync(HWID_FILE, "utf8").trim();
    if (existing) return existing;
  } catch { /* create below */ }
  const seed = `${os.platform()}-${os.hostname()}-${crypto.randomBytes(8).toString("hex")}`;
  const hwid = `exampleapp-${seed.replace(/\s+/g, "-")}`;
  fs.writeFileSync(HWID_FILE, hwid + "\n", "utf8");
  return hwid;
}

// ----------------------------------------------------------------------------
// Session persistence (token + user info cached at login)
// ----------------------------------------------------------------------------
function saveSession(username, token, info) {
  fs.writeFileSync(
    SESSION_FILE,
    JSON.stringify({ username, sessionToken: token, info: info || null, savedAt: new Date().toISOString() }, null, 2),
    "utf8"
  );
}

function loadSession() {
  try {
    const s = JSON.parse(fs.readFileSync(SESSION_FILE, "utf8"));
    return s && s.sessionToken ? s : null;
  } catch {
    return null;
  }
}

function clearSession() {
  try { fs.unlinkSync(SESSION_FILE); } catch { /* already gone */ }
}

// ----------------------------------------------------------------------------
// Display helpers
// ----------------------------------------------------------------------------
function fail(action, err) {
  const r = auth.response || {};
  console.log(`\n✗ ${action} failed: ${r.message || (err && err.message) || "unknown error"}` +
    (r.code ? ` (code=${r.code})` : "") + "\n");
}

function ok(action) {
  const r = auth.response || {};
  console.log(`\n✓ ${action} OK${r.message ? `: ${r.message}` : ""}\n`);
}

function daysLeft(isoDate) {
  if (!isoDate) return "LIFETIME";
  const ms = new Date(isoDate).getTime() - Date.now();
  const days = Math.ceil(ms / 86400000);
  return days < 0 ? "EXPIRED" : `${days} day(s) left`;
}

function maskHwid(hwid) {
  if (!hwid || hwid.length < 14) return hwid || "-";
  return `${hwid.slice(0, 10)}…${hwid.slice(-4)}`;
}

let auth = null; // EllenAuth instance (created in main)
let hwid = "";
let currentUser = null; // info object cached from login/register/license

function requireLogin() {
  if (!auth || !auth.sessionToken) {
    console.log("\n(not logged in — login or register first)\n");
    return false;
  }
  return true;
}

function showUserCard(title) {
  const u = currentUser || {};
  console.log(`\n┌─ ${title} ${"─".repeat(Math.max(0, 46 - title.length))}┐`);
  const row = (k, v) => console.log(`│ ${k.padEnd(18)} ${v ?? "-"}`.padEnd(62) + "│");
  row("Username", u.username || auth.username || "(license session)");
  row("Subscription", u.subscription || "-");
  row("Level", u.level ?? "-");
  row("Status", u.status || "active");
  row("Subscription expiry", u.user_expires_at || u.expires_at
    ? `${u.user_expires_at || u.expires_at} (${daysLeft(u.user_expires_at || u.expires_at)})`
    : "LIFETIME (no expiry)");
  row("Session expires", u.session_expires_at || currentUser?.session_expires_at || "-");
  row("HWID bound", u.hwid_bound === false ? "no" : "yes");
  row("This machine HWID", maskHwid(hwid));
  if (u.ip) row("IP (at login)", u.ip);
  if (u.key) row("License key", `${String(u.key).slice(0, 8)}…`);
  console.log(`└${"─".repeat(61)}┘\n`);
}

function rememberUser(data) {
  // Login/register/license responses carry an `info` object (see README,
  // "SDK contract"). We cache it so the panel works after a restart too.
  currentUser = {
    ...(data.info || {}),
    session_expires_at: data.expires_at || null,
  };
  if (data.session_token) saveSession(auth.username || currentUser.username || "", data.session_token, currentUser);
}

// ----------------------------------------------------------------------------
// Menu actions — each maps 1:1 to an SDK call. Real apps replace the prompts
// with their own UI; the auth logic stays exactly this.
// ----------------------------------------------------------------------------
async function doLogin() {
  const username = (await ask("Username: ")).trim();
  const password = await ask("Password: ");
  try {
    const data = await auth.login(username, password, hwid);
    rememberUser(data);
    ok("Login");
    showUserCard("Logged in");
  } catch (e) { fail("Login", e); }
}

async function doRegister() {
  const username = (await ask("Username: ")).trim();
  const password = await ask("Password: ");
  const key = (await ask("License key: ")).trim();
  const email = (await ask("Email (optional, for password reset): ")).trim();
  try {
    const data = await auth.register(username, password, key, email, hwid);
    rememberUser(data);
    ok("Register");
    showUserCard("Registered + logged in");
  } catch (e) { fail("Register", e); }
}

async function doLicense() {
  const key = (await ask("License key: ")).trim();
  try {
    const data = await auth.license(key, hwid);
    rememberUser(data);
    ok("License");
    showUserCard("License session");
  } catch (e) { fail("License", e); }
}

async function doCheck() {
  if (!requireLogin()) return;
  try {
    await auth.check();
    ok("Session check");
    if (currentUser) showUserCard("Session valid (info cached at login)");
  } catch (e) { fail("Session check", e); }
}

async function doUpgrade() {
  const username = (await ask("Username: ")).trim() || auth.username || "";
  const key = (await ask("New license key: ")).trim();
  try {
    await auth.upgrade(username, key);
    ok("Upgrade");
    console.log("Log in again to see the new subscription/expiry in your panel.\n");
  } catch (e) { fail("Upgrade", e); }
}

async function doVars() {
  if (!requireLogin()) return;
  const action = (await ask("Get [1] or Set [2] a per-user variable? ")).trim();
  const name = ((await ask("Variable name [settings]: ")).trim() || "settings");
  try {
    if (action === "2") {
      const value = await ask("Value: ");
      await auth.setvar(name, value);
      ok(`setvar ${name}`);
    } else {
      const value = await auth.getvar(name);
      console.log(`\n${name} = ${value === undefined || value === null ? "(not set)" : JSON.stringify(value)}\n`);
    }
  } catch (e) { fail("Variable", e); }
}

async function doChangePassword() {
  if (!requireLogin()) return;
  const np = await ask("New password: ");
  try {
    await auth.changePassword(np);
    ok("Change password");
  } catch (e) { fail("Change password", e); }
}

async function doForgot() {
  const username = (await ask("Username: ")).trim();
  const email = (await ask("Email: ")).trim();
  try {
    await auth.forgot(username, email);
    ok("Forgot password (check your inbox for the reset link/code)");
  } catch (e) { fail("Forgot password", e); }
}

async function doAppInfo() {
  try {
    const stats = await auth.fetchStats();
    console.log("\nApp info (fetchStats):\n", JSON.stringify(stats, null, 2), "\n");
  } catch (e) { fail("fetchStats", e); }
  if (auth.sessionToken) {
    try {
      const online = await auth.fetchOnline();
      console.log("Online users now:\n", JSON.stringify(online, null, 2), "\n");
    } catch (e) { fail("fetchOnline", e); }
  }
}

async function doLog() {
  if (!requireLogin()) return;
  const message = (await ask("Log message: ")).trim() || "Hello from the example project";
  try {
    await auth.log(message);
    ok("Log event sent (visible in the dashboard)");
  } catch (e) { fail("Log", e); }
}

async function doResetHwid() {
  if (!requireLogin()) return;
  const confirm = (await ask("Reset HWID for this account? You will be logged out. [y/N] ")).trim().toLowerCase();
  if (confirm !== "y" && confirm !== "yes") return;
  try {
    await auth.resetHwid();
    ok("HWID reset");
    currentUser = null;
    clearSession();
  } catch (e) { fail("Reset HWID", e); }
}

async function doLogout() {
  try { await auth.logout(); } catch { /* already gone server-side */ }
  ok("Logout (session cleared locally too)");
  currentUser = null;
  clearSession();
}

const MENU = `
  ── Menu ──────────────────────────────────────────────
  [1] Login            [7]  Per-user variables (demo)
  [2] Register         [8]  Change password
  [3] License only     [9]  Forgot password (email)
  [4] Check session    [10] App info / online users
  [5] My info (panel)  [11] Send a log event
  [6] Upgrade (key)    [12] Reset HWID    [13] Logout    [0] Exit
`;

async function main() {
  console.log("\n==================================================");
  console.log("  EllenAuth Example Project — a real app flow");
  console.log("==================================================");

  const cfg = await resolveConfig();
  hwid = loadOrCreateHwid();
  auth = new EllenAuth(cfg.appName, cfg.ownerid, cfg.secret, cfg.version, cfg.apiUrl);

  try {
    await auth.init();
    ok(`Init (app "${cfg.appName}" @ ${cfg.apiUrl})`);
  } catch (e) {
    fail("Init", e);
    console.log("Check config.json (app name / ownerid / secret / version), then restart.\n");
    rl.close();
    return;
  }

  // Restore a previous session if one was saved (what a real app does on
  // startup: skip the login screen when the stored token still validates).
  const saved = loadSession();
  if (saved) {
    auth.sessionToken = saved.sessionToken;
    auth.username = saved.username || "";
    currentUser = saved.info || null;
    try {
      await auth.check();
      ok("Restored previous session");
      showUserCard("Welcome back");
    } catch (e) {
      console.log("(saved session is no longer valid — please log in again)\n");
      auth.sessionToken = null;
      currentUser = null;
      clearSession();
    }
  }

  let exit = false;
  while (!exit) {
    const who = auth.sessionToken ? `logged in as ${auth.username || currentUser?.username || "?"} ` : "not logged in ";
    console.log(`(${who})`);
    console.log(MENU);
    const choice = (await ask("Choose: ")).trim();
    try {
      switch (choice) {
        case "1": await doLogin(); break;
        case "2": await doRegister(); break;
        case "3": await doLicense(); break;
        case "4": await doCheck(); break;
        case "5":
          if (currentUser) showUserCard("My info (cached at login)");
          else console.log("\n(no user info yet — log in first)\n");
          break;
        case "6": await doUpgrade(); break;
        case "7": await doVars(); break;
        case "8": await doChangePassword(); break;
        case "9": await doForgot(); break;
        case "10": await doAppInfo(); break;
        case "11": await doLog(); break;
        case "12": await doResetHwid(); break;
        case "13": await doLogout(); break;
        case "0": exit = true; break;
        case "": break;
        default: console.log("\nUnknown choice.\n");
      }
    } catch (e) {
      fail("Action", e);
    }
  }

  rl.close();
  console.log("Bye. Your session (if logged in) is saved in session.json for next run.\n");
}

function printHelp() {
  console.log(`
EllenAuth Example Project — a complete app flow on the EllenAuth JS SDK.

Usage:
  node app.js           Interactive menu (register / login / panel / upgrade / ...)
  node app.js --help    This help (no network, no prompts)

Setup (once):
  1. Create an Application at https://auth.ellencloud.app
  2. Run "node app.js" and paste name / ownerid / secret / version when asked,
     or copy config.example.json to config.json and fill it in yourself.
     Env-var alternative: ELLENAUTH_APP_NAME, ELLENAUTH_OWNERID,
     ELLENAUTH_SECRET, ELLENAUTH_VERSION, ELLENAUTH_API_URL.
  3. Register needs a license key you generated in the dashboard.

Files it creates locally (all gitignored, never commit):
  config.json   your app credentials
  session.json  session token + user info cached at login
  .hwid         stable per-machine HWID for this demo

Requires Node.js >= 18. SDK: ../sdk/javascript/EllenAuth.js (zero deps).
`);
}

// Entry point ---------------------------------------------------------------
if (process.argv.includes("--help") || process.argv.includes("-h") || process.argv.includes("help")) {
  printHelp();
} else {
  main().catch((e) => {
    console.error("Fatal:", (auth && auth.response && auth.response.message) || e.message);
    rl.close();
    process.exitCode = 1;
  });
}
