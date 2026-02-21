using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using BCrypt.Net;
using SierraMikrotikMonitoring.Data;

namespace SierraMikrotikMonitoring
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void login_Click(object sender, EventArgs e)
        {
            LoginForm lForm = new LoginForm();
            lForm.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            string email = txtSignupEmail.Text.Trim();
            string username = txtSignupUsername.Text.Trim();
            string password = txtSignupPassword.Text.Trim();
            if (email == "" || username == "" || password == "")
            {
                MessageBox.Show("Please fill in all fields.", "Sign Up Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SqlConnection conn = Database.GetConnection())
            {
                if (conn.State != ConnectionState.Open)
                {
                    try
                    {
                        conn.Open();
                        string checkQuery = "SELECT COUNT(1) FROM users WHERE email = @email OR username = @username";

                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                        {
                            checkCmd.Parameters.AddWithValue("@email", email);
                            checkCmd.Parameters.AddWithValue("@username", username);

                            int exists = (int)checkCmd.ExecuteScalar();

                            if (exists > 0)
                            {
                                MessageBox.Show("Email or Username already exists.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        string insertQuery = @"INSERT INTO users 
                          (email, username, password, created_at)
                          VALUES (@email, @username, @password, @created_at)";

                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@email", email);
                            insertCmd.Parameters.AddWithValue("@username", username);
                            insertCmd.Parameters.AddWithValue("@password", BCrypt.Net.BCrypt.HashPassword(password));
                            insertCmd.Parameters.AddWithValue("@created_at", DateTime.Now);

                            insertCmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("User registered successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoginForm lForm = new LoginForm();
                        lForm.Show();
                        this.Hide();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Database connection Error: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
            }
        }

        private void showSignupPass_CheckedChanged(object sender, EventArgs e)
        {
            if(showSignupPass.Checked)
            {
                txtSignupPassword.PasswordChar = '\0';
            }
            else
            {
                txtSignupPassword.PasswordChar = '*';
            }
        }
    }
}
