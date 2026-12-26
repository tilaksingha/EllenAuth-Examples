// EllenAuth — C# EXE example (console app)
// Replace the credentials below with your app's from the EllenAuth dashboard.
// Build & run:  dotnet run
// On failure the real server reason is shown — auth.response.message / .code
// (e.g. "Invalid username or password" / "invalid_login").
using System;
using EllenAuthSDK;

class Program
{
    static void Main()
    {
        var auth = new EllenAuth(
            "MyApp",               // App name
            "your_ownerid_here",   // Owner ID
            "paste_secret_here",   // App secret
            "1.0",                 // App version
            "https://auth.ellencloud.app");

        try
        {
            auth.init();
            Console.WriteLine($"Init OK: {auth.response.message}");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Init failed: {auth.response.message ?? e.Message} (code={auth.response.code})");
            return;
        }

        Console.Write("Login [1], Register [2], License only [3]? ");
        string choice = Console.ReadLine()?.Trim();

        try
        {
            if (choice == "2")
            {
                Console.Write("Username: "); string user = Console.ReadLine();
                Console.Write("Password: "); string pass = Console.ReadLine();
                Console.Write("License key: "); string key = Console.ReadLine();
                auth.register(user, pass, key);
                Console.WriteLine($"Registered: {auth.response.message}");
            }
            else if (choice == "3")
            {
                Console.Write("License key: "); string key = Console.ReadLine();
                auth.license(key);
                Console.WriteLine($"License OK: {auth.response.message}");
            }
            else
            {
                Console.Write("Username: "); string user = Console.ReadLine();
                Console.Write("Password: "); string pass = Console.ReadLine();
                auth.login(user, pass);
                Console.WriteLine($"Login OK: {auth.response.message} (user={auth.user_data.username})");
            }
            Console.WriteLine("Access granted — run your protected code here.");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Failed: {auth.response.message ?? e.Message} (code={auth.response.code}, HTTP {auth.response.status})");
        }
    }
}
