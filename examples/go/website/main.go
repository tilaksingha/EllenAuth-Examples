// EllenAuth — Go website example (stdlib net/http server, zero dependencies).
//
// The browser page never sees your app secret: it talks to this server's
// /api/* endpoints, and this server talks to EllenAuth with the SDK.
// A fresh SDK client is created per request (clients hold session state),
// and a successful login stores the user info server-side under a random
// session id cookie for the /dashboard page.
//
// Run:  go run .          -> http://127.0.0.1:8788
// Configure via environment: ELLEN_APP_NAME, ELLEN_OWNER_ID, ELLEN_SECRET,
// ELLEN_VERSION, ELLEN_API_URL (defaults below are placeholders).
package main

import (
	"crypto/rand"
	"encoding/hex"
	"encoding/json"
	"fmt"
	"html"
	"log"
	"net/http"
	"os"
	"strings"
	"sync"

	ellenauth "ellen-auth-sdk"
)

var (
	appName = envOr("ELLEN_APP_NAME", "MyApp")
	ownerID = envOr("ELLEN_OWNER_ID", "your_ownerid_here")
	secret  = envOr("ELLEN_SECRET", "paste_secret_here")
	version = envOr("ELLEN_VERSION", "1.0")
	apiURL  = envOr("ELLEN_API_URL", "https://auth.ellencloud.app")
)

// Demo-grade server-side sessions: session id -> display info from login.
var (
	mu       sync.Mutex
	sessions = map[string]map[string]any{}
)

func envOr(k, d string) string {
	if v := strings.TrimSpace(os.Getenv(k)); v != "" {
		return v
	}
	return d
}

func newClient() *ellenauth.Client {
	return ellenauth.New(appName, ownerID, secret, version, apiURL)
}

func writeJSON(w http.ResponseWriter, status int, v any) {
	w.Header().Set("Content-Type", "application/json")
	w.WriteHeader(status)
	_ = json.NewEncoder(w).Encode(v)
}

// result mirrors the other website examples: {ok, success, message, code, user}.
func result(ok bool, resp map[string]any, err error) map[string]any {
	out := map[string]any{"ok": ok, "success": ok, "message": "", "code": "", "user": nil}
	if resp != nil {
		if m, ok := resp["message"].(string); ok {
			out["message"] = m
		}
		if c, ok := resp["code"].(string); ok {
			out["code"] = c
		}
		if info, ok := resp["info"].(map[string]any); ok {
			out["user"] = map[string]any{
				"username":       info["username"],
				"subscription":   info["subscription"],
				"level":          info["level"],
				"status":         info["status"],
				"user_expires_at": info["user_expires_at"],
				"ip":             info["ip"],
			}
		}
	}
	if out["message"] == "" && err != nil {
		out["message"] = err.Error()
	}
	return out
}

type creds struct {
	Username string `json:"username"`
	Password string `json:"password"`
	Key      string `json:"key"`
}

func startSession(w http.ResponseWriter, resp map[string]any) {
	if resp == nil {
		return
	}
	info, ok := resp["info"].(map[string]any)
	if !ok {
		return
	}
	b := make([]byte, 16)
	_, _ = rand.Read(b)
	id := hex.EncodeToString(b)
	mu.Lock()
	sessions[id] = info
	mu.Unlock()
	http.SetCookie(w, &http.Cookie{Name: "ellen_session", Value: id, Path: "/", HttpOnly: true})
}

func sessionInfo(r *http.Request) map[string]any {
	c, err := r.Cookie("ellen_session")
	if err != nil {
		return nil
	}
	mu.Lock()
	defer mu.Unlock()
	return sessions[c.Value]
}

func handleAuth(mode string) http.HandlerFunc {
	return func(w http.ResponseWriter, r *http.Request) {
		if r.Method != http.MethodPost {
			writeJSON(w, http.StatusMethodNotAllowed, map[string]any{"ok": false, "message": "POST only"})
			return
		}
		var body creds
		_ = json.NewDecoder(r.Body).Decode(&body)
		body.Username = strings.TrimSpace(body.Username)
		body.Key = strings.TrimSpace(body.Key)

		auth := newClient()
		if err := auth.Init(); err != nil {
			writeJSON(w, http.StatusBadGateway, result(false, nil, err))
			return
		}

		var resp map[string]any
		var err error
		switch mode {
		case "login":
			if body.Username == "" || body.Password == "" {
				writeJSON(w, http.StatusBadRequest, map[string]any{"ok": false, "success": false, "message": "Enter username & password", "code": "missing_fields"})
				return
			}
			resp, err = auth.Login(body.Username, body.Password)
		case "register":
			if body.Username == "" || body.Password == "" || body.Key == "" {
				writeJSON(w, http.StatusBadRequest, map[string]any{"ok": false, "success": false, "message": "Fill username, password and license key", "code": "missing_fields"})
				return
			}
			resp, err = auth.Register(body.Username, body.Password, body.Key)
			if err == nil {
				resp, err = auth.Login(body.Username, body.Password) // auto-login after register
			}
		case "license":
			resp, err = auth.License(body.Key)
		}
		if err != nil {
			writeJSON(w, http.StatusUnauthorized, result(false, resp, err))
			return
		}
		startSession(w, resp)
		writeJSON(w, http.StatusOK, result(true, resp, nil))
	}
}

