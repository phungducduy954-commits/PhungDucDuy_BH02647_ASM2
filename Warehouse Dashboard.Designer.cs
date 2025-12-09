namespace CODEDEMOASM
{
    partial class Warehouse_Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.Home = new System.Windows.Forms.TabPage();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.ManageProduct = new System.Windows.Forms.TabPage();
            this.label6 = new System.Windows.Forms.Label();
            this.dgvProduct = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbCategory = new System.Windows.Forms.ComboBox();
            this.cbSupplier = new System.Windows.Forms.ComboBox();
            this.btUpdate = new System.Windows.Forms.Button();
            this.btRefresh = new System.Windows.Forms.Button();
            this.btDelete = new System.Windows.Forms.Button();
            this.btName = new System.Windows.Forms.Button();
            this.tbName = new System.Windows.Forms.TextBox();
            this.tbQuanity = new System.Windows.Forms.TextBox();
            this.tbID = new System.Windows.Forms.TextBox();
            this.ManageSupplier = new System.Windows.Forms.TabPage();
            this.label22 = new System.Windows.Forms.Label();
            this.tbIDS = new System.Windows.Forms.TextBox();
            this.tbAddressS = new System.Windows.Forms.TextBox();
            this.tbEmailS = new System.Windows.Forms.TextBox();
            this.tbNameS = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.btUpdateS = new System.Windows.Forms.Button();
            this.btDeleteS = new System.Windows.Forms.Button();
            this.btRefreshS = new System.Windows.Forms.Button();
            this.btOutS = new System.Windows.Forms.Button();
            this.dgvSupplier = new System.Windows.Forms.DataGridView();
            this.btAddS = new System.Windows.Forms.Button();
            this.label24 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.Logout = new System.Windows.Forms.TabPage();
            this.btlo = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.Home.SuspendLayout();
            this.ManageProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduct)).BeginInit();
            this.ManageSupplier.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupplier)).BeginInit();
            this.Logout.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.Home);
            this.tabControl1.Controls.Add(this.ManageProduct);
            this.tabControl1.Controls.Add(this.ManageSupplier);
            this.tabControl1.Controls.Add(this.Logout);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(870, 582);
            this.tabControl1.TabIndex = 1;
            // 
            // Home
            // 
            this.Home.Controls.Add(this.lblWelcome);
            this.Home.Location = new System.Drawing.Point(4, 25);
            this.Home.Name = "Home";
            this.Home.Padding = new System.Windows.Forms.Padding(3);
            this.Home.Size = new System.Drawing.Size(792, 421);
            this.Home.TabIndex = 0;
            this.Home.Text = "Home";
            this.Home.UseVisualStyleBackColor = true;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblWelcome.Location = new System.Drawing.Point(159, 168);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(173, 42);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome";
            // 
            // ManageProduct
            // 
            this.ManageProduct.Controls.Add(this.label6);
            this.ManageProduct.Controls.Add(this.dgvProduct);
            this.ManageProduct.Controls.Add(this.label5);
            this.ManageProduct.Controls.Add(this.label4);
            this.ManageProduct.Controls.Add(this.label3);
            this.ManageProduct.Controls.Add(this.label2);
            this.ManageProduct.Controls.Add(this.label1);
            this.ManageProduct.Controls.Add(this.cbCategory);
            this.ManageProduct.Controls.Add(this.cbSupplier);
            this.ManageProduct.Controls.Add(this.btUpdate);
            this.ManageProduct.Controls.Add(this.btRefresh);
            this.ManageProduct.Controls.Add(this.btDelete);
            this.ManageProduct.Controls.Add(this.btName);
            this.ManageProduct.Controls.Add(this.tbName);
            this.ManageProduct.Controls.Add(this.tbQuanity);
            this.ManageProduct.Controls.Add(this.tbID);
            this.ManageProduct.Location = new System.Drawing.Point(4, 25);
            this.ManageProduct.Name = "ManageProduct";
            this.ManageProduct.Size = new System.Drawing.Size(862, 553);
            this.ManageProduct.TabIndex = 4;
            this.ManageProduct.Text = "Manage Product";
            this.ManageProduct.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label6.Location = new System.Drawing.Point(282, 259);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(195, 32);
            this.label6.TabIndex = 37;
            this.label6.Text = "List of Product";
            // 
            // dgvProduct
            // 
            this.dgvProduct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProduct.Location = new System.Drawing.Point(28, 307);
            this.dgvProduct.Name = "dgvProduct";
            this.dgvProduct.RowHeadersWidth = 51;
            this.dgvProduct.RowTemplate.Height = 24;
            this.dgvProduct.Size = new System.Drawing.Size(794, 244);
            this.dgvProduct.TabIndex = 23;
            this.dgvProduct.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProduct_CellContentClick);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(66, 89);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 16);
            this.label5.TabIndex = 36;
            this.label5.Text = "Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(66, 142);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 16);
            this.label4.TabIndex = 35;
            this.label4.Text = "Quantiny";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(481, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 16);
            this.label3.TabIndex = 34;
            this.label3.Text = "Category";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(481, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 16);
            this.label2.TabIndex = 33;
            this.label2.Text = "Supplier";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(66, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 16);
            this.label1.TabIndex = 32;
            this.label1.Text = "ID";
            // 
            // cbCategory
            // 
            this.cbCategory.FormattingEnabled = true;
            this.cbCategory.Location = new System.Drawing.Point(549, 34);
            this.cbCategory.Name = "cbCategory";
            this.cbCategory.Size = new System.Drawing.Size(121, 24);
            this.cbCategory.TabIndex = 31;
            // 
            // cbSupplier
            // 
            this.cbSupplier.FormattingEnabled = true;
            this.cbSupplier.Location = new System.Drawing.Point(549, 84);
            this.cbSupplier.Name = "cbSupplier";
            this.cbSupplier.Size = new System.Drawing.Size(121, 24);
            this.cbSupplier.TabIndex = 30;
            // 
            // btUpdate
            // 
            this.btUpdate.BackColor = System.Drawing.Color.LightGray;
            this.btUpdate.Location = new System.Drawing.Point(230, 196);
            this.btUpdate.Name = "btUpdate";
            this.btUpdate.Size = new System.Drawing.Size(111, 45);
            this.btUpdate.TabIndex = 29;
            this.btUpdate.Text = "Update";
            this.btUpdate.UseVisualStyleBackColor = false;
            this.btUpdate.Click += new System.EventHandler(this.btUpdate_Click);
            // 
            // btRefresh
            // 
            this.btRefresh.BackColor = System.Drawing.Color.LightGray;
            this.btRefresh.Location = new System.Drawing.Point(605, 196);
            this.btRefresh.Name = "btRefresh";
            this.btRefresh.Size = new System.Drawing.Size(111, 45);
            this.btRefresh.TabIndex = 28;
            this.btRefresh.Text = "Refresh";
            this.btRefresh.UseVisualStyleBackColor = false;
            this.btRefresh.Click += new System.EventHandler(this.btRefresh_Click);
            // 
            // btDelete
            // 
            this.btDelete.BackColor = System.Drawing.Color.LightGray;
            this.btDelete.Location = new System.Drawing.Point(418, 196);
            this.btDelete.Name = "btDelete";
            this.btDelete.Size = new System.Drawing.Size(111, 45);
            this.btDelete.TabIndex = 27;
            this.btDelete.Text = "Delete";
            this.btDelete.UseVisualStyleBackColor = false;
            this.btDelete.Click += new System.EventHandler(this.btDelete_Click);
            // 
            // btName
            // 
            this.btName.BackColor = System.Drawing.Color.LightGray;
            this.btName.Location = new System.Drawing.Point(48, 196);
            this.btName.Name = "btName";
            this.btName.Size = new System.Drawing.Size(111, 45);
            this.btName.TabIndex = 26;
            this.btName.Text = "Add Name";
            this.btName.UseVisualStyleBackColor = false;
            this.btName.Click += new System.EventHandler(this.btName_Click);
            // 
            // tbName
            // 
            this.tbName.Location = new System.Drawing.Point(131, 86);
            this.tbName.Name = "tbName";
            this.tbName.Size = new System.Drawing.Size(173, 22);
            this.tbName.TabIndex = 25;
            // 
            // tbQuanity
            // 
            this.tbQuanity.Location = new System.Drawing.Point(131, 136);
            this.tbQuanity.Name = "tbQuanity";
            this.tbQuanity.Size = new System.Drawing.Size(173, 22);
            this.tbQuanity.TabIndex = 24;
            // 
            // tbID
            // 
            this.tbID.Location = new System.Drawing.Point(131, 35);
            this.tbID.Name = "tbID";
            this.tbID.Size = new System.Drawing.Size(173, 22);
            this.tbID.TabIndex = 22;
            // 
            // ManageSupplier
            // 
            this.ManageSupplier.Controls.Add(this.label22);
            this.ManageSupplier.Controls.Add(this.tbIDS);
            this.ManageSupplier.Controls.Add(this.tbAddressS);
            this.ManageSupplier.Controls.Add(this.tbEmailS);
            this.ManageSupplier.Controls.Add(this.tbNameS);
            this.ManageSupplier.Controls.Add(this.label20);
            this.ManageSupplier.Controls.Add(this.label21);
            this.ManageSupplier.Controls.Add(this.btUpdateS);
            this.ManageSupplier.Controls.Add(this.btDeleteS);
            this.ManageSupplier.Controls.Add(this.btRefreshS);
            this.ManageSupplier.Controls.Add(this.btOutS);
            this.ManageSupplier.Controls.Add(this.dgvSupplier);
            this.ManageSupplier.Controls.Add(this.btAddS);
            this.ManageSupplier.Controls.Add(this.label24);
            this.ManageSupplier.Controls.Add(this.label26);
            this.ManageSupplier.Location = new System.Drawing.Point(4, 25);
            this.ManageSupplier.Name = "ManageSupplier";
            this.ManageSupplier.Size = new System.Drawing.Size(862, 553);
            this.ManageSupplier.TabIndex = 3;
            this.ManageSupplier.Text = "Manage Supplier";
            this.ManageSupplier.UseVisualStyleBackColor = true;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(436, 101);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(41, 16);
            this.label22.TabIndex = 42;
            this.label22.Text = "Email";
            // 
            // tbIDS
            // 
            this.tbIDS.Location = new System.Drawing.Point(101, 47);
            this.tbIDS.Name = "tbIDS";
            this.tbIDS.Size = new System.Drawing.Size(196, 22);
            this.tbIDS.TabIndex = 41;
            // 
            // tbAddressS
            // 
            this.tbAddressS.Location = new System.Drawing.Point(518, 47);
            this.tbAddressS.Name = "tbAddressS";
            this.tbAddressS.Size = new System.Drawing.Size(196, 22);
            this.tbAddressS.TabIndex = 29;
            // 
            // tbEmailS
            // 
            this.tbEmailS.Location = new System.Drawing.Point(518, 95);
            this.tbEmailS.Name = "tbEmailS";
            this.tbEmailS.Size = new System.Drawing.Size(196, 22);
            this.tbEmailS.TabIndex = 28;
            // 
            // tbNameS
            // 
            this.tbNameS.Location = new System.Drawing.Point(101, 95);
            this.tbNameS.Name = "tbNameS";
            this.tbNameS.Size = new System.Drawing.Size(196, 22);
            this.tbNameS.TabIndex = 27;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(22, 50);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(20, 16);
            this.label20.TabIndex = 40;
            this.label20.Text = "ID";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label21.Location = new System.Drawing.Point(334, 212);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(173, 29);
            this.label21.TabIndex = 39;
            this.label21.Text = "List of Supplier";
            // 
            // btUpdateS
            // 
            this.btUpdateS.Location = new System.Drawing.Point(293, 493);
            this.btUpdateS.Name = "btUpdateS";
            this.btUpdateS.Size = new System.Drawing.Size(106, 65);
            this.btUpdateS.TabIndex = 38;
            this.btUpdateS.Text = "Update";
            this.btUpdateS.UseVisualStyleBackColor = true;
            this.btUpdateS.Click += new System.EventHandler(this.btUpdateS_Click);
            // 
            // btDeleteS
            // 
            this.btDeleteS.Location = new System.Drawing.Point(482, 493);
            this.btDeleteS.Name = "btDeleteS";
            this.btDeleteS.Size = new System.Drawing.Size(110, 65);
            this.btDeleteS.TabIndex = 37;
            this.btDeleteS.Text = "Delete";
            this.btDeleteS.UseVisualStyleBackColor = true;
            this.btDeleteS.Click += new System.EventHandler(this.btDeleteS_Click);
            // 
            // btRefreshS
            // 
            this.btRefreshS.Location = new System.Drawing.Point(670, 493);
            this.btRefreshS.Name = "btRefreshS";
            this.btRefreshS.Size = new System.Drawing.Size(104, 65);
            this.btRefreshS.TabIndex = 36;
            this.btRefreshS.Text = "Refresh";
            this.btRefreshS.UseVisualStyleBackColor = true;
            this.btRefreshS.Click += new System.EventHandler(this.btRefreshS_Click);
            // 
            // btOutS
            // 
            this.btOutS.Location = new System.Drawing.Point(773, 37);
            this.btOutS.Name = "btOutS";
            this.btOutS.Size = new System.Drawing.Size(81, 26);
            this.btOutS.TabIndex = 35;
            this.btOutS.Text = "Log Out";
            this.btOutS.UseVisualStyleBackColor = true;
            // 
            // dgvSupplier
            // 
            this.dgvSupplier.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSupplier.Location = new System.Drawing.Point(101, 244);
            this.dgvSupplier.Name = "dgvSupplier";
            this.dgvSupplier.RowHeadersWidth = 51;
            this.dgvSupplier.RowTemplate.Height = 24;
            this.dgvSupplier.Size = new System.Drawing.Size(673, 230);
            this.dgvSupplier.TabIndex = 32;
            this.dgvSupplier.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSupplier_CellContentClick);
            // 
            // btAddS
            // 
            this.btAddS.Location = new System.Drawing.Point(101, 493);
            this.btAddS.Name = "btAddS";
            this.btAddS.Size = new System.Drawing.Size(107, 65);
            this.btAddS.TabIndex = 31;
            this.btAddS.Text = "Add Name";
            this.btAddS.UseVisualStyleBackColor = true;
            this.btAddS.Click += new System.EventHandler(this.btAddS_Click);
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(436, 50);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(58, 16);
            this.label24.TabIndex = 25;
            this.label24.Text = "Address";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(22, 101);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(44, 16);
            this.label26.TabIndex = 23;
            this.label26.Text = "Name";
            // 
            // Logout
            // 
            this.Logout.Controls.Add(this.btlo);
            this.Logout.Location = new System.Drawing.Point(4, 25);
            this.Logout.Name = "Logout";
            this.Logout.Size = new System.Drawing.Size(862, 553);
            this.Logout.TabIndex = 5;
            this.Logout.Text = "Logout";
            this.Logout.UseVisualStyleBackColor = true;
            // 
            // btlo
            // 
            this.btlo.BackColor = System.Drawing.Color.LightGray;
            this.btlo.Location = new System.Drawing.Point(288, 193);
            this.btlo.Name = "btlo";
            this.btlo.Size = new System.Drawing.Size(258, 131);
            this.btlo.TabIndex = 0;
            this.btlo.Text = "LOG OUT";
            this.btlo.UseVisualStyleBackColor = false;
            this.btlo.Click += new System.EventHandler(this.btlo_Click);
            // 
            // Warehouse_Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(870, 582);
            this.Controls.Add(this.tabControl1);
            this.Name = "Warehouse_Dashboard";
            this.Text = "Warehouse_Dashboard";
            this.Load += new System.EventHandler(this.Warehouse_Dashboard_Load);
            this.tabControl1.ResumeLayout(false);
            this.Home.ResumeLayout(false);
            this.Home.PerformLayout();
            this.ManageProduct.ResumeLayout(false);
            this.ManageProduct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduct)).EndInit();
            this.ManageSupplier.ResumeLayout(false);
            this.ManageSupplier.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSupplier)).EndInit();
            this.Logout.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage Home;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.TabPage ManageProduct;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dgvProduct;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbCategory;
        private System.Windows.Forms.ComboBox cbSupplier;
        private System.Windows.Forms.Button btUpdate;
        private System.Windows.Forms.Button btRefresh;
        private System.Windows.Forms.Button btDelete;
        private System.Windows.Forms.Button btName;
        private System.Windows.Forms.TextBox tbName;
        private System.Windows.Forms.TextBox tbQuanity;
        private System.Windows.Forms.TextBox tbID;
        private System.Windows.Forms.TabPage ManageSupplier;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox tbIDS;
        private System.Windows.Forms.TextBox tbAddressS;
        private System.Windows.Forms.TextBox tbEmailS;
        private System.Windows.Forms.TextBox tbNameS;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Button btUpdateS;
        private System.Windows.Forms.Button btDeleteS;
        private System.Windows.Forms.Button btRefreshS;
        private System.Windows.Forms.Button btOutS;
        private System.Windows.Forms.DataGridView dgvSupplier;
        private System.Windows.Forms.Button btAddS;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TabPage Logout;
        private System.Windows.Forms.Button btlo;
    }
}