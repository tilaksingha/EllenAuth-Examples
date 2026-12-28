// ============================================================================
// EllenAuth DLL sample host — consumes ../EllenAuthDll.csproj the way a real
// .NET host would: reference the library, call the wrapper's bool APIs, and
// read LastMessage/LastCode on failure. (Native hosts use the Ellen_*
// P/Invoke exports instead — see ../README.md.)
//
// Build & run:  dotnet run        (from this sample/ folder)
// ============================================================================
using System;

class Program
{
    // ---- CONFIG: replace with your app's values from the dashboard ----------
    const string AppName = "MyApp";
    const string OwnerId = "your_ownerid_here";
    const string Secret  = "paste_secret_here";
    const string Version = "1.0";
    const string ApiUrl  = "https://auth.ellencloud.app";
    // --------------------------------------------------------------------------

    static string Ask(string label)
    {
        Console.Write(label);
        return Console.ReadLine()?.Trim() ?? "";
    }

    static void Main()
    {
        if (!EllenAuthWrapper.Init(AppName, OwnerId, Secret, Version, ApiUrl))
        {
            Console.WriteLine($"Init failed: {EllenAuthWrapper.LastMessage} (code={EllenAuthWrapper.LastCode})");
            Console.WriteLine("Check the CONFIG values at the top of sample/Program.cs, then re-run.");
            return;
        }
        Console.WriteLine($"Init OK: {EllenAuthWrapper.LastMessage}");

        Console.Write("Login [1], Register [2], License only [3]? ");
        string choice = Ask("");
        bool ok;

        switch (choice)
        {
            case "2":
                ok = EllenAuthWrapper.Register(Ask("Username: "), Ask("Password: "), Ask("License key: "));
                Console.WriteLine($"{(ok ? "Registered" : "Register failed")}: {EllenAuthWrapper.LastMessage} (code={EllenAuthWrapper.LastCode})");
                break;
            case "3":
                ok = EllenAuthWrapper.Authenticate(Ask("License key: "));
                Console.WriteLine($"{(ok ? "License OK" : "License failed")}: {EllenAuthWrapper.LastMessage} (code={EllenAuthWrapper.LastCode})");
                break;
            default:
                ok = EllenAuthWrapper.Login(Ask("Username: "), Ask("Password: "));
                Console.WriteLine($"{(ok ? "Login OK" : "Login failed")}: {EllenAuthWrapper.LastMessage} (code={EllenAuthWrapper.LastCode})");
                break;
        }

        if (ok)
        {
            Console.WriteLine($"Validate: {(EllenAuthWrapper.Validate() ? "session valid" : "session INVALID")}");
            string v = EllenAuthWrapper.GetVar("test");
            Console.WriteLine($"GetVar(test) = {v ?? "(null — " + EllenAuthWrapper.LastMessage + ")"}");
            Console.WriteLine("Access granted — run your protected code here.");
        }
    }
}
