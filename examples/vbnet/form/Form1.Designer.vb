<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblTitle = New Label()
        Me.lblHwid = New Label()
        Me.lblUserCaption = New Label()
        Me.txtUser = New TextBox()
        Me.lblPassCaption = New Label()
        Me.txtPass = New TextBox()
        Me.lblKeyCaption = New Label()
        Me.txtKey = New TextBox()
        Me.btnLogin = New Button()
        Me.btnRegister = New Button()
        Me.btnLicense = New Button()
        Me.btnCheck = New Button()
        Me.lblStatus = New Label()
        Me.lblPanel = New Label()
        Me.lblVarCaption = New Label()
        Me.txtVarName = New TextBox()
        Me.txtVarValue = New TextBox()
        Me.btnVar = New Button()
        Me.btnLogout = New Button()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New Font("Segoe UI", 14.0!, FontStyle.Bold, GraphicsUnit.Point)
        Me.lblTitle.Location = New Point(20, 16)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New Size(150, 25)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "EllenAuth Login"
        '
        'lblHwid
        '
        Me.lblHwid.AutoSize = False
        Me.lblHwid.Location = New Point(20, 52)
        Me.lblHwid.Name = "lblHwid"
        Me.lblHwid.Size = New Size(420, 15)
        Me.lblHwid.TabIndex = 1
        Me.lblHwid.Text = "HWID (this machine):"
        '
        'lblUserCaption
        '
        Me.lblUserCaption.AutoSize = True
        Me.lblUserCaption.Location = New Point(20, 86)
        Me.lblUserCaption.Name = "lblUserCaption"
        Me.lblUserCaption.Size = New Size(59, 15)
        Me.lblUserCaption.TabIndex = 2
        Me.lblUserCaption.Text = "Username"
        '
        'txtUser
        '
        Me.txtUser.Location = New Point(20, 108)
        Me.txtUser.Name = "txtUser"
        Me.txtUser.Size = New Size(420, 23)
        Me.txtUser.TabIndex = 3
        '
        'lblPassCaption
        '
        Me.lblPassCaption.AutoSize = True
        Me.lblPassCaption.Location = New Point(20, 140)
        Me.lblPassCaption.Name = "lblPassCaption"
        Me.lblPassCaption.Size = New Size(58, 15)
        Me.lblPassCaption.TabIndex = 4
        Me.lblPassCaption.Text = "Password"
        '
        'txtPass
        '
        Me.txtPass.Location = New Point(20, 162)
        Me.txtPass.Name = "txtPass"
        Me.txtPass.PasswordChar = "●"c
        Me.txtPass.Size = New Size(420, 23)
        Me.txtPass.TabIndex = 5
        '
        'lblKeyCaption
        '
        Me.lblKeyCaption.AutoSize = True
        Me.lblKeyCaption.Location = New Point(20, 194)
        Me.lblKeyCaption.Name = "lblKeyCaption"
        Me.lblKeyCaption.Size = New Size(203, 15)
        Me.lblKeyCaption.TabIndex = 6
        Me.lblKeyCaption.Text = "License key (register / license-only)"
        '
        'txtKey
        '
        Me.txtKey.Location = New Point(20, 216)
        Me.txtKey.Name = "txtKey"
        Me.txtKey.Size = New Size(420, 23)
        Me.txtKey.TabIndex = 7
        '
        'btnLogin
        '
        Me.btnLogin.Location = New Point(20, 256)
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Size = New Size(200, 32)
        Me.btnLogin.TabIndex = 8
        Me.btnLogin.Text = "Login"
        Me.btnLogin.UseVisualStyleBackColor = True
        '
        'btnRegister
        '
        Me.btnRegister.Location = New Point(240, 256)
        Me.btnRegister.Name = "btnRegister"
        Me.btnRegister.Size = New Size(200, 32)
        Me.btnRegister.TabIndex = 9
        Me.btnRegister.Text = "Register"
        Me.btnRegister.UseVisualStyleBackColor = True
        '
        'btnLicense
        '
        Me.btnLicense.Location = New Point(20, 296)
        Me.btnLicense.Name = "btnLicense"
        Me.btnLicense.Size = New Size(200, 32)
        Me.btnLicense.TabIndex = 10
        Me.btnLicense.Text = "License only"
        Me.btnLicense.UseVisualStyleBackColor = True
        '
        'btnCheck
        '
        Me.btnCheck.Location = New Point(240, 296)
        Me.btnCheck.Name = "btnCheck"
        Me.btnCheck.Size = New Size(200, 32)
        Me.btnCheck.TabIndex = 11
        Me.btnCheck.Text = "Check session"
        Me.btnCheck.UseVisualStyleBackColor = True
        '
        'lblStatus
        '
        Me.lblStatus.Location = New Point(20, 344)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New Size(420, 44)
        Me.lblStatus.TabIndex = 12
        Me.lblStatus.Text = "Initializing…"
        '
        'lblPanel
        '
        Me.lblPanel.BorderStyle = BorderStyle.FixedSingle
        Me.lblPanel.Location = New Point(20, 396)
        Me.lblPanel.Name = "lblPanel"
        Me.lblPanel.Size = New Size(420, 84)
        Me.lblPanel.TabIndex = 13
        Me.lblPanel.Text = "Not logged in."
        '
        'lblVarCaption
        '
        Me.lblVarCaption.AutoSize = True
        Me.lblVarCaption.Location = New Point(20, 496)
        Me.lblVarCaption.Name = "lblVarCaption"
        Me.lblVarCaption.Size = New Size(190, 15)
        Me.lblVarCaption.TabIndex = 14
        Me.lblVarCaption.Text = "Per-user variable (name / value)"
        '
        'txtVarName
        '
        Me.txtVarName.Location = New Point(20, 518)
        Me.txtVarName.Name = "txtVarName"
        Me.txtVarName.Size = New Size(170, 23)
        Me.txtVarName.TabIndex = 15
        Me.txtVarName.Text = "settings"
        '
        'txtVarValue
        '
        Me.txtVarValue.Location = New Point(200, 518)
        Me.txtVarValue.Name = "txtVarValue"
        Me.txtVarValue.Size = New Size(140, 23)
        Me.txtVarValue.TabIndex = 16
        '
        'btnVar
        '
        Me.btnVar.Location = New Point(350, 516)
        Me.btnVar.Name = "btnVar"
        Me.btnVar.Size = New Size(90, 32)
        Me.btnVar.TabIndex = 17
        Me.btnVar.Text = "Get / Set"
        Me.btnVar.UseVisualStyleBackColor = True
        '
        'btnLogout
        '
        Me.btnLogout.Location = New Point(20, 560)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New Size(420, 32)
        Me.btnLogout.TabIndex = 18
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.ClientSize = New Size(460, 620)
        Me.Controls.Add(Me.btnLogout)
        Me.Controls.Add(Me.btnVar)
        Me.Controls.Add(Me.txtVarValue)
        Me.Controls.Add(Me.txtVarName)
        Me.Controls.Add(Me.lblVarCaption)
        Me.Controls.Add(Me.lblPanel)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.btnCheck)
        Me.Controls.Add(Me.btnLicense)
        Me.Controls.Add(Me.btnRegister)
        Me.Controls.Add(Me.btnLogin)
        Me.Controls.Add(Me.txtKey)
        Me.Controls.Add(Me.lblKeyCaption)
        Me.Controls.Add(Me.txtPass)
        Me.Controls.Add(Me.lblPassCaption)
        Me.Controls.Add(Me.txtUser)
        Me.Controls.Add(Me.lblUserCaption)
        Me.Controls.Add(Me.lblHwid)
        Me.Controls.Add(Me.lblTitle)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.Text = "EllenAuth — Login (VB.NET Form example)"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblHwid As Label
    Friend WithEvents lblUserCaption As Label
    Friend WithEvents txtUser As TextBox
    Friend WithEvents lblPassCaption As Label
    Friend WithEvents txtPass As TextBox
    Friend WithEvents lblKeyCaption As Label
    Friend WithEvents txtKey As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents btnRegister As Button
    Friend WithEvents btnLicense As Button
    Friend WithEvents btnCheck As Button
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblPanel As Label
    Friend WithEvents lblVarCaption As Label
    Friend WithEvents txtVarName As TextBox
    Friend WithEvents txtVarValue As TextBox
    Friend WithEvents btnVar As Button
    Friend WithEvents btnLogout As Button

End Class
