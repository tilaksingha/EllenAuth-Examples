"use client";

// EllenAuth — React (Next.js) example page.
// The browser calls ONLY this app's /api/* route handlers (server-side,
// secret stays in src/lib/ellen.ts env config). Failures show the exact
// server reason; success shows the user panel from the login response.
import { useState } from "react";
import type { FormEvent } from "react";
import type { UserInfo } from "@/lib/ellen";

type Mode = "login" | "register" | "license";

const TITLES: Record<Mode, string> = {
  login: "Sign in",
  register: "Create account",
  license: "License only",
};

export default function Home() {
  const [mode, setMode] = useState<Mode>("login");
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");
  const [key, setKey] = useState("");
  const [msg, setMsg] = useState("");
  const [msgOk, setMsgOk] = useState(false);
  const [user, setUser] = useState<UserInfo | null>(null);

  async function submit(target: Mode, e?: FormEvent) {
    e?.preventDefault();
    setMode(target);
    setMsg("");
    try {
      const r = await fetch("/api/" + target, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ username, password, key }),
      });
      const d = await r.json();
      setMsg(d.message || (d.ok ? "OK" : "Authentication failed"));
      setMsgOk(!!d.ok);
      setUser(d.ok ? d.user : null);
    } catch {
      setMsg("Connection error");
      setMsgOk(false);
      setUser(null);
    }
  }

  return (
    <div className="card">
      <h2>{TITLES[mode]}</h2>
      <form onSubmit={(e) => void submit(mode, e)}>
        {mode !== "license" && (
          <>
            <input
              value={username}
              onChange={(e) => setUsername(e.target.value)}
              placeholder="Username"
              required
            />
            <input
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              type="password"
              placeholder="Password"
              required
            />
          </>
        )}
        {mode !== "login" && (
          <input
            value={key}
            onChange={(e) => setKey(e.target.value)}
            placeholder="License key (register / license only)"
          />
        )}
        <button type="submit">{TITLES[mode]}</button>
      </form>

      <div>
        <span className="mode-link" onClick={() => setMode("login")}>Sign in</span> ·{" "}
        <span className="mode-link" onClick={() => setMode("register")}>Register</span> ·{" "}
        <span className="mode-link" onClick={() => setMode("license")}>License only</span>
      </div>

      {msg && (
        <div id="msg" className={msgOk ? "ok" : "err"}>
          {msg}
        </div>
      )}

      {user && (
        <div className="panel">
          <b>Signed in</b>
          <div>User: {user.username || username}</div>
          <div>
            Subscription: {user.subscription || "-"} · level {user.level ?? "-"} · expiry:{" "}
            {user.user_expires_at || "lifetime"}
          </div>
        </div>
      )}
    </div>
  );
}
