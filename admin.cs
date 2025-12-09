using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.AxHost;

namespace CODEDEMOASM
{
    public partial class admin : Form
    {
        private string CurrentUserName;
        private string CurrentUserRole;
        public SqlConnection conn;
        private readonly string ConnectionString = @"Server=LAPTOP-MR3C34UC\SQLEXPRESS01;Database=SE08203_ProductManagement;Integrated Security=True;";
        private void admin_Load(object sender, EventArgs e)
        {
            FillDataProducts();
            GetCategories();
            GetSuppliers();
            FillDataEmployees();
            FillDataCustomers();
            FillDataSuppliers(); 
            FillDataOrders();
            InitializePaymentManagement();
            LoadOrderComboBox();
            LoadPaymentMethodComboBox();

        }
        public admin(string role, string fullName)
        {
            InitializeComponent();

            CurrentUserRole = role;
            CurrentUserName = fullName;

            conn = new SqlConnection(ConnectionString);

            lblWelcome.Text = $"Welcome, {fullName} ({role})";

            ApplyAccessRights();
        }
        public void ApplyAccessRights()
        {
            TabControl mainTabControl = this.Controls.Find("tabControl1", true).FirstOrDefault() as TabControl;

            if (mainTabControl == null)
            {
                MessageBox.Show("Error: TabControl not found.", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string role = CurrentUserRole.ToLower();

            TabPage tpEmployee = GetTabPageByText(mainTabControl, "Manage Employee");
            TabPage tpCustomer = GetTabPageByText(mainTabControl, "Manage Customer");
            TabPage tpProduct = GetTabPageByText(mainTabControl, "Manage Product");
            TabPage tpSupplier = GetTabPageByText(mainTabControl, "Manage Supplier");
            TabPage tpOrder = GetTabPageByText(mainTabControl, "Manage Order");
            TabPage tpPayment = GetTabPageByText(mainTabControl, "Manage Payment");

            if (role == "admin")
            {
                
            }
            else if (role == "sale") 
            {
                if (tpEmployee != null) mainTabControl.TabPages.Remove(tpEmployee); 
                if (tpProduct != null) mainTabControl.TabPages.Remove(tpProduct);   
                if (tpSupplier != null) mainTabControl.TabPages.Remove(tpSupplier); 
            }
            else if (role == "warehouse") 
            {
                if (tpEmployee != null) mainTabControl.TabPages.Remove(tpEmployee); 
                if (tpCustomer != null) mainTabControl.TabPages.Remove(tpCustomer); 
                if (tpOrder != null) mainTabControl.TabPages.Remove(tpOrder);       
                if (tpPayment != null) mainTabControl.TabPages.Remove(tpPayment);   
            }

            MessageBox.Show($"Access granted. Role: {CurrentUserRole}.", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private TabPage GetTabPageByText(TabControl tc, string text)
        {
            foreach (TabPage tp in tc.TabPages)
            {
                if (tp.Text.Equals(text, StringComparison.OrdinalIgnoreCase))
                {
                    return tp;
                }
            }
            return null;
        }
        public void FillDataProducts()
        {
            string query = "select * from tblProducts"; DataTable dt = new DataTable(); SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
            adapter.Fill(dt);
            dgvProduct.DataSource = dt;
        }
        public void GetCategories()
        {
            string query = "select * from tblCategories";
            DataTable dt = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter( query, conn);
            adapter.Fill(dt);
            cbCategory.DataSource = dt;
            cbCategory.DisplayMember = "category_Name";
            cbCategory.ValueMember = "category_ID";
        }
        public void GetSuppliers()
        {
            string query = "select * from tblSuppliers";
            DataTable dt = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
            adapter.Fill(dt);
            cbSupplier.DataSource = dt;
            cbSupplier.DisplayMember = "supplier_Name";
            cbSupplier.ValueMember = "supplier_ID";
        }
        private void btName_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbID.Text) || string.IsNullOrWhiteSpace(tbName.Text) ||
            cbCategory.SelectedValue == null || cbSupplier.SelectedValue == null)
            {
                MessageBox.Show("Please enter the full ID, Name, Quantity, and select Category/Supplier.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(tbID.Text, out int productId) || !int.TryParse(tbQuanity.Text, out int quantity))
            {
                MessageBox.Show("Product ID and Quantity must be valid integers.", "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                conn.Open();

                string query = "SELECT product_id FROM tblProducts WHERE product_id=@pid";
                SqlCommand cmdCheck = new SqlCommand(query, conn);
                cmdCheck.Parameters.Add("@pid", SqlDbType.Int).Value = productId;

                SqlDataReader reader = cmdCheck.ExecuteReader();

                if (reader.Read())
                {
                    MessageBox.Show("ID already exists. Please choose a different ID.", "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    reader.Close();
                }
                else
                {
                    reader.Close();

                    string insert = "INSERT INTO tblProducts (product_id, product_name, quantity, category_id, supplier_id) VALUES (@id, @name, @quantity, @cateid, @supid)";
                    SqlCommand cmd = new SqlCommand(insert, conn);

                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = productId;
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar).Value = tbName.Text;
                    cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
                    cmd.Parameters.Add("@cateid", SqlDbType.Int).Value = cbCategory.SelectedValue;
                    cmd.Parameters.Add("@supid", SqlDbType.Int).Value = cbSupplier.SelectedValue;

                    cmd.ExecuteNonQuery();

                    FillDataProducts();

                    MessageBox.Show("Inserted successfully", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL error or data format error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
        public void ClearData()
        {
            tbID.Text = "";
            tbName.Clear();
            tbQuanity.Clear();
        }
        private void btUpdate_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Do u want to edit?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string update = "update tblProducts set product_name = @name, quantity= @quantity, category_id = @cateid, supplier_id = @supid where product_id = @id";
                conn.Open();
                SqlCommand cmd = new SqlCommand(update, conn);
                cmd.Parameters.Add("@id", SqlDbType.Int);
                cmd.Parameters["@id"].Value = tbID.Text;

                cmd.Parameters.Add("@name", SqlDbType.VarChar);
                cmd.Parameters["@name"].Value = tbName.Text;

                cmd.Parameters.Add("@quantity", SqlDbType.VarChar);
                cmd.Parameters["@quantity"].Value = tbQuanity.Text;

                cmd.Parameters.Add("@cateid", SqlDbType.Int);
                cmd.Parameters["@cateid"].Value = cbCategory.SelectedValue.ToString();

                cmd.Parameters.Add("@supid", SqlDbType.Int);
                cmd.Parameters["@supid"].Value = cbSupplier.SelectedValue.ToString();
                int i = cmd.ExecuteNonQuery();
                if (i > 0)
                {
                    FillDataProducts();
                    ClearData();
                    conn.Close();
                    MessageBox.Show(this, "Updated successfully", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private void btDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Do u want to delete?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                conn.Open();
                string delete = "delete from tblProducts where product_id = @pid";
                SqlCommand cmd = new SqlCommand(delete, conn);

                cmd.Parameters.Add("@pid", SqlDbType.Int);
                cmd.Parameters["@pid"].Value = tbID.Text;

                cmd.ExecuteNonQuery();
                FillDataProducts();
                ClearData();

                MessageBox.Show(this, "Deleted successfully", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btRefresh_Click(object sender, EventArgs e)
        {
            tbID.Text = "";
            tbName.Clear();
            tbQuanity.Clear();
        }
        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dgvProduct.Rows[e.RowIndex];

                tbID.Text = row.Cells["product_id"].Value.ToString();
                tbName.Text = row.Cells["product_name"].Value.ToString();
                tbQuanity.Text = row.Cells["quantity"].Value.ToString();

                object categoryValue = row.Cells["category_id"].Value;
                object supplierValue = row.Cells["supplier_id"].Value;

                if (categoryValue != DBNull.Value && categoryValue != null)
                {
                    cbCategory.SelectedValue = categoryValue.ToString();
                }
                else
                {
                    cbCategory.SelectedIndex = -1; 
                }

                if (supplierValue != DBNull.Value && supplierValue != null)
                {
                    cbSupplier.SelectedValue = supplierValue.ToString();
                }
                else
                {
                    cbSupplier.SelectedIndex = -1; 
                }
            }
        }

        // MANAGE EMPLOYEE
        private void ManageEmployeeForm_Load(object sender, EventArgs e)
        {
            FillDataEmployees(); 
        }
        public void FillDataEmployees()
        {
            try
            {
                string query = "SELECT employee_id, full_name, position, user_role, username, user_password FROM tblAccounts";

                using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvEmployee.DataSource = dt;

                    if (dgvEmployee.Columns.Contains("employee_id")) dgvEmployee.Columns["employee_id"].HeaderText = "ID";
                    if (dgvEmployee.Columns.Contains("full_name")) dgvEmployee.Columns["full_name"].HeaderText = "Name";
                    if (dgvEmployee.Columns.Contains("position")) dgvEmployee.Columns["position"].HeaderText = "Position";
                    if (dgvEmployee.Columns.Contains("user_role")) dgvEmployee.Columns["user_role"].HeaderText = "Level";
                    if (dgvEmployee.Columns.Contains("username")) dgvEmployee.Columns["username"].HeaderText = "Username";

                    if (dgvEmployee.Columns.Contains("user_password")) dgvEmployee.Columns["user_password"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("DATA LOAD ERROR. Please check the SQL Server name and the tblAccounts table structure: " + ex.Message, "Connection/Query Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void ClearInputFieldsE()
        {
            tbIDE.Text = "";
            tbUserE.Text = "";
            tbPassE.Clear();
            tbNameE.Clear();
            tbPositioE.Clear();
            tbLevelE.Clear();

            tbIDE.ReadOnly = true;
            tbUserE.ReadOnly = false;
        }
        private void btRefreshE_Click(object sender, EventArgs e)
        {
            ClearInputFieldsE();
            FillDataEmployees();
        }
        private void btUpdateE_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbIDE.Text) || !int.TryParse(tbIDE.Text, out int employeeId))
            {
                MessageBox.Show("Please select the employee to update!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(tbNameE.Text) || string.IsNullOrEmpty(tbPassE.Text))
            {
                MessageBox.Show("Name and Password cannot be left blank when updating.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string updateQuery = "UPDATE tblAccounts SET user_password = @pass, user_role = @role, full_name = @name, position = @pos WHERE employee_id = @id";

                using (SqlConnection updateConn = new SqlConnection(conn.ConnectionString))
                {
                    updateConn.Open();
                    using (SqlCommand cmd = new SqlCommand(updateQuery, updateConn))
                    {
                        cmd.Parameters.AddWithValue("@pass", tbPassE.Text);
                        cmd.Parameters.AddWithValue("@role", tbLevelE.Text);
                        cmd.Parameters.AddWithValue("@name", tbNameE.Text);
                        cmd.Parameters.AddWithValue("@pos", tbPositioE.Text);

                        cmd.Parameters.AddWithValue("@id", employeeId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Employee updated successfully!", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            FillDataEmployees();
                            ClearInputFieldsE();
                        }
                        else
                        {
                            MessageBox.Show("Employee not found (ID does not exist) to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btDeleteE_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbIDE.Text) || !int.TryParse(tbIDE.Text, out int employeeId))
            {
                MessageBox.Show("Please select the employee to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete employee ID " + employeeId + "?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    string deleteQuery = "DELETE FROM tblAccounts WHERE employee_id = @id";

                    using (SqlConnection deleteConn = new SqlConnection(conn.ConnectionString))
                    {
                        deleteConn.Open();
                        using (SqlCommand cmd = new SqlCommand(deleteQuery, deleteConn))
                        {
                            cmd.Parameters.AddWithValue("@id", employeeId);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Employee deleted successfully!", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                FillDataEmployees();
                                ClearInputFieldsE();
                            }
                            else
                            {
                                MessageBox.Show("Employee not found (ID does not exist) to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Deletion error: " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void tbRefreshE_Click(object sender, EventArgs e)
        {
            ClearInputFieldsE();
            tbUserE.Focus();
        }
        private void btOutE_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void btAddE_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbUserE.Text) || string.IsNullOrEmpty(tbPassE.Text) || string.IsNullOrEmpty(tbNameE.Text))
            {
                MessageBox.Show("Name, Username, and Password cannot be left blank!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int count = 0;
                using (SqlConnection checkConn = new SqlConnection(conn.ConnectionString))
                {
                    checkConn.Open();
                    string checkQuery = "SELECT COUNT(username) FROM tblAccounts WHERE username = @user";
                    using (SqlCommand cmdCheck = new SqlCommand(checkQuery, checkConn))
                    {
                        cmdCheck.Parameters.AddWithValue("@user", tbUserE.Text);
                        count = (int)cmdCheck.ExecuteScalar();
                    }
                }

                if (count > 0)
                {
                    MessageBox.Show("Username already exists. Please choose a different Username.", "Duplication Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string insertQuery = "INSERT INTO tblAccounts (username, user_password, user_role, full_name, position) VALUES (@user, @pass, @role, @name, @pos)";

                using (SqlConnection insertConn = new SqlConnection(conn.ConnectionString))
                {
                    insertConn.Open();
                    using (SqlCommand cmd = new SqlCommand(insertQuery, insertConn))
                    {
                        cmd.Parameters.AddWithValue("@user", tbUserE.Text);
                        cmd.Parameters.AddWithValue("@pass", tbPassE.Text);
                        cmd.Parameters.AddWithValue("@role", tbLevelE.Text);
                        cmd.Parameters.AddWithValue("@name", tbNameE.Text);
                        cmd.Parameters.AddWithValue("@pos", tbPositioE.Text);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Employee added successfully!", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FillDataEmployees();
                ClearInputFieldsE();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insertion error: " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvEmployee_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvEmployee.Rows.Count - 1)
            {
                DataGridViewRow row = this.dgvEmployee.Rows[e.RowIndex];

                tbIDE.Text = row.Cells["employee_id"].Value.ToString();
                tbUserE.Text = row.Cells["username"].Value.ToString();
                tbPassE.Text = row.Cells["user_password"].Value.ToString();
                tbLevelE.Text = row.Cells["user_role"].Value.ToString();
                tbNameE.Text = row.Cells["full_name"].Value.ToString();
                tbPositioE.Text = row.Cells["position"].Value.ToString();

                tbIDE.ReadOnly = true;
                tbUserE.ReadOnly = true;
            }
        }

        // MANAGE CUSTOMER
        public void FillDataCustomers()
        {
            if(dgvCustomer == null)
    {
                return;
            }
            try
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                string query = "SELECT customer_id, customer_name, customer_phone, customer_address, customer_email FROM tblCustomers";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                conn.Close();

                dgvCustomer.DataSource = dt;

                if (dgvCustomer.Columns.Contains("customer_id"))
                {
                    dgvCustomer.Columns["customer_id"].HeaderText = "ID";
                    dgvCustomer.Columns["customer_id"].ReadOnly = true;
                }
                if (dgvCustomer.Columns.Contains("customer_name")) dgvCustomer.Columns["customer_name"].HeaderText = "Customer Name";
                if (dgvCustomer.Columns.Contains("customer_phone")) dgvCustomer.Columns["customer_phone"].HeaderText = "Phone";
                if (dgvCustomer.Columns.Contains("customer_address")) dgvCustomer.Columns["customer_address"].HeaderText = "Address";
                if (dgvCustomer.Columns.Contains("customer_email")) dgvCustomer.Columns["customer_email"].HeaderText = "Email";

            }
            catch (Exception ex)
            {
                MessageBox.Show("CUSTOMER DATA LOAD ERROR: " + ex.Message, "Connection/Query Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
        private void dgvCustomer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvCustomer.Rows.Count - 1)
            {
                DataGridViewRow row = this.dgvCustomer.Rows[e.RowIndex];

                tbIDC.Text = row.Cells["customer_id"].Value.ToString();
                tbNameC.Text = row.Cells["customer_name"].Value.ToString();
                tbPhoneC.Text = row.Cells["customer_phone"].Value.ToString();
                tbAddressC.Text = row.Cells["customer_address"].Value.ToString();
                tbEmailC.Text = row.Cells["customer_email"].Value.ToString();

                tbIDC.ReadOnly = true;
            }
        }
        public void ClearInputFieldsC()
        {
            tbIDC.Text = "";
            tbNameC.Clear();
            tbPhoneC.Clear();
            tbAddressC.Clear();
            tbEmailC.Clear();
            tbIDC.ReadOnly = true;
        }
        private void btAddC_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbNameC.Text))
            {
                MessageBox.Show("Customer Name cannot be empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string insertQuery = "INSERT INTO tblCustomers (customer_name, customer_phone, customer_address, customer_email) VALUES (@name, @phone, @addr, @email)";

                using (SqlConnection insertConn = new SqlConnection(conn.ConnectionString))
                {
                    insertConn.Open();
                    using (SqlCommand cmd = new SqlCommand(insertQuery, insertConn))
                    {
                        cmd.Parameters.AddWithValue("@name", tbNameC.Text);

                        cmd.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(tbPhoneC.Text) ? (object)DBNull.Value : tbPhoneC.Text);
                        cmd.Parameters.AddWithValue("@addr", string.IsNullOrEmpty(tbAddressC.Text) ? (object)DBNull.Value : tbAddressC.Text);
                        cmd.Parameters.AddWithValue("@email", string.IsNullOrEmpty(tbEmailC.Text) ? (object)DBNull.Value : tbEmailC.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Customer added successfully!", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FillDataCustomers();
                ClearInputFieldsC();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insertion error: " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btUpdateC_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbIDC.Text) || !int.TryParse(tbIDC.Text, out int customerId))
            {
                MessageBox.Show("Please select the customer to update!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(tbNameC.Text))
            {
                MessageBox.Show("Customer Name cannot be empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string updateQuery = "UPDATE tblCustomers SET customer_name = @name, customer_phone = @phone, customer_address = @addr, customer_email = @email WHERE customer_id = @id";

                using (SqlConnection updateConn = new SqlConnection(conn.ConnectionString))
                {
                    updateConn.Open();
                    using (SqlCommand cmd = new SqlCommand(updateQuery, updateConn))
                    {
                        cmd.Parameters.AddWithValue("@name", tbNameC.Text);
                        cmd.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(tbPhoneC.Text) ? (object)DBNull.Value : tbPhoneC.Text);
                        cmd.Parameters.AddWithValue("@addr", string.IsNullOrEmpty(tbAddressC.Text) ? (object)DBNull.Value : tbAddressC.Text);
                        cmd.Parameters.AddWithValue("@email", string.IsNullOrEmpty(tbEmailC.Text) ? (object)DBNull.Value : tbEmailC.Text);

                        cmd.Parameters.AddWithValue("@id", customerId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Customer updated successfully!", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            FillDataCustomers();
                            ClearInputFieldsC();
                        }
                        else
                        {
                            MessageBox.Show("Customer not found to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btDeleteC_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbIDC.Text) || !int.TryParse(tbIDC.Text, out int customerId))
            {
                MessageBox.Show("Please select the customer to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete customer ID " + customerId + "?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    string deleteQuery = "DELETE FROM tblCustomers WHERE customer_id = @id";

                    using (SqlConnection deleteConn = new SqlConnection(conn.ConnectionString))
                    {
                        deleteConn.Open();
                        using (SqlCommand cmd = new SqlCommand(deleteQuery, deleteConn))
                        {
                            cmd.Parameters.AddWithValue("@id", customerId);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Customer deleted successfully!", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                FillDataCustomers();
                                ClearInputFieldsC();
                            }
                            else
                            {
                                MessageBox.Show("Customer not found to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Deletion error: Customer may have related orders. " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btRefreshC_Click(object sender, EventArgs e)
        {
            ClearInputFieldsC();
            FillDataCustomers();
        }
        private void btOutC_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // MANAGE SUPPLIER
        public void FillDataSuppliers()
        {
            if (CurrentUserRole.ToLower() == "sale")
                return;
            if (dgvSupplier == null)
            {
                return;
            }
            try
            {
                string query = "SELECT supplier_id, supplier_name, supplier_address, supplier_email FROM tblSuppliers";

                using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvSupplier.DataSource = dt;
                    if (dgvSupplier.Columns.Contains("supplier_id"))
                    {
                        dgvSupplier.Columns["supplier_id"].HeaderText = "ID";
                        dgvSupplier.Columns["supplier_id"].ReadOnly = true;
                    }

                    if (dgvSupplier.Columns.Contains("supplier_id")) dgvSupplier.Columns["supplier_id"].HeaderText = "ID";
                    if (dgvSupplier.Columns.Contains("supplier_name")) dgvSupplier.Columns["supplier_name"].HeaderText = "Supplier Name";
                    if (dgvSupplier.Columns.Contains("supplier_address")) dgvSupplier.Columns["supplier_address"].HeaderText = "Address";
                    if (dgvSupplier.Columns.Contains("supplier_email")) dgvSupplier.Columns["supplier_email"].HeaderText = "Email";

                    dgvSupplier.Columns["supplier_id"].ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SUPPLIER DATA LOAD ERROR: " + ex.Message, "Connection/Query Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void ClearInputFieldsS()
        {
            tbIDS.Text = "";
            tbNameS.Text = "";
            tbAddressS.Text = "";
            tbEmailS.Text = "";
            tbIDS.ReadOnly = false;
        }
        private void btAddS_Click(object sender, EventArgs e)
        {
            string supplierName = tbNameS.Text.Trim();
            string supplierAddress = tbAddressS.Text.Trim();
            string supplierEmail = tbEmailS.Text.Trim();

            if (string.IsNullOrEmpty(supplierName) || string.IsNullOrEmpty(supplierAddress))
            {
                MessageBox.Show("Please enter the Supplier Name and Address!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM tblSuppliers WHERE supplier_name = @name";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@name", supplierName);
                int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (existingCount > 0)
                {
                    MessageBox.Show("This Supplier already exists!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    string insertQuery =
                        "INSERT INTO tblSuppliers (supplier_name, supplier_address, supplier_email) " +
                        "VALUES (@name, @address, @email)";

                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@name", supplierName);
                    insertCmd.Parameters.AddWithValue("@address", supplierAddress);
                    insertCmd.Parameters.AddWithValue("@email", supplierEmail);

                    insertCmd.ExecuteNonQuery();

                    MessageBox.Show("New Supplier added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    FillDataSuppliers();

                    tbIDS.Clear();
                    tbNameS.Clear();
                    tbAddressS.Clear();
                    tbEmailS.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding Supplier: " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
        private void btUpdateS_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbIDS.Text) || !int.TryParse(tbIDS.Text, out int supplierId))
            {
                MessageBox.Show("Please select the supplier to update!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(tbNameS.Text))
            {
                MessageBox.Show("Supplier Name cannot be empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string updateQuery = "UPDATE tblSuppliers SET supplier_name = @name, supplier_address = @addr, supplier_email = @email WHERE supplier_id = @id";

                using (SqlConnection updateConn = new SqlConnection(conn.ConnectionString))
                {
                    updateConn.Open();
                    using (SqlCommand cmd = new SqlCommand(updateQuery, updateConn))
                    {
                        cmd.Parameters.AddWithValue("@name", tbNameS.Text);
                        cmd.Parameters.AddWithValue("@addr", string.IsNullOrEmpty(tbAddressS.Text) ? (object)DBNull.Value : tbAddressS.Text);
                        cmd.Parameters.AddWithValue("@email", string.IsNullOrEmpty(tbEmailS.Text) ? (object)DBNull.Value : tbEmailS.Text);

                        cmd.Parameters.AddWithValue("@id", supplierId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Supplier updated successfully!", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            FillDataSuppliers();
                            ClearInputFieldsS();
                        }
                        else
                        {
                            MessageBox.Show("Supplier not found to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btDeleteS_Click(object sender, EventArgs e)
        {
            if (dgvSupplier.CurrentRow == null || dgvSupplier.CurrentRow.Index == dgvSupplier.Rows.Count - 1)
            {
                MessageBox.Show("Please select the supplier to delete!", "Warning",
                                         MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int supplierId = Convert.ToInt32(dgvSupplier.CurrentRow.Cells["supplier_id"].Value);

                DialogResult dialogResult = MessageBox.Show($"Are you sure you want to delete Supplier ID {supplierId}?",
                                                         "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    using (SqlConnection deleteConn = new SqlConnection(conn.ConnectionString))
                    {
                        deleteConn.Open();
                        string deleteQuery = "DELETE FROM tblSuppliers WHERE supplier_id = @id";

                        using (SqlCommand cmd = new SqlCommand(deleteQuery, deleteConn))
                        {
                            cmd.Parameters.AddWithValue("@id", supplierId);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Supplier deleted successfully!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                FillDataSuppliers();
                                ClearInputFieldsS();
                            }
                            else
                            {
                                MessageBox.Show("Supplier not found to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL ERROR: The supplier may have related products or data. " + ex.Message, "Deletion Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btRefreshS_Click(object sender, EventArgs e)
        {
            ClearInputFieldsS();
            FillDataSuppliers();
        }
        private void btOutS_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void dgvSupplier_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvSupplier.Rows.Count - 1)
            {
                DataGridViewRow row = this.dgvSupplier.Rows[e.RowIndex];

                tbIDS.Text = row.Cells["supplier_id"].Value.ToString();
                tbNameS.Text = row.Cells["supplier_name"].Value.ToString();
                tbAddressS.Text = row.Cells["supplier_address"].Value.ToString();
                tbEmailS.Text = row.Cells["supplier_email"].Value.ToString();

                tbIDS.ReadOnly = true;
                dgvSupplier.CurrentCell = row.Cells[0];
            }
            else
            {
                ClearInputFieldsS();
            }
        }

        // MANAGE ODER
        void LoadOrder()
        {
            string query = @"
            SELECT 
            O.order_id AS [ID], 
            C.customer_name AS [Customer Name], 
            O.order_date AS [Order Date], 
            O.total_amount AS [Total Amount],
            O.customer_id
            FROM tblOrders O
            JOIN tblCustomers C ON O.customer_id = C.customer_id
            ORDER BY O.order_id DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvOrder.DataSource = dt;

            if (dgvOrder.Columns.Contains("Total Amount"))
            {
                dgvOrder.Columns["Total Amount"].DefaultCellStyle.Format = "N0";
            }

            if (dgvOrder.Columns.Contains("customer_id"))
            {
                dgvOrder.Columns["customer_id"].Visible = false;
            }
        }
        public void FillDataOrders()
        {
            try
            {
                string query = @"
                SELECT 
                O.order_id AS [ID], 
                C.customer_name AS [Customer Name], 
                O.order_date AS [Order Date], 
                O.total_amount AS [Total Amount],
                O.customer_id
                FROM tblOrders O
                JOIN tblCustomers C ON O.customer_id = C.customer_id
                ORDER BY O.order_id DESC";

                if (conn.State == ConnectionState.Closed) conn.Open();

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable dtOrder = new DataTable();
                    adapter.Fill(dtOrder);

                    dgvOrder.DataSource = dtOrder;
                    if (dgvOrder.Columns.Contains("Total Amount"))
                    {
                        dgvOrder.Columns["Total Amount"].DefaultCellStyle.Format = "N0";
                    }
                    if (dgvOrder.Columns.Contains("customer_id")) dgvOrder.Columns["customer_id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR LOADING ORDER LIST: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        private int GetCustomerIdByName(string customerName)
        {
            string query = "SELECT customer_id FROM tblCustomers WHERE customer_name = @name";
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@name", customerName);
                conn.Open();
                object result = cmd.ExecuteScalar();
                conn.Close();

                return (result != null) ? Convert.ToInt32(result) : -1;
            }
        }
        public void FillOrderDetails(int orderId)
        {
            string query = @"
            SELECT 
            P.product_name AS [Product], 
            OD.quantity AS [Quantity], 
            OD.price_per_unit AS [Unit Price], 
            (OD.quantity * OD.price_per_unit) AS [Subtotal]
            FROM tblOrderDetails OD
            JOIN tblProducts P ON OD.product_id = P.product_id
            WHERE OD.order_id = @id";

            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", orderId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvPayment.DataSource = dt;

                if (dgvPayment.Columns.Contains("Unit Price")) dgvPayment.Columns["Unit Price"].DefaultCellStyle.Format = "N0";
                if (dgvPayment.Columns.Contains("Subtotal")) dgvPayment.Columns["Subtotal"].DefaultCellStyle.Format = "N0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR LOADING ORDER DETAILS: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        private void btAddO_Click(object sender, EventArgs e)
        {
            string customerName = tbProductP.Text.Trim();
            string amountText = tbAmountO.Text.Trim().Replace(",", "").Replace(".", ""); 

            if (string.IsNullOrEmpty(customerName) || string.IsNullOrEmpty(amountText))
            {
                MessageBox.Show("Please enter both Customer Name and Total Amount!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(amountText, out decimal totalAmount))
            {
                MessageBox.Show("Invalid Total Amount.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                conn.Open();
                int customerId = 0;

                string getCustomerIdQuery = "SELECT customer_id FROM tblCustomers WHERE customer_name = @name";
                SqlCommand getCustomerCmd = new SqlCommand(getCustomerIdQuery, conn);
                getCustomerCmd.Parameters.AddWithValue("@name", customerName);
                object result = getCustomerCmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    customerId = Convert.ToInt32(result);
                }

                if (customerId == 0)
                {
                    string insertCustomerQuery = "INSERT INTO tblCustomers (customer_name) VALUES (@name); SELECT SCOPE_IDENTITY();";
                    SqlCommand insertCustomerCmd = new SqlCommand(insertCustomerQuery, conn);
                    insertCustomerCmd.Parameters.AddWithValue("@name", customerName);

                    customerId = Convert.ToInt32(insertCustomerCmd.ExecuteScalar());

                    MessageBox.Show("New customer '" + customerName + "' has been added to the system.", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                string insertOrderQuery = "INSERT INTO tblOrders (customer_id, order_date, total_amount) VALUES (@custId, GETDATE(), @amount)";
                SqlCommand insertCmd = new SqlCommand(insertOrderQuery, conn);

                insertCmd.Parameters.AddWithValue("@custId", customerId);
                insertCmd.Parameters.AddWithValue("@amount", totalAmount);

                insertCmd.ExecuteNonQuery();
                MessageBox.Show("New Order added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                FillDataOrders();

                tbIDO.Clear();
                tbProductP.Clear();
                tbAmountO.Clear();
                tbDateO.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding Order: " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        private void btUpdateO_Click(object sender, EventArgs e)
        {
            int cusId = GetCustomerIdByName(tbProductP.Text);

            if (cusId == -1)
            {
                MessageBox.Show("Tên khách hàng không tồn tại!");
                return;
            }

            string query = "UPDATE tblOrders SET customer_id = @cus, total_amount = @amount WHERE order_id = @id";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@cus", cusId);
            cmd.Parameters.AddWithValue("@amount", tbAmountO.Text);
            cmd.Parameters.AddWithValue("@id", tbIDO.Text);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Updated Successfully!");
            FillDataOrders();
        }
        private void tbDeleteO_Click(object sender, EventArgs e)
        {
            DialogResult d = MessageBox.Show("Delete this order?", "Confirm", MessageBoxButtons.YesNo);

            if (d == DialogResult.Yes)
            {
                string query = "DELETE FROM tblOrders WHERE order_id=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", tbIDO.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Deleted Successfully!");
                LoadOrder();
            }
        }
        private void btRefreshO_Click(object sender, EventArgs e)
        {
            LoadOrder();
            tbIDO.Clear();
            tbDateO.Clear();
            tbAmountO.Clear();
            tbProductP.Clear();
            dgvPayment.DataSource = null;
        }
        private void tbOut_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void dgvOder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvOrder.Rows[e.RowIndex];
                tbIDO.Text = row.Cells["ID"].Value.ToString();
                tbProductP.Text = row.Cells["Customer Name"].Value.ToString();
                tbDateO.Text = row.Cells["Order Date"].Value.ToString();
                tbAmountO.Text = row.Cells["Total Amount"].Value.ToString();
                if (!string.IsNullOrEmpty(tbIDO.Text.Trim()) && int.TryParse(tbIDO.Text, out int orderId))
                {
                    FillOrderDetails(orderId);
                }
                else
                {
                    dgvPayment.DataSource = null;
                }
            }
        }
        private void ManageOrder_Click(object sender, EventArgs e)
        {
            LoadOrder();
        }
        private void button9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // MANAGE PAYMENT
        public void LoadPayments()
        {
            try
            {
                string query = @"
                SELECT 
                    P.payment_id AS [ID], 
                    P.order_id AS [Order ID],
                    C.customer_name AS [Customer Name],
                    P.amount AS [Amount],
                    P.payment_date AS [Payment Date],
                    P.payment_method AS [Method]
                FROM tblPayments P
                JOIN tblOrders O ON P.order_id = O.order_id
                JOIN tblCustomers C ON O.customer_id = C.customer_id
                ORDER BY P.payment_id DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvPayment.DataSource = dt;

                if (dgvPayment.Columns.Contains("Amount"))
                {
                    dgvPayment.Columns["Amount"].DefaultCellStyle.Format = "N0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR LOADING PAYMENT LIST: " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void LoadOrderComboBox()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                string query = "SELECT order_id FROM tblOrders ORDER BY order_id DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dtOrders = new DataTable();
                da.Fill(dtOrders);

                cbOrderP.DataSource = dtOrders;
                cbOrderP.DisplayMember = "order_id";
                cbOrderP.ValueMember = "order_id";
                cbOrderP.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR LOADING ORDER LIST: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        public void LoadPaymentMethodComboBox()
        {
            DataTable dtMethods = new DataTable();
            dtMethods.Columns.Add("Method", typeof(string));

            dtMethods.Rows.Add("Bank Transfer");
            dtMethods.Rows.Add("Cash");
            dtMethods.Rows.Add("Credit Card");

            cbPayment.DataSource = dtMethods;
            cbPayment.DisplayMember = "Method";
            cbPayment.ValueMember = "Method";
            cbPayment.SelectedIndex = -1;
        }
        private void ClearPaymentInputs()
        {
            tbIDP.Clear();
            tbDateP.Clear();
            tbAmountP.Clear();
            cbOrderP.SelectedIndex = -1;
            cbPayment.SelectedIndex = -1;
        }
        private void dgvPayment_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvPayment.Rows.Count - 1)
            {
                DataGridViewRow row = dgvPayment.Rows[e.RowIndex];

                tbIDP.Text = row.Cells["ID"].Value.ToString();

                cbOrderP.SelectedValue = row.Cells["Order ID"].Value;

                cbPayment.SelectedValue = row.Cells["Method"].Value;

                if (row.Cells["Payment Date"].Value != DBNull.Value)
                {
                    tbDateP.Text = Convert.ToDateTime(row.Cells["Payment Date"].Value).ToShortDateString();
                }

                tbAmountP.Text = row.Cells["Amount"].Value.ToString();
            }
        }
        private void btNameP_Click(object sender, EventArgs e)
        {
            if (cbOrderP.SelectedValue == null || cbPayment.SelectedValue == null || string.IsNullOrEmpty(tbAmountP.Text))
            {
                MessageBox.Show("Please select Order ID, Method, and enter Amount!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(tbAmountP.Text.Trim().Replace(",", "").Replace(".", ""), out decimal amount))
            {
                MessageBox.Show("Invalid amount format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int orderId = Convert.ToInt32(cbOrderP.SelectedValue);
            string paymentMethod = cbPayment.SelectedValue.ToString();

            DateTime paymentDate = DateTime.Now;
            if (!string.IsNullOrEmpty(tbDateP.Text) && DateTime.TryParse(tbDateP.Text, out DateTime parsedDate))
            {
                paymentDate = parsedDate;
            }

            try
            {
                string insertQuery = @"
                INSERT INTO tblPayments (order_id, amount, payment_method, payment_date) 
                VALUES (@orderId, @amount, @method, @date)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    cmd.Parameters.AddWithValue("@amount", amount);
                    cmd.Parameters.AddWithValue("@method", paymentMethod);
                    cmd.Parameters.AddWithValue("@date", paymentDate);

                    if (conn.State == ConnectionState.Closed) conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("New Payment added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadPayments();
                ClearPaymentInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding Payment: " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        private void btUpdateP_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbIDP.Text) || !int.TryParse(tbIDP.Text, out int paymentId))
            {
                MessageBox.Show("Please select a Payment to update!", "Warning");
                return;
            }

            if (cbOrderP.SelectedValue == null || cbPayment.SelectedValue == null || string.IsNullOrEmpty(tbAmountP.Text))
            {
                MessageBox.Show("Please select Order ID, Method, and enter Amount!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(tbAmountP.Text.Trim().Replace(",", "").Replace(".", ""), out decimal amount))
            {
                MessageBox.Show("Invalid amount format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            try
            {
                int orderId = Convert.ToInt32(cbOrderP.SelectedValue);
                string paymentMethod = cbPayment.SelectedValue.ToString();
                DateTime paymentDate = DateTime.Parse(tbDateP.Text);

                string updateQuery = @"
                UPDATE tblPayments 
                SET order_id = @orderId, amount = @amount, payment_method = @method, payment_date = @date
                WHERE payment_id = @id";

                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@id", paymentId);
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    cmd.Parameters.AddWithValue("@amount", amount);
                    cmd.Parameters.AddWithValue("@method", paymentMethod);
                    cmd.Parameters.AddWithValue("@date", paymentDate);

                    if (conn.State == ConnectionState.Closed) conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Payment updated successfully!", "Success");

                LoadPayments();
                ClearPaymentInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating Payment: " + ex.Message, "SQL Error");
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        private void tbDeleteP_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbIDP.Text) || !int.TryParse(tbIDP.Text, out int paymentId))
            {
                MessageBox.Show("Please select a Payment to delete!", "Warning");
                return;
            }

            DialogResult d = MessageBox.Show($"Are you sure you want to delete Payment ID {paymentId}?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (d == DialogResult.Yes)
            {
                try
                {
                    string deleteQuery = "DELETE FROM tblPayments WHERE payment_id=@id";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", paymentId);

                        if (conn.State == ConnectionState.Closed) conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Payment deleted successfully!", "Success");

                    LoadPayments();
                    ClearPaymentInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting Payment: " + ex.Message, "SQL Error");
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }
        public void InitializePaymentManagement()
        {
            LoadOrderComboBox();
            LoadPaymentMethodComboBox();
            LoadPayments();
            ClearPaymentInputs();
        }
        private void tbRefreshP_Click(object sender, EventArgs e)
        {
            LoadPayments();
            ClearPaymentInputs();
        }
        private void btlo_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

