using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CODEDEMOASM
{
    public partial class RoleSelectionForm : Form
    {
        private string CurrentUserRole;
        private string CurrentUserFullName;
        public RoleSelectionForm()
        {
            InitializeComponent();
        }

        private void RoleSelectionForm_Load(object sender, EventArgs e)
        {

        }
        public RoleSelectionForm(string role, string fullName)
        {
            InitializeComponent();
            this.CurrentUserRole = role.ToLower(); 
            this.CurrentUserFullName = fullName;

            lbwel.Text = $"Welcome, {fullName}. Your role: {role}";

            this.Text = "Select Access Point";
        }
        private bool CheckAccessPermission(string targetRole)
        {
            if (CurrentUserRole == "admin")
            {
                return true;
            }
            if (CurrentUserRole == targetRole.ToLower())
            {
                return true;
            }
            return false;
        }

        private void btadmin_Click(object sender, EventArgs e)
        {
            TryOpenAdminPanel("admin");
        }

        private void btsale_Click(object sender, EventArgs e)
        {
            TryOpenAdminPanel("sale");
        }

        private void btware_Click(object sender, EventArgs e)
        {
            TryOpenAdminPanel("warehouse");
        }
        private void TryOpenAdminPanel(string targetRole)
        {
            if (CheckAccessPermission(targetRole))
            {
                admin adminForm = new admin(this.CurrentUserRole, this.CurrentUserFullName);
                this.Hide();
                adminForm.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show($"Access Denied! Your role '{this.CurrentUserRole.ToUpper()}' cannot access the {targetRole.ToUpper()} panel.", "Permission Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
        private void btlo_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
