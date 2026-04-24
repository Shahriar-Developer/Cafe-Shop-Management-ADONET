using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyProject.Forms
{
    public partial class LoginForm : Form
    {
        // Default credentials
        private const string DEFAULT_USERNAME = "shahriar";
        private const string DEFAULT_PASSWORD = "shahriar123";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Validate credentials
            if (string.IsNullOrEmpty(username))
            {
                lblMessage.Text = "Username is required!";
                lblMessage.ForeColor = Color.FromArgb(231, 76, 60);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Password is required!";
                lblMessage.ForeColor = Color.FromArgb(231, 76, 60);
                txtPassword.Focus();
                return;
            }

            // Check credentials
            if (username == DEFAULT_USERNAME && password == DEFAULT_PASSWORD)
            {
                lblMessage.Text = "Login successful!";
                lblMessage.ForeColor = Color.FromArgb(39, 174, 96);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                lblMessage.Text = "Invalid username or password!";
                lblMessage.ForeColor = Color.FromArgb(231, 76, 60);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtPassword.PasswordChar = '\0'; // Show password
            }
            else
            {
                txtPassword.PasswordChar = '*'; // Hide password
            }
        }

        private void lblUsername_Click(object sender, EventArgs e)
        {

        }

        private void lblPassword_Click(object sender, EventArgs e)
        {

        }

        private void panelLogin_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
