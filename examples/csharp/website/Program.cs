// EllenAuth — C# website example (ASP.NET Core minimal API + static page)
// The browser talks only to this server's /api/* endpoints; this server talks
// to EllenAuth with the SDK (secret stays server-side).
// Run:  dotnet run
// Configure via appsettings/environment in production; placeholders below.
using System;
using System.Collections.Generic;
using EllenAuthSDK;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var web = builder.Build();

string AppName = Environment.GetEnvironmentVariable("ELLEN_APP_NAME") ?? "MyApp";
string OwnerId = Environment.GetEnvironmentVariable("ELLEN_OWNER_ID") ?? "your_ownerid_here";
string Secret = Environment.GetEnvironmentVariable("ELLEN_SECRET") ?? "paste_secret_here";
string Version = Environment.GetEnvironmentVariable("ELLEN_VERSION") ?? "1.0";
string ApiUrl = Environment.GetEnvironmentVariable("ELLEN_API_URL") ?? "https://auth.ellencloud.app";

EllenAuth NewClient() => new EllenAuth(AppName, OwnerId, Secret, Version, ApiUrl);

object Result(bool ok, EllenAuth auth, Exception ex = null) => new Dictionary<string, object>
{
    ["ok"] = ok,
    ["success"] = ok,
    ["message"] = auth.response?.message ?? ex?.Message ?? "",
    ["code"] = auth.response?.code ?? "",
    ["status"] = auth.response?.status ?? 0,
    // User info from the login response — safe to show (no password/HWID secret).
    ["user"] = new Dictionary<string, object>
    {
        ["username"] = auth.user_data?.username ?? "",
        ["ip"] = auth.user_data?.ip ?? "",
        ["subscriptions"] = (auth.user_data?.subscriptions ?? new System.Collections.Generic.List<EllenAuth.SubscriptionInfo>())
            .ConvertAll(s => new Dictionary<string, object> { ["subscription"] = s.subscription, ["expiry"] = s.expiry }),
    },
};

web.MapPost("/api/login", async (HttpRequest req) =>
{
    var body = await req.ReadFromJsonAsync<Dictionary<string, string>>();
    string user = (body != null && body.TryGetValue("username", out var u) ? u : "")?.Trim() ?? "";
    string pass = body != null && body.TryGetValue("password", out var p) ? p : "";
    if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        return Results.BadRequest(new Dictionary<string, object> { ["ok"] = false, ["success"] = false, ["message"] = "Enter username & password", ["code"] = "missing_fields", ["status"] = 400 });

    var auth = NewClient();
    try
    {
        auth.init();
        auth.login(user, pass);
        return Results.Ok(Result(true, auth));
    }
    catch (Exception e)
    {
        int status = auth.response?.status ?? 401;
        return Results.Json(Result(false, auth, e), statusCode: status >= 400 ? status : 401);
    }
});

web.MapPost("/api/register", async (HttpRequest req) =>
{
    var body = await req.ReadFromJsonAsync<Dictionary<string, string>>();
    string user = (body != null && body.TryGetValue("username", out var u) ? u : "")?.Trim() ?? "";
    string pass = body != null && body.TryGetValue("password", out var p) ? p : "";
    string key = (body != null && body.TryGetValue("key", out var k) ? k : "")?.Trim() ?? "";
    if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(key))
        return Results.BadRequest(new Dictionary<string, object> { ["ok"] = false, ["success"] = false, ["message"] = "Fill username, password and license key", ["code"] = "missing_fields", ["status"] = 400 });

    var auth = NewClient();
    try
    {
        auth.init();
        auth.register(user, pass, key);
        auth.login(user, pass); // auto-login after register
        return Results.Ok(Result(true, auth));
    }
    catch (Exception e)
    {
        int status = auth.response?.status ?? 400;
        return Results.Json(Result(false, auth, e), statusCode: status >= 400 ? status : 400);
    }
});

web.UseDefaultFiles();
web.UseStaticFiles();
web.Run();
