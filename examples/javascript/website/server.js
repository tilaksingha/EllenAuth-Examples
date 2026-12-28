// EllenAuth — JavaScript website example (zero-dependency Node server).
//
// The browser page never sees your app secret: it talks to this server's
// /api/* endpoints, and this server talks to EllenAuth with the SDK.
// Run:  node server.js        -> http://127.0.0.1:8788
// Configure via environment: ELLEN_APP_NAME, ELLEN_OWNER_ID, ELLEN_SECRET,
// ELLEN_VERSION, ELLEN_API_URL (defaults below are placeholders).
const http = require("http");
const fs = require("fs");
const path = require("path");
const { EllenAuth } = require("./EllenAuth.js"); // vendored copy (mirror of ../../../sdk/javascript/EllenAuth.js)

const auth = new EllenAuth(
  process.env.ELLEN_APP_NAME || "MyApp",
  process.env.ELLEN_OWNER_ID || "your_ownerid_here",
  process.env.ELLEN_SECRET || "paste_secret_here",
  process.env.ELLEN_VERSION || "1.0",
  process.env.ELLEN_API_URL || "https://auth.ellencloud.app");

let initPromise = null;
function ensureInit() {
  if (!auth.initialized) {
    initPromise = initPromise || auth.init().catch((e) => { initPromise = null; throw e; });
    return initPromise;
  }
  return Promise.resolve();
}

function sendJson(res, obj, status = 200) {
  res.writeHead(status, { "Content-Type": "application/json" });
  res.end(JSON.stringify(obj));
}

function result(ok, err) {
  return {
    ok,
    success: ok,
    message: auth.response.message || (err ? err.message : ""),
    code: auth.response.code || "",
    status: auth.response.status || 0,
    // User info from the login response — safe to show (no password/HWID secret).
    user: auth.response.info ? {
      username: auth.response.info.username || "",
      subscription: auth.response.info.subscription || "",
      level: auth.response.info.level ?? 0,
      status: auth.response.info.status || "",
      user_expires_at: auth.response.info.user_expires_at || null,
      ip: auth.response.info.ip || "",
    } : null,
  };
}

const server = http.createServer(async (req, res) => {
  try {
    if (req.method === "GET" && (req.url === "/" || req.url === "/index.html")) {
      const html = fs.readFileSync(path.join(__dirname, "index.html"), "utf8");
      res.writeHead(200, { "Content-Type": "text/html; charset=utf-8" });
      return res.end(html);
    }

    if (req.method === "POST" && ["/api/login", "/api/register", "/api/license"].includes(req.url)) {
      let raw = "";
      for await (const chunk of req) raw += chunk;
      const body = JSON.parse(raw || "{}");
      await ensureInit();

      if (req.url === "/api/login") {
        if (!body.username || !body.password) {
          return sendJson(res, { ok: false, message: "Enter username & password", code: "missing_fields", status: 400 }, 400);
        }
        try {
          await auth.login(body.username, body.password);
          return sendJson(res, result(true));
        } catch (e) {
          return sendJson(res, result(false, e), auth.response.status >= 400 ? auth.response.status : 401);
        }
      }

      if (req.url === "/api/register") {
        if (!body.username || !body.password || !body.key) {
          return sendJson(res, { ok: false, message: "Fill username, password and license key", code: "missing_fields", status: 400 }, 400);
        }
        try {
          await auth.register(body.username, body.password, body.key);
          await auth.login(body.username, body.password); // auto-login after register
          return sendJson(res, result(true));
        } catch (e) {
          return sendJson(res, result(false, e), auth.response.status >= 400 ? auth.response.status : 400);
        }
      }

      // /api/license
      try {
        await auth.license(body.key || "");
        return sendJson(res, result(true));
      } catch (e) {
        return sendJson(res, result(false, e), auth.response.status >= 400 ? auth.response.status : 400);
      }
    }

    res.writeHead(404, { "Content-Type": "text/plain" });
    res.end("Not found");
  } catch (e) {
    sendJson(res, { ok: false, message: auth.response.message || e.message, code: auth.response.code || "" }, 500);
  }
});

const PORT = Number(process.env.PORT || 8788);
server.listen(PORT, "127.0.0.1", () => {
  console.log(`EllenAuth website example listening on http://127.0.0.1:${PORT}`);
});
