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
    public partial class Warehouse_Dashboard : Form
    {
        private SqlConnection conn;
        private string CurrentUserRole;
        private string CurrentUserName;

        public Warehouse_Dashboard(string role, string fullName)
        {
            InitializeComponent();
            CurrentUserRole = role;
            CurrentUserName = fullName;

            conn = new SqlConnection(@"Server=LAPTOP-MR3C34UC\SQLEXPRESS01;Database=SE08203_ProductManagement;Integrated Security=True;");

            this.Text = $"Warehouse Dashboard - Welcome, {fullName}";

            if (CurrentUserRole.ToLower() != "warehouse")
            {
                MessageBox.Show("Access denied! You are not a warehouse user.", "Permission Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            FillDataProducts();
        }
        private void ApplyAccessRights()
        {
            if (CurrentUserRole != "warehouse")
            {
                MessageBox.Show("You do not have permission to access Warehouse Dashboard!", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                foreach (Control c in this.Controls)
                {
                    if (c is Button)
                        c.Enabled = false;
                }
            }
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
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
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
        public void ClearData()
        {
            tbID.Text = "";
            tbName.Clear();
            tbQuanity.Clear();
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
        private void dgvProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
        private void Warehouse_Dashboard_Load(object sender, EventArgs e)
        {
            FillDataProducts();
            FillDataSuppliers();
        }
        public void FillDataSuppliers()
        {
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
        private void dgvSupplier_CellContentClick(object sender, DataGridViewCellEventArgs e)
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

                // Check if supplier already exists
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
                    // INSERT without supplier_id (IDENTITY auto-increments)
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

        private void btlo_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
