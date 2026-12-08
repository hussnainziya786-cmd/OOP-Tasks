namespace BasketballDesktopApp.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new System.Windows.Forms.Panel();
            lblSubTitle = new System.Windows.Forms.Label();
            lblAppTitle = new System.Windows.Forms.Label();
            lblLogin = new System.Windows.Forms.Label();
            lblUsername = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            lblPassword = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            chkShowPassword = new System.Windows.Forms.CheckBox();
            lblError = new System.Windows.Forms.Label();
            btnLogin = new System.Windows.Forms.Button();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            pnlHeader.Controls.Add(lblSubTitle);
            pnlHeader.Controls.Add(lblAppTitle);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(420, 120);
            pnlHeader.TabIndex = 6;
            // 
            // lblSubTitle
            // 
            lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(251, 146, 60);
            lblSubTitle.Location = new System.Drawing.Point(0, 68);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new System.Drawing.Size(420, 26);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "Team Management System";
            lblSubTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAppTitle
            // 
            lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblAppTitle.ForeColor = System.Drawing.Color.White;
            lblAppTitle.Location = new System.Drawing.Point(0, 24);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new System.Drawing.Size(420, 42);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "Basketball Desktop App";
            lblAppTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblLogin.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            lblLogin.Location = new System.Drawing.Point(36, 142);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new System.Drawing.Size(127, 25);
            lblLogin.TabIndex = 7;
            lblLogin.Text = "Admin Login";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblUsername.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblUsername.Location = new System.Drawing.Point(38, 188);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(67, 17);
            lblUsername.TabIndex = 8;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtUsername.Location = new System.Drawing.Point(36, 210);
            txtUsername.MaxLength = 30;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(348, 27);
            txtUsername.TabIndex = 0;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblPassword.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lblPassword.Location = new System.Drawing.Point(38, 254);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(64, 17);
            lblPassword.TabIndex = 9;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtPassword.Location = new System.Drawing.Point(36, 276);
            txtPassword.MaxLength = 30;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(348, 27);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            chkShowPassword.Location = new System.Drawing.Point(38, 314);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new System.Drawing.Size(119, 21);
            chkShowPassword.TabIndex = 2;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // lblError
            // 
            lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            lblError.Location = new System.Drawing.Point(38, 342);
            lblError.Name = "lblError";
            lblError.Size = new System.Drawing.Size(346, 20);
            lblError.TabIndex = 10;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = System.Drawing.Color.FromArgb(232, 99, 10);
            btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnLogin.ForeColor = System.Drawing.Color.White;
            btnLogin.Location = new System.Drawing.Point(36, 372);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new System.Drawing.Size(348, 44);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(420, 444);
            Controls.Add(btnLogin);
            Controls.Add(lblError);
            Controls.Add(chkShowPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblLogin);
            Controls.Add(pnlHeader);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Basketball Desktop App - Login";
            pnlHeader.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnLogin;
    }
}
