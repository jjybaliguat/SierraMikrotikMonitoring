using Microsoft.Data.SqlClient;
using System.Data;
using System.Net;
using System.Threading.Tasks;
using BCrypt.Net;
using SierraMikrotikMonitoring.Data;
using SierraMikrotikMonitoring.Services;
using SierraMikrotikMonitoring.Repositories;

namespace SierraMikrotikMonitoring
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;
        public LoginForm()
        {
            InitializeComponent();
            _authService = new AuthService(new UserRepository());
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            bool success = _authService.Login(username, password);
            btnLogin.Enabled = false;
            if (!success)
            {
                MessageBox.Show("Invalid email or password", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnLogin.Enabled = true;
                return;
            }
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();

        }

        private void txtClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void signUp_Click(object sender, EventArgs e)
        {
            SignUpForm signUpForm = new SignUpForm();
            signUpForm.Show();
            this.Hide();
        }

        private void showPass_CheckedChanged(object sender, EventArgs e)
        {
            if (showPass.Checked)
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '*';
            }
        }
    }
}