const page = `<!doctype html>
<html lang="en"><head><meta charset="utf-8"><title>EllenAuth — Website Example</title>
<style>body{font-family:system-ui;background:#0b0f14;color:#e6edf3;display:flex;justify-content:center;padding-top:8vh}
.card{background:#111826;border:1px solid #263244;border-radius:16px;padding:28px;width:340px}
input{width:100%;box-sizing:border-box;margin:6px 0 14px;padding:10px;border-radius:8px;border:1px solid #263244;background:#0b0f14;color:#e6edf3}
button{width:100%;padding:11px;border:0;border-radius:8px;background:#2ea043;color:#fff;font-weight:700;cursor:pointer;margin-bottom:8px}
#msg{margin-top:12px;text-align:center;font-size:.9rem}#msg.err{color:#ff7b72}#msg.ok{color:#3fb950}a{color:#58a6ff}</style></head>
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
<div id="panel" style="display:none;margin-top:16px;border:1px solid #263244;border-radius:10px;padding:12px">
<b>Signed in</b><div id="who"></div><div id="subs"></div>
</div></div>
<script>
let mode = 'login';
const toggle = document.getElementById('toggle');
toggle.onclick = (e) => { e.preventDefault();
  mode = mode === 'login' ? 'register' : 'login';
  document.getElementById('title').textContent = mode === 'login' ? 'Sign in' : 'Create account';
  document.getElementById('btn').textContent = mode === 'login' ? 'Login' : 'Register';
  document.getElementById('k').style.display = mode === 'login' ? 'none' : 'block';
  toggle.textContent = mode === 'login' ? 'No account? Register' : 'Already have an account? Sign in';
};
document.getElementById('f').onsubmit = async (e) => { e.preventDefault();
  const msg = document.getElementById('msg');
  try {
    const r = await fetch('/api/' + mode, {method:'POST', headers:{'Content-Type':'application/json'},
      body: JSON.stringify({username: u.value, password: p.value, key: k.value})});
    const d = await r.json();
    if (d.ok) {
      msg.textContent = d.message || 'OK'; msg.className = 'ok';
      document.getElementById('panel').style.display = 'block';
      document.getElementById('who').textContent = 'User: ' + ((d.user && d.user.username) || u.value);
      const s = d.user || {};
      document.getElementById('subs').textContent = 'Subscription: ' + (s.subscription || '-') +
        ' · level ' + (s.level ?? '-') + ' · expiry: ' + (s.user_expires_at || 'lifetime');
      setTimeout(() => { window.location.href = '/dashboard'; }, 600);
    } else { msg.textContent = d.message || 'Authentication failed'; msg.className = 'err'; }
  } catch { msg.textContent = 'Connection error'; msg.className = 'err'; }
};
</script></body></html>`

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("/", func(w http.ResponseWriter, r *http.Request) {
		if r.URL.Path != "/" {
			http.NotFound(w, r)
			return
		}
		if sessionInfo(r) != nil {
			http.Redirect(w, r, "/dashboard", http.StatusSeeOther)
			return
		}
		w.Header().Set("Content-Type", "text/html; charset=utf-8")
		_, _ = w.Write([]byte(page))
	})
	mux.HandleFunc("/api/login", handleAuth("login"))
	mux.HandleFunc("/api/register", handleAuth("register"))
	mux.HandleFunc("/api/license", handleAuth("license"))
	mux.HandleFunc("/dashboard", func(w http.ResponseWriter, r *http.Request) {
		info := sessionInfo(r)
		if info == nil {
			http.Redirect(w, r, "/", http.StatusSeeOther)
			return
		}
		user, _ := info["username"].(string)
		sub, _ := info["subscription"].(string)
		exp, _ := info["user_expires_at"].(string)
		if exp == "" {
			exp = "lifetime (no expiry)"
		}
		w.Header().Set("Content-Type", "text/html; charset=utf-8")
		fmt.Fprintf(w, "<!doctype html><title>Dashboard</title><body style=\"font-family:system-ui\">"+
			"<h2>Welcome, %s</h2><p>Authenticated with EllenAuth.</p>"+
			"<p>Subscription: %s &middot; expiry: %s</p>"+
			"<a href=\"/logout\">Log out</a></body>",
			html.EscapeString(user), html.EscapeString(sub), html.EscapeString(exp))
	})
	mux.HandleFunc("/logout", func(w http.ResponseWriter, r *http.Request) {
		if c, err := r.Cookie("ellen_session"); err == nil {
			mu.Lock()
			delete(sessions, c.Value)
			mu.Unlock()
		}
		http.SetCookie(w, &http.Cookie{Name: "ellen_session", Value: "", Path: "/", MaxAge: -1})
		http.Redirect(w, r, "/", http.StatusSeeOther)
	})

	port := os.Getenv("PORT")
	if port == "" {
		port = "8788"
	}
	log.Printf("EllenAuth Go website example listening on http://127.0.0.1:%s", port)
	log.Fatal(http.ListenAndServe("127.0.0.1:"+port, mux))
}
