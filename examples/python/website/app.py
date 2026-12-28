"""EllenAuth — Python localhost website example (Flask).

A tiny login/register website for a Python EXE/hosted product: the Flask
server talks to EllenAuth server-side (secret never reaches the browser),
the page talks only to this server's /api/* JSON endpoints.

Run:
    pip install -r requirements.txt
    python app.py            -> http://127.0.0.1:8788
Configure via environment (or edit the defaults below):
    ELLEN_APP_NAME, ELLEN_OWNER_ID, ELLEN_SECRET, ELLEN_VERSION, ELLEN_API_URL
"""
import os
import sys

# Vendored SDK lives in ./EllenAuth next to this file (copy of
# ../../../sdk/python/EllenAuth) so the project runs standalone.
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from flask import Flask, jsonify, redirect, request, session, url_for

from EllenAuth import EllenAuth, EllenAuthError

APP_NAME = os.environ.get("ELLEN_APP_NAME", "MyApp")
OWNER_ID = os.environ.get("ELLEN_OWNER_ID", "your_ownerid_here")
SECRET = os.environ.get("ELLEN_SECRET", "paste_secret_here")
VERSION = os.environ.get("ELLEN_VERSION", "1.0")
API_URL = os.environ.get("ELLEN_API_URL", "https://auth.ellencloud.app")

app = Flask(__name__)
app.secret_key = os.environ.get("FLASK_SECRET_KEY", "change-me-for-production")

_auth = EllenAuth(APP_NAME, OWNER_ID, SECRET, VERSION, API_URL)


def _ensure_auth():
    if not _auth.initialized:
        _auth.init()


def _reason(e):
    return (_auth.response.get("message") or "").strip() or str(e)


def _result(ok, e=None):
    return {
        "ok": ok,
        "success": ok,
        "message": _auth.response.get("message") or (str(e) if e else ""),
        "code": _auth.response.get("code") or "",
        "status": _auth.response.get("status") or 0,
    }


PAGE = """<!doctype html>
<html><head><meta charset="utf-8"><title>EllenAuth Website Example</title>
<style>body{font-family:system-ui;background:#0b0f14;color:#e6edf3;display:flex;justify-content:center;padding-top:8vh}
.card{background:#111826;border:1px solid #263244;border-radius:16px;padding:28px;width:340px}
input{width:100%;box-sizing:border-box;margin:6px 0 14px;padding:10px;border-radius:8px;border:1px solid #263244;background:#0b0f14;color:#e6edf3}
button{width:100%;padding:11px;border:0;border-radius:8px;background:#2ea043;color:#fff;font-weight:700;cursor:pointer;margin-bottom:8px}
#msg{margin-top:12px;text-align:center;font-size:.9rem}#msg.err{color:#ff7b72}#msg.ok{color:#3fb950}
a{color:#58a6ff}</style></head>
<body><div class="card">
<h2 id="title">Sign in</h2>
<form id="f">
<input id="u" placeholder="Username" required>
<input id="p" type="password" placeholder="Password" required>
<input id="k" placeholder="License key (register only)" style="display:none">
<button id="btn" type="submit">Login</button>
</form>
<div><a href="#" id="toggle">No account? Register</a></div>
<div id="msg"></div>
</div><script>
let mode = 'login';
const toggle = document.getElementById('toggle');
toggle.onclick = (e) => { e.preventDefault();
  mode = mode === 'login' ? 'register' : 'login';
  document.getElementById('title').textContent = mode === 'login' ? 'Sign in' : 'Create account';
  document.getElementById('btn').textContent = mode === 'login' ? 'Login' : 'Register';
  document.getElementById('k').style.display = mode === 'login' ? 'none' : 'block';
  toggle.textContent = mode === 'login' ? 'No account? Register' : 'Already have an account? Sign in';
};
document.getElementById('f').onsubmit = async (e) => {
  e.preventDefault();
  const body = {username: u.value, password: p.value, key: k.value};
  const msg = document.getElementById('msg');
  try {
    const r = await fetch('/api/' + mode, {method:'POST', headers:{'Content-Type':'application/json'}, body: JSON.stringify(body)});
    const d = await r.json();
    if (d.ok) { window.location.href = '/dashboard'; }
    else { msg.textContent = d.message || 'Authentication failed'; msg.className = 'err'; }
  } catch { msg.textContent = 'Connection error'; msg.className = 'err'; }
};
</script></body></html>"""


@app.route("/")
def home():
    if session.get("logged_in"):
        return redirect(url_for("dashboard"))
    return PAGE


@app.route("/api/login", methods=["POST"])
def api_login():
    data = request.get_json(silent=True) or {}
    username = (data.get("username") or "").strip()
    password = data.get("password") or ""
    if not username or not password:
        return jsonify({"ok": False, "message": "Enter username & password", "code": "missing_fields", "status": 400})
    try:
        _ensure_auth()
        _auth.login(username, password)
    except EllenAuthError as e:
        return jsonify(_result(False, e))
    session["logged_in"] = True
    session["Username"] = _auth.user_data.username
    session["subscription"] = _auth.user_data.subscription
    session["expiry"] = _auth.user_data.expires
    return jsonify(_result(True))


@app.route("/api/register", methods=["POST"])
def api_register():
    data = request.get_json(silent=True) or {}
    username = (data.get("username") or "").strip()
    password = data.get("password") or ""
    key = (data.get("key") or "").strip()
    if not username or not password or not key:
        return jsonify({"ok": False, "message": "Fill username, password and license key", "code": "missing_fields", "status": 400})
    try:
        _ensure_auth()
        _auth.register(username, password, key)
        _auth.login(username, password)  # auto-login after register
    except EllenAuthError as e:
        return jsonify(_result(False, e))
    session["logged_in"] = True
    session["Username"] = _auth.user_data.username
    session["subscription"] = _auth.user_data.subscription
    session["expiry"] = _auth.user_data.expires
    return jsonify(_result(True))


@app.route("/dashboard")
def dashboard():
    if not session.get("logged_in"):
        return redirect(url_for("home"))
    user = session.get("Username", "user")
    sub = session.get("subscription", "default")
    expiry = session.get("expiry") or "lifetime (no expiry)"
    return (f"<!doctype html><title>Dashboard</title><body style=\"font-family:system-ui\">"
            f"<h2>Welcome, {user}</h2>"
            f"<p>Authenticated with EllenAuth.</p>"
            f"<p>Subscription: {sub} &middot; expiry: {expiry}</p>"
            f"<a href=\"/logout\">Log out</a></body>")


@app.route("/logout")
def logout():
    session.clear()
    return redirect(url_for("home"))


if __name__ == "__main__":
    port = int(os.environ.get("PORT", "8788"))
    app.run(host="127.0.0.1", port=port, debug=False)
