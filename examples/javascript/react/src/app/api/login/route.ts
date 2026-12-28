import { NextResponse } from "next/server";
import { newClient, toResult, type CredsBody } from "@/lib/ellen";

export async function POST(req: Request) {
  const body = (await req.json().catch(() => ({}))) as CredsBody;
  const username = (body.username ?? "").trim();
  const password = body.password ?? "";
  if (!username || !password) {
    return NextResponse.json(
      { ok: false, success: false, message: "Enter username & password", code: "missing_fields", status: 400, user: null },
      { status: 400 },
    );
  }

  const auth = newClient();
  try {
    await auth.init();
    await auth.login(username, password);
    return NextResponse.json(toResult(auth, true));
  } catch (err) {
    const status = auth.response.status && auth.response.status >= 400 ? auth.response.status : 401;
    return NextResponse.json(toResult(auth, false, err), { status });
  }
}
