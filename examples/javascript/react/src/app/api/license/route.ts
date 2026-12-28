import { NextResponse } from "next/server";
import { newClient, toResult, type CredsBody } from "@/lib/ellen";

export async function POST(req: Request) {
  const body = (await req.json().catch(() => ({}))) as CredsBody;
  const key = (body.key ?? "").trim();
  if (!key) {
    return NextResponse.json(
      { ok: false, success: false, message: "Enter a license key", code: "missing_fields", status: 400, user: null },
      { status: 400 },
    );
  }

  const auth = newClient();
  try {
    await auth.init();
    await auth.license(key);
    return NextResponse.json(toResult(auth, true));
  } catch (err) {
    const status = auth.response.status && auth.response.status >= 400 ? auth.response.status : 400;
    return NextResponse.json(toResult(auth, false, err), { status });
  }
}
