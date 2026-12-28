/**
 * EllenAuth — JavaScript / TypeScript SDK (browser, Node, React/Next, extensions)
 * Works against the native v1 API: POST {apiUrl}/api/v1/{app}/{action}
 * with X-App-Secret + X-Owner-Id headers. No dependencies.
 *
 * Usage:
 *   const { EllenAuth } = require("./EllenAuth");
 *   const auth = new EllenAuth("myapp", "OWNER_ID", "APP_SECRET", "1.0", "https://auth.ellencloud.app");
 *   await auth.init();
 *   await auth.license("ELLEN-XXXX-XXXX-XXXX-XXXX");
 *   await auth.check();
 */
class EllenAuthError extends Error {
  constructor(message) { super(message); this.name = "EllenAuthError"; }
}

let _nodeHwid = null;

function defaultHwid() {
  try {
    if (typeof localStorage !== "undefined") {
      let id = localStorage.getItem("ellen_device_id");
      if (!id) {
        id = "web-" + Array.from(crypto.getRandomValues(new Uint8Array(8)), (b) => b.toString(16).padStart(2, "0")).join("");
        localStorage.setItem("ellen_device_id", id);
      }
      return id;
    }
  } catch { /* ignore */ }
  // Node/non-browser: one random id per process (never a shared constant,
  // which would collide every installation into one HWID). Apps that need a
  // stable per-user HWID should pass hwid explicitly (e.g. a cookie value).
  if (!_nodeHwid) {
    try {
      _nodeHwid = "node-" + Array.from(crypto.getRandomValues(new Uint8Array(8)), (b) => b.toString(16).padStart(2, "0")).join("");
    } catch {
      _nodeHwid = "node-" + Math.random().toString(16).slice(2) + Date.now().toString(16);
    }
  }
  return _nodeHwid;
}

class EllenAuth {
  constructor(name, ownerid, secret, version = "1.0", apiUrl = "https://auth.ellencloud.app") {
    this.name = name;
    this.ownerid = ownerid;
    this.secret = secret;
    this.version = version;
    this.apiUrl = String(apiUrl).replace(/\/$/, "");
    this.sessionToken = null;
    this.sessionid = null;
    this.initialized = false;
    this.response = { success: false, message: "" };
    this._hwid = defaultHwid();
  }

  getHwid() { return this._hwid; }

