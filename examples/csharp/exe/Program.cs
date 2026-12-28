// ============================================================================
// EllenAuth — C# EXE example (full console project)
// ----------------------------------------------------------------------------
// A complete, buildable console app: init -> login / register / license ->
// user panel -> session check -> variables -> upgrade -> log -> logout.
// The SDK is vendored in EllenAuth.cs next to this file (a copy of
// ../../../sdk/csharp/EllenAuth.cs) so the project builds standalone.
//
// Build & run:  dotnet run
// On failure the real server reason is shown — auth.response.message / .code
// (e.g. "Invalid username or password" / "invalid_login", "HWID mismatch").
// ============================================================================
using System;
using System.Threading.Tasks;
using EllenAuthSDK;

class Program
{
    // ---- CONFIG: replace with your app's values from the dashboard ----------
    const string AppName = "MyApp";
    const string OwnerId = "your_ownerid_here";
    const string Secret  = "paste_secret_here";
    const string Version = "1.0";
    const string ApiUrl  = "https://auth.ellencloud.app";
    // --------------------------------------------------------------------------

    static EllenAuth auth;
    static string hwid;
    static bool loggedIn;

    static string Ask(string label)
    {
        Console.Write(label);
        return Console.ReadLine()?.Trim() ?? "";
    }

    static void Report(string action, Exception e = null)
    {
        if (e == null)
            Console.WriteLine($"{action} OK: {auth.response.message}");
        else
            Console.WriteLine($"{action} failed: {auth.response.message ?? e.Message} (code={auth.response.code}, HTTP {auth.response.status})");
    }

    static void ShowUserPanel()
    {
        Console.WriteLine("\n--- User panel ------------------------------------------------");
        Console.WriteLine($"Username     : {auth.user_data.username}");
        Console.WriteLine($"IP (at login): {auth.user_data.ip}");
        Console.WriteLine($"HWID         : {hwid}");
        foreach (var s in auth.user_data.subscriptions)
            Console.WriteLine($"Subscription : {s.subscription} (expiry={s.expiry}, timeleft={s.timeleft})");
        Console.WriteLine("----------------------------------------------------------------\n");
    }

    static async Task Main()
    {
        hwid = EllenAuth.GetHWID();
        auth = new EllenAuth(AppName, OwnerId, Secret, Version, ApiUrl);

        try
        {
            await auth.Init();
            Report("Init");
        }
        catch (Exception e)
        {
            Report("Init", e);
            Console.WriteLine("Check the CONFIG values at the top of Program.cs, then re-run.");
            return;
        }

        while (true)
        {
            Console.WriteLine((loggedIn ? "(logged in) " : "(not logged in) ") +
                "[1] Login  [2] Register  [3] License only  [4] Check session  [5] My info  " +
                "[6] Variables  [7] Upgrade  [8] Log event  [9] Forgot password  [10] Online users  [11] Logout  [0] Exit");
            string choice = Ask("Choice: ");

            try
            {
                switch (choice)
                {
                    case "1":
                        await auth.Login(Ask("Username: "), Ask("Password: "), hwid);
                        loggedIn = true; Report("Login"); ShowUserPanel();
                        break;
                    case "2":
                        await auth.Register(Ask("Username: "), Ask("Password: "), Ask("License key: "), hwid);
                        loggedIn = true; Report("Register"); ShowUserPanel();
                        break;
                    case "3":
                        await auth.License(Ask("License key: "), hwid);
                        loggedIn = true; Report("License"); ShowUserPanel();
                        break;
                    case "4":
                        if (await auth.Validate()) Console.WriteLine("Session valid (check OK).\n");
                        else { loggedIn = false; Console.WriteLine($"Session invalid: {auth.response.message}\n"); }
                        break;
                    case "5":
                        if (loggedIn) ShowUserPanel();
                        else Console.WriteLine("(log in first — user info arrives with the login response)\n");
                        break;
                    case "6":
                        string mode = Ask("Get [1] or Set [2]? ");
                        string name = Ask("Variable name [settings]: ");
                        if (string.IsNullOrEmpty(name)) name = "settings";
                        if (mode == "2") { await auth.setvar(name, Ask("Value: ")); Report($"setvar {name}"); }
                        else Console.WriteLine($"{name} = {await auth.getvar(name)}\n");
                        break;
                    case "7":
                        await auth.upgrade(Ask("Username: "), Ask("New license key: "));
                        Report("Upgrade");
                        Console.WriteLine("(log in again to see the new subscription/expiry)\n");
                        break;
                    case "8":
                        await auth.log(Ask("Log message: "));
                        Report("Log");
                        break;
                    case "9":
                        await auth.forgot(Ask("Username: "), Ask("Email: "));
                        Report("Forgot password (check your inbox)");
                        break;
                    case "10":
                        var online = await auth.fetchOnline();
                        Console.WriteLine($"Online users: {online.Count}");
                        foreach (var u in online) Console.WriteLine($"  credential={u.credential} hwid={u.hwid} ip={u.ip}");
                        Console.WriteLine();
                        break;
                    case "11":
                        await auth.logout();
                        loggedIn = false; Report("Logout");
                        break;
                    case "0": return;
                    case "": break;
                    default: Console.WriteLine("Unknown choice.\n"); break;
                }
            }
            catch (Exception e)
            {
                Report("Action", e);
                Console.WriteLine();
            }
        }
    }
}
