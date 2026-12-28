' ============================================================================
' EllenAuth — VB.NET Form (WinForms GUI) example
' ----------------------------------------------------------------------------
' A complete, buildable Visual Basic WinForms login app: init -> login /
' register / license -> user panel -> session check -> per-user variables ->
' logout. Mirrors KeyAuth's VB example (a Form GUI over a vendored library —
' here lib/EllenAuthLib.csproj, the C# SDK compiled as a .NET library that
' VB references like any other assembly).
'
' Open EllenAuthVbForm.sln in Visual Studio 2022 and press F5 (or: dotnet run).
' On failure the real server reason is shown — auth.response.Message / .Code
' (VB property access is case-insensitive; the SDK exposes message/code/status).
' ============================================================================
Imports System.Drawing
Imports System.Text
Imports EllenAuthSDK

Public Class Form1
    Inherits System.Windows.Forms.Form

    ' ---- CONFIG: replace with your app's values from the dashboard ----------
    Private Const AppName As String = "MyApp"
    Private Const OwnerId As String = "your_ownerid_here"
    Private Const Secret As String = "paste_secret_here"
    Private Const Version As String = "1.0"
    Private Const ApiUrl As String = "https://auth.ellencloud.app"
    ' --------------------------------------------------------------------------

    Private ReadOnly auth As EllenAuth
    Private ReadOnly hwid As String
    Private loggedIn As Boolean

    Private ReadOnly txtUser As New TextBox()
    Private ReadOnly txtPass As New TextBox()
    Private ReadOnly txtKey As New TextBox()
    Private ReadOnly txtVarName As New TextBox() With {.Text = "settings"}
    Private ReadOnly txtVarValue As New TextBox()
    Private ReadOnly lblStatus As New Label()
    Private ReadOnly lblPanel As New Label()

    Public Sub New()
        Text = "EllenAuth — Login (VB.NET Form example)"
        ClientSize = New Size(460, 620)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False

        hwid = EllenAuth.GetHWID()
        auth = New EllenAuth(AppName, OwnerId, Secret, Version, ApiUrl)

        BuildUi()
        InitAsync()
    End Sub

    ' ------------------------------------------------------------------ UI
    Private Sub BuildUi()
        Dim title As New Label With {.Location = New Point(20, 16), .AutoSize = True, .Font = New Font(Font.FontFamily, 14, FontStyle.Bold), .Text = "EllenAuth Login"}
        Controls.Add(title)
        AddLabel(20, 52, "HWID (this machine): " & hwid)

        AddLabel(20, 86, "Username")
        Place(txtUser, 20, 108, 420)
        AddLabel(20, 140, "Password")
        txtPass.PasswordChar = "●"c
        Place(txtPass, 20, 162, 420)
        AddLabel(20, 194, "License key (register / license-only)")
        Place(txtKey, 20, 216, 420)

        AddButton(20, 256, 200, "Login", AddressOf OnLoginAsync)
        AddButton(240, 256, 200, "Register", AddressOf OnRegisterAsync)
        AddButton(20, 296, 200, "License only", AddressOf OnLicenseAsync)
        AddButton(240, 296, 200, "Check session", AddressOf OnCheckAsync)

        lblStatus.Location = New Point(20, 344)
        lblStatus.Size = New Size(420, 44)
        lblStatus.Text = "Initializing…"
        Controls.Add(lblStatus)

        lblPanel.Location = New Point(20, 396)
        lblPanel.Size = New Size(420, 84)
        lblPanel.BorderStyle = BorderStyle.FixedSingle
        lblPanel.Text = "Not logged in."
        Controls.Add(lblPanel)

        AddLabel(20, 496, "Per-user variable (name / value)")
        Place(txtVarName, 20, 518, 170)
        Place(txtVarValue, 200, 518, 140)
        AddButton(350, 516, 90, "Get / Set", AddressOf OnVarAsync)

        AddButton(20, 560, 420, "Logout", AddressOf OnLogoutAsync)
    End Sub

    Private Sub AddLabel(x As Integer, y As Integer, text As String)
        Dim l As New Label With {.Location = New Point(x, y), .AutoSize = True, .Text = text}
        Controls.Add(l)
    End Sub

    Private Sub Place(t As TextBox, x As Integer, y As Integer, w As Integer)
        t.Location = New Point(x, y)
        t.Width = w
        Controls.Add(t)
    End Sub

    Private Sub AddButton(x As Integer, y As Integer, w As Integer, text As String, handler As EventHandler)
        Dim b As New Button With {.Location = New Point(x, y), .Width = w, .Height = 32, .Text = text}
        AddHandler b.Click, handler
        Controls.Add(b)
    End Sub

    ' -------------------------------------------------------------- logic
    Private Sub SetStatus(msg As String, ok As Boolean)
        lblStatus.Text = msg
        lblStatus.ForeColor = If(ok, Color.FromArgb(&H2E, &HA0, &H43), Color.Firebrick)
    End Sub

    Private Sub Fail(e As Exception)
        SetStatus($"Failed: {auth.response.message} (code={auth.response.code}, HTTP {auth.response.status})", False)
    End Sub

    Private Sub ShowPanel()
        Dim sb As New StringBuilder()
        sb.AppendLine($"User: {auth.user_data.username}")
        sb.AppendLine($"IP: {auth.user_data.ip}")
        For Each s In auth.user_data.subscriptions
            sb.AppendLine($"Subscription: {s.subscription} · expiry: {s.expiry} · timeleft: {s.timeleft}s")
        Next
        lblPanel.Text = sb.ToString().TrimEnd()
    End Sub

    ' VB is case-insensitive, and the C# SDK exposes both Init() (async) and
    ' init() (sync) — VB cannot bind that pair by name (BC31429), so the async
    ' overload is invoked by reflection. (KeyAuth hit the same wall, which is
    ' why their VB example ships a VB-native library file.)
    Private Function InitSdkAsync() As Threading.Tasks.Task(Of Boolean)
        Dim m = auth.GetType().GetMethod("Init", Type.EmptyTypes)
        Return CType(m.Invoke(auth, Nothing), Threading.Tasks.Task(Of Boolean))
    End Function

    Private Async Sub InitAsync()
        Try
            Await InitSdkAsync()
            SetStatus("Init OK: " & auth.response.message, True)
        Catch ex As Exception
            Fail(ex)
        End Try
    End Sub

    Private Async Sub OnLoginAsync(sender As Object, e As EventArgs)
        Try
            ' Named arguments bind the ASYNC overloads (the sync wrappers use
            ' different parameter names — login(user, pass) / register(user, pass, key, email)).
            Await auth.Login(username:=txtUser.Text.Trim(), password:=txtPass.Text, hwid:=hwid)
            loggedIn = True
            SetStatus("Login OK: " & auth.response.message, True)
            ShowPanel()
        Catch ex As Exception
            Fail(ex)
        End Try
    End Sub

    Private Async Sub OnRegisterAsync(sender As Object, e As EventArgs)
        Try
            Await auth.Register(username:=txtUser.Text.Trim(), password:=txtPass.Text, key:=txtKey.Text.Trim(), hwid:=hwid)
            loggedIn = True
            SetStatus("Register OK: " & auth.response.message, True)
            ShowPanel()
        Catch ex As Exception
            Fail(ex)
        End Try
    End Sub

    Private Async Sub OnLicenseAsync(sender As Object, e As EventArgs)
        Try
            Await auth.License(txtKey.Text.Trim(), hwid)
            loggedIn = True
            SetStatus("License OK: " & auth.response.message, True)
            ShowPanel()
        Catch ex As Exception
            Fail(ex)
        End Try
    End Sub

    Private Async Sub OnCheckAsync(sender As Object, e As EventArgs)
        Try
            Dim ok As Boolean = Await auth.Validate()
            loggedIn = ok
            SetStatus(If(ok, "Session valid.", "Session invalid: " & auth.response.message), ok)
        Catch ex As Exception
            Fail(ex)
        End Try
    End Sub

    Private Async Sub OnVarAsync(sender As Object, e As EventArgs)
        If Not loggedIn Then
            SetStatus("Log in first (variables are per-user).", False)
            Return
        End If
        Try
            Dim name As String = If(String.IsNullOrWhiteSpace(txtVarName.Text), "settings", txtVarName.Text.Trim())
            If Not String.IsNullOrEmpty(txtVarValue.Text) Then
                Await auth.setvar(name, txtVarValue.Text)
                SetStatus($"setvar {name} OK.", True)
            Else
                Dim v As String = Await auth.getvar(name)
                SetStatus($"{name} = {v}", True)
            End If
        Catch ex As Exception
            Fail(ex)
        End Try
    End Sub

    Private Async Sub OnLogoutAsync(sender As Object, e As EventArgs)
        Try
            Await auth.logout()
        Catch
            ' already gone server-side
        End Try
        loggedIn = False
        lblPanel.Text = "Not logged in."
        SetStatus("Logged out.", True)
    End Sub

End Class
