// Server-side EllenAuth helper for the API routes.
// The app secret lives only here (env vars) — the browser calls /api/*
// and never sees EllenAuth directly. Configure via ELLEN_APP_NAME,
// ELLEN_OWNER_ID, ELLEN_SECRET, ELLEN_VERSION, ELLEN_API_URL.
import { EllenAuth, type EllenAuthResponse } from "../../lib/EllenAuth.js";

export interface UserInfo {
  username: string;
  subscription: string;
  level: number;
  status: string;
  user_expires_at: string | null;
  ip: string;
}

export interface AuthResult {
  ok: boolean;
  success: boolean;
  message: string;
  code: string;
  status: number;
  user: UserInfo | null;
}

export function newClient(): EllenAuth {
  return new EllenAuth(
    process.env.ELLEN_APP_NAME || "MyApp",
    process.env.ELLEN_OWNER_ID || "your_ownerid_here",
    process.env.ELLEN_SECRET || "paste_secret_here",
    process.env.ELLEN_VERSION || "1.0",
    process.env.ELLEN_API_URL || "https://auth.ellencloud.app",
  );
}

export function toResult(auth: EllenAuth, ok: boolean, err?: unknown): AuthResult {
  const r: EllenAuthResponse = auth.response;
  const info = r.info;
  return {
    ok,
    success: ok,
    message: r.message || (err instanceof Error ? err.message : ""),
    code: r.code || "",
    status: r.status ?? 0,
    // User info from the login response — safe to show (no password/HWID secret).
    user: info
      ? {
          username: info.username ?? "",
          subscription: info.subscription ?? "",
          level: info.level ?? 0,
          status: info.status ?? "",
          user_expires_at: info.user_expires_at ?? null,
          ip: info.ip ?? "",
        }
      : null,
  };
}

export interface CredsBody {
  username?: string;
  password?: string;
  key?: string;
}
