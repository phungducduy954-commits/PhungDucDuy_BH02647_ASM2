using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CODEDEMOASM
{
    public partial class Login : Form
    {
        private string connectionString = @"Server=LAPTOP-MR3C34UC\SQLEXPRESS01;Database=SE08203_ProductManagement;Integrated Security=True;";

        public Login()
        {
            InitializeComponent();
            tbpass.PasswordChar = '*';
            btshow.Text = "Show";
            this.AcceptButton = btlogin;
        }


        private void btlogin_Click_1(object sender, EventArgs e)
        {
            string username = tbuser.Text.Trim();
            string password = tbpass.Text; 
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter Username and Password.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT user_role, full_name FROM tblAccounts WHERE username=@user AND user_password=@pass";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string role = reader["user_role"].ToString();
                                string fullName = reader["full_name"].ToString();

                                MessageBox.Show($"Login successful! Welcome {fullName} ({role})", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                RoleSelectionForm selectionForm = new RoleSelectionForm(role, fullName);

                                this.Hide();

                                selectionForm.ShowDialog();

                                this.Show();
                                tbpass.Clear();
                                tbuser.Focus();
                            }
                            else
                            {
                                MessageBox.Show("Invalid Username or Password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                tbpass.Clear();
                                tbuser.Focus();
                            }
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Database connection error: {sqlEx.Message}", "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btexit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btshow_Click_1(object sender, EventArgs e)
        {
            if (tbpass.PasswordChar == '*')
            {
                tbpass.PasswordChar = '\0';
                btshow.Text = "Hide";
            }
            else
            {
                tbpass.PasswordChar = '*';
                btshow.Text = "Show";
            }
        }
    }
}
