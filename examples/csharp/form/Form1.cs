// ============================================================================
// EllenAuth — C# Form (WinForms GUI) example
// ----------------------------------------------------------------------------
// A complete, buildable Windows Forms login app: init -> login / register /
// license -> user panel -> session check -> per-user variables -> logout.
// UI is built in code (no Designer/resx needed) so the whole example is two
// files; the SDK is vendored in EllenAuth.cs next to this file.
//
// Open EllenAuthForm.sln in Visual Studio 2022 and press F5 (or: dotnet run).
// On failure the real server reason is shown — auth.response.message / .code.
// ============================================================================
using System;
using System.Drawing;
using System.Windows.Forms;
using EllenAuthSDK;

namespace EllenAuthForm
{
    public class Form1 : Form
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

        private readonly TextBox txtUser = new TextBox();
        private readonly TextBox txtPass = new TextBox();
        private readonly TextBox txtKey  = new TextBox();
        private readonly TextBox txtVarName = new TextBox { Text = "settings" };
        private readonly TextBox txtVarValue = new TextBox();
        private readonly Label lblStatus = new Label();
        private readonly Label lblPanel  = new Label();

        public Form1()
        {
            Text = "EllenAuth — Login (WinForms example)";
            ClientSize = new Size(460, 620);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            hwid = EllenAuth.GetHWID();
            auth = new EllenAuth(AppName, OwnerId, Secret, Version, ApiUrl);

            BuildUi();
            _ = InitAsync();
        }

        // ------------------------------------------------------------------ UI
        private TextBox Txt(int x, int y, int w, string placeholder, bool password = false)
        {
            var t = new TextBox { Location = new Point(x, y), Width = w, PlaceholderText = placeholder };
            if (password) t.PasswordChar = '●';
            Controls.Add(t);
            return t;
        }

        private Button Btn(int x, int y, int w, string text, EventHandler onClick)
        {
            var b = new Button { Location = new Point(x, y), Width = w, Height = 32, Text = text };
            b.Click += onClick;
            Controls.Add(b);
            return b;
        }

        private Label Lbl(int x, int y, string text)
        {
            var l = new Label { Location = new Point(x, y), AutoSize = true, Text = text };
            Controls.Add(l);
            return l;
        }

        private void BuildUi()
        {
            var title = new Label { Location = new Point(20, 16), AutoSize = true, Font = new Font(Font.FontFamily, 14, FontStyle.Bold), Text = "EllenAuth Login" };
            Controls.Add(title);
            Lbl(20, 52, "HWID (this machine): " + hwid);

            Lbl(20, 86, "Username");
            txtUser.Location = new Point(20, 108); txtUser.Width = 420; Controls.Add(txtUser);
            Lbl(20, 140, "Password");
            txtPass.Location = new Point(20, 162); txtPass.Width = 420; txtPass.PasswordChar = '●'; Controls.Add(txtPass);
            Lbl(20, 194, "License key (register / license-only)");
            txtKey.Location = new Point(20, 216); txtKey.Width = 420; Controls.Add(txtKey);

            Btn(20, 256, 200, "Login", async (s, e) => await OnLogin());
            Btn(240, 256, 200, "Register", async (s, e) => await OnRegister());
            Btn(20, 296, 200, "License only", async (s, e) => await OnLicense());
            Btn(240, 296, 200, "Check session", async (s, e) => await OnCheck());

            lblStatus.Location = new Point(20, 344); lblStatus.Size = new Size(420, 44);
            lblStatus.AutoSize = false; lblStatus.Text = "Initializing…";
            Controls.Add(lblStatus);

            lblPanel.Location = new Point(20, 396); lblPanel.Size = new Size(420, 84);
            lblPanel.AutoSize = false; lblPanel.BorderStyle = BorderStyle.FixedSingle;
            lblPanel.Text = "Not logged in.";
            Controls.Add(lblPanel);

            Lbl(20, 496, "Per-user variable (name / value)");
            txtVarName.Location = new Point(20, 518); txtVarName.Width = 170; Controls.Add(txtVarName);
            txtVarValue.Location = new Point(200, 518); txtVarValue.Width = 140; Controls.Add(txtVarValue);
            Btn(350, 516, 90, "Get / Set", async (s, e) => await OnVar());

            Btn(20, 560, 420, "Logout", async (s, e) => await OnLogout());
        }

        // -------------------------------------------------------------- logic
        private void SetStatus(string msg, bool ok)
        {
            lblStatus.Text = msg;
            lblStatus.ForeColor = ok ? Color.FromArgb(0x2e, 0xa0, 0x43) : Color.Firebrick;
        }

        private void Fail(Exception e) =>
            SetStatus($"Failed: {auth.response.message ?? e.Message} (code={auth.response.code}, HTTP {auth.response.status})", false);

        private void ShowPanel()
        {
            var lines = new System.Text.StringBuilder();
            lines.AppendLine($"User: {auth.user_data.username}");
            lines.AppendLine($"IP: {auth.user_data.ip}");
            foreach (var s in auth.user_data.subscriptions)
                lines.AppendLine($"Subscription: {s.subscription} · expiry: {s.expiry} · timeleft: {s.timeleft}s");
            lblPanel.Text = lines.ToString().TrimEnd();
        }

        private async System.Threading.Tasks.Task InitAsync()
        {
            try { await auth.Init(); SetStatus("Init OK: " + auth.response.message, true); }
            catch (Exception e) { Fail(e); }
        }

        private async System.Threading.Tasks.Task OnLogin()
        {
            try
            {
                await auth.Login(txtUser.Text.Trim(), txtPass.Text, hwid);
                loggedIn = true;
                SetStatus("Login OK: " + auth.response.message, true);
                ShowPanel();
            }
            catch (Exception e) { Fail(e); }
        }

        private async System.Threading.Tasks.Task OnRegister()
        {
            try
            {
                await auth.Register(txtUser.Text.Trim(), txtPass.Text, txtKey.Text.Trim(), hwid);
                loggedIn = true;
                SetStatus("Register OK: " + auth.response.message, true);
                ShowPanel();
            }
            catch (Exception e) { Fail(e); }
        }

        private async System.Threading.Tasks.Task OnLicense()
        {
            try
            {
                await auth.License(txtKey.Text.Trim(), hwid);
                loggedIn = true;
                SetStatus("License OK: " + auth.response.message, true);
                ShowPanel();
            }
            catch (Exception e) { Fail(e); }
        }

        private async System.Threading.Tasks.Task OnCheck()
        {
            try
            {
                bool ok = await auth.Validate();
                loggedIn = ok;
                SetStatus(ok ? "Session valid." : "Session invalid: " + auth.response.message, ok);
            }
            catch (Exception e) { Fail(e); }
        }

        private async System.Threading.Tasks.Task OnVar()
        {
            if (!loggedIn) { SetStatus("Log in first (variables are per-user).", false); return; }
            try
            {
                string name = string.IsNullOrWhiteSpace(txtVarName.Text) ? "settings" : txtVarName.Text.Trim();
                if (!string.IsNullOrEmpty(txtVarValue.Text))
                {
                    await auth.setvar(name, txtVarValue.Text);
                    SetStatus($"setvar {name} OK.", true);
                }
                else
                {
                    string v = await auth.getvar(name);
                    SetStatus($"{name} = {v}", true);
                }
            }
            catch (Exception e) { Fail(e); }
        }

        private async System.Threading.Tasks.Task OnLogout()
        {
            try { await auth.logout(); }
            catch { /* already gone server-side */ }
            loggedIn = false;
            lblPanel.Text = "Not logged in.";
            SetStatus("Logged out.", true);
        }
    }
}
