// ============================================================================
// EllenAuth — JavaScript (Node) EXE example: full console project
// ----------------------------------------------------------------------------
// A complete, runnable CLI app: init -> login / register / license -> user
// panel -> session check -> variables -> upgrade -> password tools -> logout.
// The SDK is vendored in EllenAuth.js next to this file (a copy of
// ../../../sdk/javascript/EllenAuth.js) so the project runs standalone with
// zero dependencies:  node cli.js   (Node >= 18)
//
// Interactive menu, or one-shot:
//   node cli.js login <user> <pass>
//   node cli.js register <user> <pass> <license-key>
//   node cli.js license <license-key>
// On failure the real server reason is shown (auth.response.message / .code).
// ============================================================================
const fs = require("fs");
const path = require("path");
const os = require("os");
const readline = require("readline");
const { EllenAuth } = require("./EllenAuth.js");

// ---- CONFIG: replace with your app's values from the dashboard --------------
const APP_NAME = "MyApp";
const OWNERID  = "your_ownerid_here";
const SECRET   = "paste_secret_here";
const VERSION  = "1.0";
const API_URL  = "https://auth.ellencloud.app";
// ------------------------------------------------------------------------------

// Stable per-machine HWID (persisted in .hwid). The SDK's default Node HWID
// is random per process — passing a stable one explicitly is what stops
// every restart looking like a new device ("hwid_mismatch").
function loadOrCreateHwid() {
  const file = path.join(__dirname, ".hwid");
  try {
    const existing = fs.readFileSync(file, "utf8").trim();
    if (existing) return existing;
  } catch { /* create below */ }
  const hwid = `exampleapp-${os.platform()}-${os.hostname()}-${Date.now().toString(16)}`;
  fs.writeFileSync(file, hwid + "\n", "utf8");
  return hwid;
}

const hwid = loadOrCreateHwid();
const auth = new EllenAuth(APP_NAME, OWNERID, SECRET, VERSION, API_URL);
let currentUser = null; // `info` object from the last login/register/license

const rl = readline.createInterface({ input: process.stdin, output: process.stdout });
const ask = (q) => new Promise((res) => rl.question(q, res));

function report(action, err) {
  const r = auth.response || {};
  if (err) console.log(`${action} failed: ${r.message || err.message} (code=${r.code || ""}, HTTP ${r.status || ""})`);
  else console.log(`${action} OK: ${r.message}`);
}

function showPanel() {
  const u = currentUser || {};
  console.log("\n--- User panel ------------------------------------------------");
  console.log(`Username     : ${u.username || auth.username || "(license session)"}`);
  console.log(`Subscription : ${u.subscription || "-"}`);
  console.log(`Level        : ${u.level ?? "-"}`);
  console.log(`Status       : ${u.status || "active"}`);
  console.log(`Expiry       : ${u.user_expires_at || u.expires_at || "lifetime (no expiry)"}`);
  console.log(`HWID bound   : ${u.hwid_bound === false ? "no" : "yes"}  (this machine: ${hwid})`);
  console.log("----------------------------------------------------------------\n");
}

function remember(data) {
  currentUser = data && data.info ? data.info : currentUser;
}

async function main() {
  try {
    await auth.init();
    report("Init");
  } catch (e) {
    report("Init", e);
    console.log("Check the CONFIG values at the top of cli.js, then re-run.");
    rl.close();
    return;
  }

  // One-shot argv mode (same calls the menu makes).
  const [cmd, a, b, c] = process.argv.slice(2);
  try {
    if (cmd === "login") { remember(await auth.login(a, b, hwid)); report("Login"); showPanel(); }
    else if (cmd === "register") { remember(await auth.register(a, b, c, "", hwid)); report("Register"); showPanel(); }
    else if (cmd === "license") { remember(await auth.license(a, hwid)); report("License"); showPanel(); }
    else if (cmd) { console.log(`Unknown command "${cmd}". Run without arguments for the interactive menu.`); }
    else await menu();
  } catch (e) {
    report(cmd ? `${cmd[0].toUpperCase()}${cmd.slice(1)}` : "Action", e);
  } finally {
    rl.close();
  }
}

async function guard() {
  if (!auth.sessionToken) { console.log("(not logged in)\n"); return false; }
  return true;
}

async function menu() {
  let exit = false;
  while (!exit) {
    const who = auth.sessionToken ? `logged in as ${auth.username || currentUser?.username || "?"}` : "not logged in";
    console.log(`(${who}) [1] Login [2] Register [3] License [4] Check [5] My info ` +
      `[6] Variables [7] Upgrade [8] Log [9] Forgot [10] Change password [11] App info [12] Reset HWID [13] Logout [0] Exit`);
    const choice = (await ask("Choice: ")).trim();
    try {
      switch (choice) {
        case "1": remember(await auth.login((await ask("Username: ")).trim(), await ask("Password: "), hwid)); report("Login"); showPanel(); break;
        case "2": remember(await auth.register((await ask("Username: ")).trim(), await ask("Password: "), (await ask("License key: ")).trim(), "", hwid)); report("Register"); showPanel(); break;
        case "3": remember(await auth.license((await ask("License key: ")).trim(), hwid)); report("License"); showPanel(); break;
        case "4": if (await guard()) { await auth.check(); report("Session check"); } break;
        case "5": if (currentUser) showPanel(); else console.log("(log in first)\n"); break;
        case "6": {
          if (!(await guard())) break;
          const name = ((await ask("Variable name [settings]: ")).trim() || "settings");
          if ((await ask("Set [2] or Get [1]? ")).trim() === "2") { await auth.setvar(name, await ask("Value: ")); report("setvar"); }
          else { const v = await auth.getvar(name); console.log(`${name} = ${v === undefined ? "(not set)" : JSON.stringify(v)}\n`); }
          break;
        }
        case "7": await auth.upgrade((await ask("Username: ")).trim(), (await ask("New license key: ")).trim()); report("Upgrade"); console.log("(log in again to refresh your panel)\n"); break;
        case "8": if (await guard()) { await auth.log((await ask("Log message: ")).trim() || "Hello from the Node example"); report("Log"); } break;
        case "9": await auth.forgot((await ask("Username: ")).trim(), (await ask("Email: ")).trim()); report("Forgot password (check your inbox)"); break;
        case "10": if (await guard()) { await auth.changePassword(await ask("New password: ")); report("Change password"); } break;
        case "11": {
          const stats = await auth.fetchStats();
          console.log("App info (fetchStats):\n", JSON.stringify(stats, null, 2));
          if (auth.sessionToken) console.log("Online now:\n", JSON.stringify(await auth.fetchOnline(), null, 2));
          break;
        }
        case "12": if (await guard()) { await auth.resetHwid(); currentUser = null; report("HWID reset (now logged out)"); } break;
        case "13": await auth.logout().catch(() => {}); currentUser = null; report("Logout"); break;
        case "0": exit = true; break;
        case "": break;
        default: console.log("Unknown choice.\n");
      }
    } catch (e) {
      report("Action", e);
      console.log();
    }
  }
}

main().catch((e) => { console.error("Fatal:", (auth.response && auth.response.message) || e.message); rl.close(); process.exitCode = 1; });
