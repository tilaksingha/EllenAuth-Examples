// ============================================================================
// EllenAuth — C# Form (WinForms GUI) example
// ----------------------------------------------------------------------------
// A complete, buildable Windows Forms login app: init -> login / register /
// license -> user panel -> session check -> per-user variables -> logout.
// The layout lives in Form1.Designer.cs (open the form in the VS designer to
// see/edit it); this file holds only the auth logic. The SDK is vendored in
// EllenAuth.cs next to these files.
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
    public partial class Form1 : Form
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

        public Form1()
        {
            InitializeComponent();

            hwid = EllenAuth.GetHWID();
            lblHwid.Text = "HWID (this machine): " + hwid;
            auth = new EllenAuth(AppName, OwnerId, Secret, Version, ApiUrl);

            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;
            btnLicense.Click += BtnLicense_Click;
            btnCheck.Click += BtnCheck_Click;
            btnVar.Click += BtnVar_Click;
            btnLogout.Click += BtnLogout_Click;

            _ = InitAsync();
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
            if (AppName == "MyApp" || OwnerId == "your_ownerid_here" || Secret == "paste_secret_here")
            {
                SetStatus("Placeholder credentials — set AppName / OwnerId / Secret / Version in the CONFIG block (top of Form1.cs) from your EllenCloud dashboard Application, then rebuild (F5).", false);
                return;
            }
            try { await auth.Init(); SetStatus("Init OK: " + auth.response.message, true); }
            catch (Exception e) { Fail(e); }
        }

        private void BtnLogin_Click(object sender, EventArgs e) { _ = OnLoginAsync(); }
        private void BtnRegister_Click(object sender, EventArgs e) { _ = OnRegisterAsync(); }
        private void BtnLicense_Click(object sender, EventArgs e) { _ = OnLicenseAsync(); }
        private void BtnCheck_Click(object sender, EventArgs e) { _ = OnCheckAsync(); }
        private void BtnVar_Click(object sender, EventArgs e) { _ = OnVarAsync(); }
        private void BtnLogout_Click(object sender, EventArgs e) { _ = OnLogoutAsync(); }

        private async System.Threading.Tasks.Task OnLoginAsync()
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

        private async System.Threading.Tasks.Task OnRegisterAsync()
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

        private async System.Threading.Tasks.Task OnLicenseAsync()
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

        private async System.Threading.Tasks.Task OnCheckAsync()
        {
            try
            {
                bool ok = await auth.Validate();
                loggedIn = ok;
                SetStatus(ok ? "Session valid." : "Session invalid: " + auth.response.message, ok);
            }
            catch (Exception e) { Fail(e); }
        }

        private async System.Threading.Tasks.Task OnVarAsync()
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

        private async System.Threading.Tasks.Task OnLogoutAsync()
        {
            try { await auth.logout(); }
            catch { /* already gone server-side */ }
            loggedIn = false;
            lblPanel.Text = "Not logged in.";
            SetStatus("Logged out.", true);
        }
    }
}
