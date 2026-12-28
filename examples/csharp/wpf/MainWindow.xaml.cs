// ============================================================================
// EllenAuth — C# WPF example (GUI app)
// ----------------------------------------------------------------------------
// A complete, buildable WPF login window: init -> login / register /
// license -> user panel -> session check -> per-user variables -> logout.
// Full login-window flow. The SDK is vendored in EllenAuth.cs
// next to this file (copy of ../../../sdk/csharp/EllenAuth.cs).
//
// Open EllenAuthWpf.sln in Visual Studio 2022 and press F5 (or: dotnet run).
// On failure the real server reason is shown — auth.response.message / .code.
// ============================================================================
using System;
using System.Text;
using System.Windows;
using System.Windows.Media;
using EllenAuthSDK;

namespace EllenAuthWpf
{
    public partial class MainWindow : Window
    {
        // ---- CONFIG: replace with your app's values from the dashboard ----------
        const string AppName = "MyApp";
        const string OwnerId = "your_ownerid_here";
        const string Secret  = "paste_secret_here";
        const string Version = "1.0";
        const string ApiUrl  = "https://auth.ellencloud.app";
        // --------------------------------------------------------------------------

        private readonly EllenAuth auth;
        private readonly string hwid;
        private bool loggedIn;

        public MainWindow()
        {
            InitializeComponent();
            hwid = EllenAuth.GetHWID();
            HwidTextBlock.Text = "HWID (this machine): " + hwid;
            auth = new EllenAuth(AppName, OwnerId, Secret, Version, ApiUrl);
            _ = InitAsync();
        }

        private void SetStatus(string msg, bool ok)
        {
            StatusTextBlock.Text = msg;
            StatusTextBlock.Foreground = ok
                ? new SolidColorBrush(Color.FromRgb(0x2e, 0xa0, 0x43))
                : Brushes.Firebrick;
        }

        private void Fail(Exception e) =>
            SetStatus($"Failed: {auth.response.message ?? e.Message} (code={auth.response.code}, HTTP {auth.response.status})", false);

        private void ShowPanel()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"User: {auth.user_data.username}");
            sb.AppendLine($"IP: {auth.user_data.ip}");
            foreach (var s in auth.user_data.subscriptions)
                sb.AppendLine($"Subscription: {s.subscription} · expiry: {s.expiry} · timeleft: {s.timeleft}s");
            PanelTextBlock.Text = sb.ToString().TrimEnd();
        }

        private async System.Threading.Tasks.Task InitAsync()
        {
            if (AppName == "MyApp" || OwnerId == "your_ownerid_here" || Secret == "paste_secret_here")
            {
                SetStatus("Placeholder credentials — set AppName / OwnerId / Secret / Version in the CONFIG block (top of MainWindow.xaml.cs) from your EllenCloud dashboard Application, then rebuild (F5).", false);
                return;
            }
            try { await auth.Init(); SetStatus("Init OK: " + auth.response.message, true); }
            catch (Exception e) { Fail(e); }
        }

        private async void OnLogin(object sender, RoutedEventArgs e)
        {
            try
            {
                await auth.Login(UsernameTextBox.Text.Trim(), PasswordBox.Password, hwid);
                loggedIn = true;
                SetStatus("Login OK: " + auth.response.message, true);
                ShowPanel();
            }
            catch (Exception ex) { Fail(ex); }
        }

        private async void OnRegister(object sender, RoutedEventArgs e)
        {
            try
            {
                await auth.Register(UsernameTextBox.Text.Trim(), PasswordBox.Password, KeyTextBox.Text.Trim(), hwid);
                loggedIn = true;
                SetStatus("Register OK: " + auth.response.message, true);
                ShowPanel();
            }
            catch (Exception ex) { Fail(ex); }
        }

        private async void OnLicense(object sender, RoutedEventArgs e)
        {
            try
            {
                await auth.License(KeyTextBox.Text.Trim(), hwid);
                loggedIn = true;
                SetStatus("License OK: " + auth.response.message, true);
                ShowPanel();
            }
            catch (Exception ex) { Fail(ex); }
        }

        private async void OnCheck(object sender, RoutedEventArgs e)
        {
            try
            {
                bool ok = await auth.Validate();
                loggedIn = ok;
                SetStatus(ok ? "Session valid." : "Session invalid: " + auth.response.message, ok);
            }
            catch (Exception ex) { Fail(ex); }
        }

        private async void OnVar(object sender, RoutedEventArgs e)
        {
            if (!loggedIn) { SetStatus("Log in first (variables are per-user).", false); return; }
            try
            {
                string name = string.IsNullOrWhiteSpace(VarNameTextBox.Text) ? "settings" : VarNameTextBox.Text.Trim();
                if (!string.IsNullOrEmpty(VarValueTextBox.Text))
                {
                    await auth.setvar(name, VarValueTextBox.Text);
                    SetStatus($"setvar {name} OK.", true);
                }
                else
                {
                    string v = await auth.getvar(name);
                    SetStatus($"{name} = {v}", true);
                }
            }
            catch (Exception ex) { Fail(ex); }
        }

        private async void OnLogout(object sender, RoutedEventArgs e)
        {
            try { await auth.logout(); } catch { /* already gone server-side */ }
            loggedIn = false;
            PanelTextBlock.Text = "Not logged in.";
            SetStatus("Logged out.", true);
        }
    }
}
