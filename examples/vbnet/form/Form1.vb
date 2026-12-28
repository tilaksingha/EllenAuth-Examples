' ============================================================================
' EllenAuth — VB.NET Form (WinForms GUI) example
' ----------------------------------------------------------------------------
' A complete, buildable Visual Basic WinForms login app: init -> login /
' register / license -> user panel -> session check -> per-user variables ->
' logout. The layout lives in Form1.Designer.vb (open the form in the VS
' designer to see/edit it); this file holds only the auth logic, over the
' vendored C# library in lib/ (EllenAuthLib.csproj + EllenAuth.cs).
'
' Open EllenAuthVbForm.sln in Visual Studio 2022 and press F5 (or: dotnet run).
' On failure the real server reason is shown — auth.response.message / .code.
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

    Public Sub New()
        InitializeComponent()

        hwid = EllenAuth.GetHWID()
        lblHwid.Text = "HWID (this machine): " & hwid
        auth = New EllenAuth(AppName, OwnerId, Secret, Version, ApiUrl)

        AddHandler btnLogin.Click, AddressOf OnLoginAsync
        AddHandler btnRegister.Click, AddressOf OnRegisterAsync
        AddHandler btnLicense.Click, AddressOf OnLicenseAsync
        AddHandler btnCheck.Click, AddressOf OnCheckAsync
        AddHandler btnVar.Click, AddressOf OnVarAsync
        AddHandler btnLogout.Click, AddressOf OnLogoutAsync

        InitAsync()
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
    ' overload is invoked by reflection. (VB-native wrapper libraries work
    ' around the same wall.)
    Private Function InitSdkAsync() As Threading.Tasks.Task(Of Boolean)
        Dim m = auth.GetType().GetMethod("Init", Type.EmptyTypes)
        Return CType(m.Invoke(auth, Nothing), Threading.Tasks.Task(Of Boolean))
    End Function

    Private Async Sub InitAsync()
        If AppName = "MyApp" OrElse OwnerId = "your_ownerid_here" OrElse Secret = "paste_secret_here" Then
            SetStatus("Placeholder credentials — set AppName / OwnerId / Secret / Version in the CONFIG block (top of Form1.vb) from your EllenCloud dashboard Application, then rebuild (F5).", False)
            Return
        End If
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
