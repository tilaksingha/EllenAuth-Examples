// EllenAuth — JavaScript (Node) EXE example (command-line app)
// Replace the credentials below with your app's from the EllenAuth dashboard.
// Run:  node cli.js            (interactive)
//       node cli.js login <user> <pass>
//       node cli.js register <user> <pass> <license-key>
//       node cli.js license <license-key>
// On failure the real server reason is shown (auth.response.message / .code).
const readline = require("readline");
const { EllenAuth } = require("../../../sdk/javascript/EllenAuth.js");

const auth = new EllenAuth(
  "MyApp",               // App name
  "your_ownerid_here",   // Owner ID
  "paste_secret_here",   // App secret
  "1.0",                 // App version
  "https://auth.ellencloud.app");

const rl = readline.createInterface({ input: process.stdin, output: process.stdout });
const ask = (q) => new Promise((res) => rl.question(q, res));

function report(action, ok, err) {
  if (!ok) {
    console.log(`${action} failed: ${auth.response.message || err.message} (code=${auth.response.code || ""})`);
  } else {
    console.log(`${action} OK: ${auth.response.message}`);
  }
}

(async () => {
  try {
    await auth.init();
    console.log(`Init OK: ${auth.response.message}`);
  } catch (e) {
    console.log(`Init failed: ${auth.response.message || e.message} (code=${auth.response.code || ""})`);
    rl.close();
    return;
  }

  const [cmd, a, b, c] = process.argv.slice(2);
  try {
    if (cmd === "login") {
      try { await auth.login(a, b); report("Login", true, null); }
      catch (e) { report("Login", false, e); }
    } else if (cmd === "register") {
      try { await auth.register(a, b, c); report("Register", true, null); }
      catch (e) { report("Register", false, e); }
    } else if (cmd === "license") {
      try { await auth.license(a); report("License", true, null); }
      catch (e) { report("License", false, e); }
    } else {
      const choice = (await ask("Login [1], Register [2], License only [3]? ")).trim();
      if (choice === "2") {
        const user = (await ask("Username: ")).trim();
        const pass = await ask("Password: ");
        const key = (await ask("License key: ")).trim();
        try { await auth.register(user, pass, key); report("Register", true, null); }
        catch (e) { report("Register", false, e); }
      } else if (choice === "3") {
        const key = (await ask("License key: ")).trim();
        try { await auth.license(key); report("License", true, null); }
        catch (e) { report("License", false, e); }
      } else {
        const user = (await ask("Username: ")).trim();
        const pass = await ask("Password: ");
        try { await auth.login(user, pass); report("Login", true, null); }
        catch (e) { report("Login", false, e); }
      }
    }
  } catch (e) {
    // argv-mode failures land here (report() above only prints on success path)
    const action = cmd === "register" ? "Register" : cmd === "license" ? "License" : "Login";
    report(action, false, e);
  } finally {
    rl.close();
  }
})();
