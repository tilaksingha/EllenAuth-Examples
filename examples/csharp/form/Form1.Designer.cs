namespace EllenAuthForm
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblHwid = new Label();
            lblUserCaption = new Label();
            txtUser = new TextBox();
            lblPassCaption = new Label();
            txtPass = new TextBox();
            lblKeyCaption = new Label();
            txtKey = new TextBox();
            btnLogin = new Button();
            btnRegister = new Button();
            btnLicense = new Button();
            btnCheck = new Button();
            lblStatus = new Label();
            lblPanel = new Label();
            lblVarCaption = new Label();
            txtVarName = new TextBox();
            txtVarValue = new TextBox();
            btnVar = new Button();
            btnLogout = new Button();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.Location = new Point(20, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(150, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "EllenAuth Login";
            //
            // lblHwid
            //
            lblHwid.AutoSize = false;
            lblHwid.Location = new Point(20, 52);
            lblHwid.Name = "lblHwid";
            lblHwid.Size = new Size(420, 15);
            lblHwid.TabIndex = 1;
            lblHwid.Text = "HWID (this machine):";
            //
            // lblUserCaption
            //
            lblUserCaption.AutoSize = true;
            lblUserCaption.Location = new Point(20, 86);
            lblUserCaption.Name = "lblUserCaption";
            lblUserCaption.Size = new Size(59, 15);
            lblUserCaption.TabIndex = 2;
            lblUserCaption.Text = "Username";
            //
            // txtUser
            //
            txtUser.Location = new Point(20, 108);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(420, 23);
            txtUser.TabIndex = 3;
            //
            // lblPassCaption
            //
            lblPassCaption.AutoSize = true;
            lblPassCaption.Location = new Point(20, 140);
            lblPassCaption.Name = "lblPassCaption";
            lblPassCaption.Size = new Size(58, 15);
            lblPassCaption.TabIndex = 4;
            lblPassCaption.Text = "Password";
            //
            // txtPass
            //
            txtPass.Location = new Point(20, 162);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '●';
            txtPass.Size = new Size(420, 23);
            txtPass.TabIndex = 5;
            txtPass.UseSystemPasswordChar = true;
            //
            // lblKeyCaption
            //
            lblKeyCaption.AutoSize = true;
            lblKeyCaption.Location = new Point(20, 194);
            lblKeyCaption.Name = "lblKeyCaption";
            lblKeyCaption.Size = new Size(203, 15);
            lblKeyCaption.TabIndex = 6;
            lblKeyCaption.Text = "License key (register / license-only)";
            //
            // txtKey
            //
            txtKey.Location = new Point(20, 216);
            txtKey.Name = "txtKey";
            txtKey.Size = new Size(420, 23);
            txtKey.TabIndex = 7;
            //
            // btnLogin
            //
            btnLogin.Location = new Point(20, 256);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(200, 32);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            //
            // btnRegister
            //
            btnRegister.Location = new Point(240, 256);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(200, 32);
            btnRegister.TabIndex = 9;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            //
            // btnLicense
            //
            btnLicense.Location = new Point(20, 296);
            btnLicense.Name = "btnLicense";
            btnLicense.Size = new Size(200, 32);
            btnLicense.TabIndex = 10;
            btnLicense.Text = "License only";
            btnLicense.UseVisualStyleBackColor = true;
            //
            // btnCheck
            //
            btnCheck.Location = new Point(240, 296);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(200, 32);
            btnCheck.TabIndex = 11;
            btnCheck.Text = "Check session";
            btnCheck.UseVisualStyleBackColor = true;
            //
            // lblStatus
            //
            lblStatus.Location = new Point(20, 344);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(420, 44);
            lblStatus.TabIndex = 12;
            lblStatus.Text = "Initializing…";
            //
            // lblPanel
            //
            lblPanel.BorderStyle = BorderStyle.FixedSingle;
            lblPanel.Location = new Point(20, 396);
            lblPanel.Name = "lblPanel";
            lblPanel.Size = new Size(420, 84);
            lblPanel.TabIndex = 13;
            lblPanel.Text = "Not logged in.";
            //
            // lblVarCaption
            //
            lblVarCaption.AutoSize = true;
            lblVarCaption.Location = new Point(20, 496);
            lblVarCaption.Name = "lblVarCaption";
            lblVarCaption.Size = new Size(190, 15);
            lblVarCaption.TabIndex = 14;
            lblVarCaption.Text = "Per-user variable (name / value)";
            //
            // txtVarName
            //
            txtVarName.Location = new Point(20, 518);
            txtVarName.Name = "txtVarName";
            txtVarName.Size = new Size(170, 23);
            txtVarName.TabIndex = 15;
            txtVarName.Text = "settings";
            //
            // txtVarValue
            //
            txtVarValue.Location = new Point(200, 518);
            txtVarValue.Name = "txtVarValue";
            txtVarValue.Size = new Size(140, 23);
            txtVarValue.TabIndex = 16;
            //
            // btnVar
            //
            btnVar.Location = new Point(350, 516);
            btnVar.Name = "btnVar";
            btnVar.Size = new Size(90, 32);
            btnVar.TabIndex = 17;
            btnVar.Text = "Get / Set";
            btnVar.UseVisualStyleBackColor = true;
            //
            // btnLogout
            //
            btnLogout.Location = new Point(20, 560);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(420, 32);
            btnLogout.TabIndex = 18;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 620);
            Controls.Add(btnLogout);
            Controls.Add(btnVar);
            Controls.Add(txtVarValue);
            Controls.Add(txtVarName);
            Controls.Add(lblVarCaption);
            Controls.Add(lblPanel);
            Controls.Add(lblStatus);
            Controls.Add(btnCheck);
            Controls.Add(btnLicense);
            Controls.Add(btnRegister);
            Controls.Add(btnLogin);
            Controls.Add(txtKey);
            Controls.Add(lblKeyCaption);
            Controls.Add(txtPass);
            Controls.Add(lblPassCaption);
            Controls.Add(txtUser);
            Controls.Add(lblUserCaption);
            Controls.Add(lblHwid);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "EllenAuth — Login (WinForms example)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblHwid;
        private Label lblUserCaption;
        private TextBox txtUser;
        private Label lblPassCaption;
        private TextBox txtPass;
        private Label lblKeyCaption;
        private TextBox txtKey;
        private Button btnLogin;
        private Button btnRegister;
        private Button btnLicense;
        private Button btnCheck;
        private Label lblStatus;
        private Label lblPanel;
        private Label lblVarCaption;
        private TextBox txtVarName;
        private TextBox txtVarValue;
        private Button btnVar;
        private Button btnLogout;
    }
}
