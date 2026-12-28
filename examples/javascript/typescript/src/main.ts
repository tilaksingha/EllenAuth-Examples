// ============================================================================
// EllenAuth — TypeScript example: full console project
// ----------------------------------------------------------------------------
// The typed counterpart of ../node: init -> login / register / license ->
// user panel -> session check -> variables -> upgrade -> password tools ->
// logout, with EllenAuth.d.ts giving the vendored EllenAuth.js a typed
// surface. Build with tsc, run with node — no runtime dependencies.
//
//   npm install        (typescript + @types/node, dev only)
//   npm start            (tsc + node dist/main.js)
//
// On failure the real server reason is shown (auth.response.message / .code).
// ============================================================================
import * as fs from "fs";
import * as path from "path";
import * as os from "os";
import * as readline from "readline";
import { EllenAuth, type EllenAuthResponse } from "./EllenAuth.js";

// ---- CONFIG: replace with your app's values from the dashboard --------------
const APP_NAME = "MyApp";
const OWNERID = "your_ownerid_here";
const SECRET = "paste_secret_here";
const VERSION = "1.0";
const API_URL = "https://auth.ellencloud.app";
// ------------------------------------------------------------------------------

// Stable per-machine HWID (persisted in .hwid) — the SDK's default Node HWID
// is random per process; pass a stable one explicitly (see ../node README).
function loadOrCreateHwid(): string {
  const file = path.join(__dirname, "..", ".hwid");
  try {
    const existing = fs.readFileSync(file, "utf8").trim();
    if (existing) return existing;
  } catch {
    /* create below */
  }
  const hwid = `exampleapp-${os.platform()}-${os.hostname()}-${Date.now().toString(16)}`;
  fs.writeFileSync(file, hwid + "\n", "utf8");
  return hwid;
}

const hwid: string = loadOrCreateHwid();
const auth: EllenAuth = new EllenAuth(APP_NAME, OWNERID, SECRET, VERSION, API_URL);
let currentUser: EllenAuthResponse["info"] | undefined;

const rl = readline.createInterface({ input: process.stdin, output: process.stdout });
const ask = (q: string): Promise<string> =>
  new Promise((res) => rl.question(q, res));

function report(action: string, err?: unknown): void {
  const r = auth.response;
  if (err !== undefined) {
    const msg = r?.message || (err instanceof Error ? err.message : String(err));
    console.log(`${action} failed: ${msg} (code=${r?.code ?? ""}, HTTP ${r?.status ?? ""})`);
  } else {
    console.log(`${action} OK: ${r?.message ?? ""}`);
  }
}

function showPanel(): void {
  const u = currentUser ?? {};
  console.log("\n--- User panel ------------------------------------------------");
  console.log(`Username     : ${u.username ?? auth.username ?? "(license session)"}`);
  console.log(`Subscription : ${u.subscription ?? "-"}`);
  console.log(`Level        : ${u.level ?? "-"}`);
  console.log(`Status       : ${u.status ?? "active"}`);
  console.log(`Expiry       : ${u.user_expires_at ?? u.expires_at ?? "lifetime (no expiry)"}`);
  console.log(`HWID bound   : ${u.hwid_bound === false ? "no" : "yes"}  (this machine: ${hwid})`);
  console.log("----------------------------------------------------------------\n");
}

function remember(data: EllenAuthResponse): void {
  if (data.info) currentUser = data.info;
}

function loggedIn(): boolean {
  return auth.sessionToken !== null;
}

async function menu(): Promise<void> {
  let exit = false;
  while (!exit) {
    const who = loggedIn() ? `logged in as ${auth.username ?? currentUser?.username ?? "?"}` : "not logged in";
    console.log(
      `(${who}) [1] Login [2] Register [3] License [4] Check [5] My info ` +
        `[6] Variables [7] Upgrade [8] Log [9] Forgot [10] Change password [11] Logout [0] Exit`,
    );
    const choice = (await ask("Choice: ")).trim();
    try {
      switch (choice) {
        case "1":
          remember(await auth.login((await ask("Username: ")).trim(), await ask("Password: "), hwid));
          report("Login");
          showPanel();
          break;
        case "2":
          remember(
            await auth.register(
              (await ask("Username: ")).trim(),
              await ask("Password: "),
              (await ask("License key: ")).trim(),
              "",
              hwid,
            ),
          );
          report("Register");
          showPanel();
          break;
        case "3":
          remember(await auth.license((await ask("License key: ")).trim(), hwid));
          report("License");
          showPanel();
          break;
        case "4":
          if (!loggedIn()) console.log("(not logged in)\n");
          else {
            await auth.check();
            report("Session check");
          }
          break;
        case "5":
          if (currentUser) showPanel();
          else console.log("(log in first)\n");
          break;
        case "6": {
          if (!loggedIn()) { console.log("(not logged in)\n"); break; }
          const name = ((await ask("Variable name [settings]: ")).trim() || "settings");
          if ((await ask("Set [2] or Get [1]? ")).trim() === "2") {
            await auth.setvar(name, await ask("Value: "));
            report("setvar");
          } else {
            const v: unknown = await auth.getvar(name);
            console.log(`${name} = ${v === undefined ? "(not set)" : JSON.stringify(v)}\n`);
          }
          break;
        }
        case "7":
          await auth.upgrade((await ask("Username: ")).trim(), (await ask("New license key: ")).trim());
          report("Upgrade");
          console.log("(log in again to refresh your panel)\n");
          break;
        case "8":
          if (!loggedIn()) { console.log("(not logged in)\n"); break; }
          await auth.log((await ask("Log message: ")).trim() || "Hello from the TypeScript example");
          report("Log");
          break;
        case "9":
          await auth.forgot((await ask("Username: ")).trim(), (await ask("Email: ")).trim());
          report("Forgot password (check your inbox)");
          break;
        case "10":
          if (!loggedIn()) { console.log("(not logged in)\n"); break; }
          await auth.changePassword(await ask("New password: "));
          report("Change password");
          break;
        case "11":
          await auth.logout().catch(() => undefined);
          currentUser = undefined;
          report("Logout");
          break;
        case "0":
          exit = true;
          break;
        case "":
          break;
        default:
          console.log("Unknown choice.\n");
      }
    } catch (err) {
      report("Action", err);
      console.log();
    }
  }
}

async function main(): Promise<void> {
  try {
    await auth.init();
    report("Init");
  } catch (err) {
    report("Init", err);
    console.log("Check the CONFIG values at the top of src/main.ts, then re-run.");
    rl.close();
    return;
  }

  const [cmd, a, b, c] = process.argv.slice(2);
  try {
    if (cmd === "login") {
      remember(await auth.login(a ?? "", b ?? "", hwid));
      report("Login");
      showPanel();
    } else if (cmd === "register") {
      remember(await auth.register(a ?? "", b ?? "", c ?? "", "", hwid));
      report("Register");
      showPanel();
    } else if (cmd === "license") {
      remember(await auth.license(a ?? "", hwid));
      report("License");
      showPanel();
    } else if (cmd) {
      console.log(`Unknown command "${cmd}". Run without arguments for the interactive menu.`);
    } else {
      await menu();
    }
  } catch (err) {
    report("Action", err);
  } finally {
    rl.close();
  }
}

main().catch((err: unknown) => {
  console.error("Fatal:", auth.response?.message ?? (err instanceof Error ? err.message : String(err)));
  rl.close();
  process.exitCode = 1;
});
