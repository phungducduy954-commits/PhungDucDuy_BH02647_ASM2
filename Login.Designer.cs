namespace CODEDEMOASM
{
    partial class Login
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
            this.tbuser = new System.Windows.Forms.TextBox();
            this.tbpass = new System.Windows.Forms.MaskedTextBox();
            this.btexit = new System.Windows.Forms.Button();
            this.btlogin = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btshow = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tbuser
            // 
            this.tbuser.Location = new System.Drawing.Point(302, 159);
            this.tbuser.Name = "tbuser";
            this.tbuser.Size = new System.Drawing.Size(184, 22);
            this.tbuser.TabIndex = 0;
            // 
            // tbpass
            // 
            this.tbpass.Location = new System.Drawing.Point(302, 216);
            this.tbpass.Name = "tbpass";
            this.tbpass.Size = new System.Drawing.Size(184, 22);
            this.tbpass.TabIndex = 1;
            // 
            // btexit
            // 
            this.btexit.Location = new System.Drawing.Point(302, 277);
            this.btexit.Name = "btexit";
            this.btexit.Size = new System.Drawing.Size(74, 40);
            this.btexit.TabIndex = 2;
            this.btexit.Text = "Exit";
            this.btexit.UseVisualStyleBackColor = true;
            this.btexit.Click += new System.EventHandler(this.btexit_Click_1);
            // 
            // btlogin
            // 
            this.btlogin.Location = new System.Drawing.Point(412, 277);
            this.btlogin.Name = "btlogin";
            this.btlogin.Size = new System.Drawing.Size(74, 40);
            this.btlogin.TabIndex = 3;
            this.btlogin.Text = "Login";
            this.btlogin.UseVisualStyleBackColor = true;
            this.btlogin.Click += new System.EventHandler(this.btlogin_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(213, 165);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Username";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(213, 222);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Password";
            // 
            // btshow
            // 
            this.btshow.Location = new System.Drawing.Point(492, 212);
            this.btshow.Name = "btshow";
            this.btshow.Size = new System.Drawing.Size(59, 31);
            this.btshow.TabIndex = 6;
            this.btshow.Text = "Show";
            this.btshow.UseVisualStyleBackColor = true;
            this.btshow.Click += new System.EventHandler(this.btshow_Click_1);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btshow);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btlogin);
            this.Controls.Add(this.btexit);
            this.Controls.Add(this.tbpass);
            this.Controls.Add(this.tbuser);
            this.Name = "Login";
            this.Text = "Login";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbuser;
        private System.Windows.Forms.MaskedTextBox tbpass;
        private System.Windows.Forms.Button btexit;
        private System.Windows.Forms.Button btlogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btshow;
    }
}