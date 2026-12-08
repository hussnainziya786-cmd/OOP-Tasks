using System;
using System.Windows.Forms;
using BasketballDesktopApp.Services;

namespace BasketballDesktopApp.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _auth = new AuthService();
        private int _attempts = 0;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                ShowError("Please enter the username.");
                txtUsername.Focus();
                return;
            }

            if (txtPassword.Text.Length == 0)
            {
                ShowError("Please enter the password.");
                txtPassword.Focus();
                return;
            }

            if (_auth.Login(txtUsername.Text, txtPassword.Text))
            {
                DialogResult = DialogResult.OK;
                return;
            }

            _attempts++;
            if (_attempts >= 3)
            {
                MessageBox.Show("Too many wrong attempts. The application will close.",
                    "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                return;
            }

            ShowError("Wrong username or password. Attempts left: " + (3 - _attempts));
            txtPassword.Clear();
            txtPassword.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
