namespace _2024_Arid_0037_BankingTransactionSystem_GUI
{
    partial class LoginForm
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
            this.txtofficerid = new System.Windows.Forms.TextBox();
            this.btnlogin = new System.Windows.Forms.Button();
            this.lblofficerid = new System.Windows.Forms.Label();
            this.lblofficername = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtofficername = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtofficerid
            // 
            this.txtofficerid.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtofficerid.Location = new System.Drawing.Point(315, 108);
            this.txtofficerid.Name = "txtofficerid";
            this.txtofficerid.Size = new System.Drawing.Size(161, 30);
            this.txtofficerid.TabIndex = 1;
            this.txtofficerid.TextChanged += new System.EventHandler(this.txtofficerid_TextChanged);
            // 
            // btnlogin
            // 
            this.btnlogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogin.Location = new System.Drawing.Point(347, 245);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Size = new System.Drawing.Size(87, 38);
            this.btnlogin.TabIndex = 2;
            this.btnlogin.Text = "Login";
            this.btnlogin.UseVisualStyleBackColor = true;
            this.btnlogin.Click += new System.EventHandler(this.btnlogin_Click);
            // 
            // lblofficerid
            // 
            this.lblofficerid.AutoSize = true;
            this.lblofficerid.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblofficerid.Location = new System.Drawing.Point(216, 111);
            this.lblofficerid.Name = "lblofficerid";
            this.lblofficerid.Size = new System.Drawing.Size(89, 25);
            this.lblofficerid.TabIndex = 3;
            this.lblofficerid.Text = "Officer id";
            this.lblofficerid.Click += new System.EventHandler(this.lblofficerid_Click);
            // 
            // lblofficername
            // 
            this.lblofficername.AutoSize = true;
            this.lblofficername.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblofficername.Location = new System.Drawing.Point(183, 173);
            this.lblofficername.Name = "lblofficername";
            this.lblofficername.Size = new System.Drawing.Size(123, 25);
            this.lblofficername.TabIndex = 4;
            this.lblofficername.Text = "Officer name";
            this.lblofficername.Click += new System.EventHandler(this.lblofficername_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(304, 48);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(172, 25);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "Bank Officer Login";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // txtofficername
            // 
            this.txtofficername.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtofficername.Location = new System.Drawing.Point(315, 170);
            this.txtofficername.Name = "txtofficername";
            this.txtofficername.Size = new System.Drawing.Size(161, 30);
            this.txtofficername.TabIndex = 6;
            this.txtofficername.TextChanged += new System.EventHandler(this.txtofficername_TextChanged);
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtofficername);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblofficername);
            this.Controls.Add(this.lblofficerid);
            this.Controls.Add(this.btnlogin);
            this.Controls.Add(this.txtofficerid);
            this.Name = "LoginForm";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtofficerid;
        private System.Windows.Forms.Button btnlogin;
        private System.Windows.Forms.Label lblofficerid;
        private System.Windows.Forms.Label lblofficername;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtofficername;
    }
}