  async _post(action, payload = {}) {
    const res = await fetch(`${this.apiUrl}/api/v1/${encodeURIComponent(this.name)}/${action}`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        "X-App-Secret": this.secret || "",
        "X-Owner-Id": this.ownerid || "",
      },
      body: JSON.stringify(payload),
    });
    const data = await res.json().catch(() => ({}));
    if (data && typeof data === "object") data.status = res.status;
    this.response = data;
    if (!res.ok || data.success === false) {
      throw new EllenAuthError(data.message || data.detail || `Request failed (${res.status})`);
    }
    return data;
  }

  _checkInit() { if (!this.initialized) throw new EllenAuthError("Call init() first"); }

  async init() {
    const data = await this._post("init", { version: this.version, ownerid: this.ownerid, secret: this.secret });
    this.initialized = true;
    this.sessionid = data.sessionid || null;
    return true;
  }

  async license(key, hwid) {
    this._checkInit();
    const data = await this._post("license", { key, hwid: hwid || this._hwid, version: this.version, ownerid: this.ownerid });
    this.sessionToken = data.session_token || null;
    return data;
  }

  async register(username, password, key, email = "", hwid) {
    this._checkInit();
    const data = await this._post("register", { username, pass: password, key, email: email || undefined, hwid: hwid || this._hwid, ownerid: this.ownerid });
    this.sessionToken = data.session_token || null;
    return data;
  }

  async login(username, password, hwid, code = "", token = "") {
    this._checkInit();
    const data = await this._post("login", { username, pass: password, hwid: hwid || this._hwid, ownerid: this.ownerid, code: code || undefined, token: token || undefined });
    this.sessionToken = data.session_token || null;
    this.username = username;
    return data;
  }

  async loginEmail(email, password, hwid, code = "") {
    this._checkInit();
    const data = await this._post("loginemail", { email, pass: password, hwid: hwid || this._hwid, ownerid: this.ownerid, code: code || undefined });
    this.sessionToken = data.session_token || null;
    return data;
  }

  async check() {
    this._checkInit();
    if (!this.sessionToken) throw new EllenAuthError("Session invalid");
    await this._post("check", { session_token: this.sessionToken, ownerid: this.ownerid });
    return true;
  }

  async logout() {
    try { await this._post("logout", { session_token: this.sessionToken, ownerid: this.ownerid }); } catch { /* already gone */ }
    this.sessionToken = null;
    return true;
  }

  async var(varId) {
    const data = await this._post("var", { var_id: varId, session_token: this.sessionToken, ownerid: this.ownerid });
    return data.data?.value;
  }

  async setvar(name, data) {
    this._checkInit();
    await this._post("setvar", { var: name, data, session_token: this.sessionToken, ownerid: this.ownerid });
    return true;
  }

  async getvar(name) {
    this._checkInit();
    const data = await this._post("getvar", { var: name, session_token: this.sessionToken, ownerid: this.ownerid });
    return data.response ?? data.message;
  }

  async fetchStats() {
    const data = await this._post("fetchStats", { ownerid: this.ownerid, secret: this.secret });
    return data.appinfo;
  }

  async fetchOnline() {
    const data = await this._post("fetchOnline", { session_token: this.sessionToken, ownerid: this.ownerid });
    return data.users;
  }

  async upgrade(username, key) {
    await this._post("upgrade", { username, key, ownerid: this.ownerid });
    return true;
  }

  async changeUsername(newUsername) {
    await this._post("changeusername", { session_token: this.sessionToken, newUsername, ownerid: this.ownerid });
    return true;
  }

  async forgot(username, email) {
    await this._post("forgot", { username, email, ownerid: this.ownerid });
    return true;
  }

  async log(message, pcuser = "") {
    await this._post("log", { message, pcuser: pcuser || this.username || "web", session_token: this.sessionToken, ownerid: this.ownerid });
    return true;
  }

  async webhook(webid, param = "", body = "", conttype = "application/json") {
    const data = await this._post("webhook", { webid, param, body, conttype, session_token: this.sessionToken, ownerid: this.ownerid });
    return data.response;
  }

  async download(fileid) {
    const data = await this._post("file", { fileid, session_token: this.sessionToken, ownerid: this.ownerid });
    return data; // { contents (base64), size } or { url } for CDN/external files
  }

  async chatsend(message, channel = "general") {
    await this._post("chatsend", { message, channel, session_token: this.sessionToken, ownerid: this.ownerid });
    return true;
  }

  async chatget(channel = "general", limit = 50) {
    const data = await this._post("chatget", { channel, limit, session_token: this.sessionToken, ownerid: this.ownerid });
    return data.messages;
  }

  async ban(reason = "") {
    await this._post("ban", { session_token: this.sessionToken, reason, ownerid: this.ownerid });
    return true;
  }

  async enable2fa(code = "") {
    const data = await this._post("enable2fa", { session_token: this.sessionToken, code: code || undefined, ownerid: this.ownerid });
    return data;
  }

  async disable2fa(code) {
    await this._post("disable2fa", { session_token: this.sessionToken, code, ownerid: this.ownerid });
    return true;
  }

  async resetHwid() {
    await this._post("reset-hwid", { session_token: this.sessionToken, ownerid: this.ownerid });
    this.sessionToken = null;
    return true;
  }

  async changePassword(newPass) {
    await this._post("change-password", { session_token: this.sessionToken, newpass: newPass, ownerid: this.ownerid });
    return true;
  }
}

if (typeof module !== "undefined" && module.exports) {
  module.exports = { EllenAuth, EllenAuthError };
}
