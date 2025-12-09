namespace CODEDEMOASM
{
    partial class RoleSelectionForm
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
            this.Role = new System.Windows.Forms.TabPage();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.Logout = new System.Windows.Forms.TabPage();
            this.btlo = new System.Windows.Forms.Button();
            this.Home = new System.Windows.Forms.TabPage();
            this.lbwel = new System.Windows.Forms.Label();
            this.btadmin = new System.Windows.Forms.Button();
            this.btsale = new System.Windows.Forms.Button();
            this.btware = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.Role.SuspendLayout();
            this.Logout.SuspendLayout();
            this.Home.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.Home);
            this.tabControl1.Controls.Add(this.Role);
            this.tabControl1.Controls.Add(this.Logout);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 450);
            this.tabControl1.TabIndex = 2;
            // 
            // Role
            // 
            this.Role.Controls.Add(this.btware);
            this.Role.Controls.Add(this.btsale);
            this.Role.Controls.Add(this.btadmin);
            this.Role.Controls.Add(this.lblWelcome);
            this.Role.Location = new System.Drawing.Point(4, 25);
            this.Role.Name = "Role";
            this.Role.Padding = new System.Windows.Forms.Padding(3);
            this.Role.Size = new System.Drawing.Size(792, 421);
            this.Role.TabIndex = 0;
            this.Role.Text = "Role";
            this.Role.UseVisualStyleBackColor = true;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblWelcome.Location = new System.Drawing.Point(159, 168);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(0, 42);
            this.lblWelcome.TabIndex = 0;
            // 
            // Logout
            // 
            this.Logout.Controls.Add(this.btlo);
            this.Logout.Location = new System.Drawing.Point(4, 25);
            this.Logout.Name = "Logout";
            this.Logout.Size = new System.Drawing.Size(792, 421);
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
            // Home
            // 
            this.Home.Controls.Add(this.lbwel);
            this.Home.Location = new System.Drawing.Point(4, 25);
            this.Home.Name = "Home";
            this.Home.Size = new System.Drawing.Size(792, 421);
            this.Home.TabIndex = 6;
            this.Home.Text = "Home";
            this.Home.UseVisualStyleBackColor = true;
            // 
            // lbwel
            // 
            this.lbwel.AutoSize = true;
            this.lbwel.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lbwel.Location = new System.Drawing.Point(104, 175);
            this.lbwel.Name = "lbwel";
            this.lbwel.Size = new System.Drawing.Size(173, 42);
            this.lbwel.TabIndex = 1;
            this.lbwel.Text = "Welcome";
            // 
            // btadmin
            // 
            this.btadmin.Location = new System.Drawing.Point(62, 150);
            this.btadmin.Name = "btadmin";
            this.btadmin.Size = new System.Drawing.Size(180, 97);
            this.btadmin.TabIndex = 1;
            this.btadmin.Text = "Admin Dashboard";
            this.btadmin.UseVisualStyleBackColor = true;
            this.btadmin.Click += new System.EventHandler(this.btadmin_Click);
            // 
            // btsale
            // 
            this.btsale.Location = new System.Drawing.Point(316, 150);
            this.btsale.Name = "btsale";
            this.btsale.Size = new System.Drawing.Size(180, 97);
            this.btsale.TabIndex = 2;
            this.btsale.Text = "Sale Dashboard";
            this.btsale.UseVisualStyleBackColor = true;
            this.btsale.Click += new System.EventHandler(this.btsale_Click);
            // 
            // btware
            // 
            this.btware.Location = new System.Drawing.Point(563, 150);
            this.btware.Name = "btware";
            this.btware.Size = new System.Drawing.Size(180, 97);
            this.btware.TabIndex = 3;
            this.btware.Text = "Warehouse Dashboard";
            this.btware.UseVisualStyleBackColor = true;
            this.btware.Click += new System.EventHandler(this.btware_Click);
            // 
            // RoleSelectionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "RoleSelectionForm";
            this.Text = "RoleSelectionForm";
            this.Load += new System.EventHandler(this.RoleSelectionForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.Role.ResumeLayout(false);
            this.Role.PerformLayout();
            this.Logout.ResumeLayout(false);
            this.Home.ResumeLayout(false);
            this.Home.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage Role;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.TabPage Logout;
        private System.Windows.Forms.Button btlo;
        private System.Windows.Forms.TabPage Home;
        private System.Windows.Forms.Label lbwel;
        private System.Windows.Forms.Button btware;
        private System.Windows.Forms.Button btsale;
        private System.Windows.Forms.Button btadmin;
    }
}