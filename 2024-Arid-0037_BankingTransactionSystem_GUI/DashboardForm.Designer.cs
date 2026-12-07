namespace _2024_Arid_0037_BankingTransactionSystem_GUI
{
    partial class DashboardForm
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
            this.lbldashboardtitle = new System.Windows.Forms.Label();
            this.btncustomers = new System.Windows.Forms.Button();
            this.btnaccounts = new System.Windows.Forms.Button();
            this.btntransactions = new System.Windows.Forms.Button();
            this.btntransfers = new System.Windows.Forms.Button();
            this.btnlogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbldashboardtitle
            // 
            this.lbldashboardtitle.AutoSize = true;
            this.lbldashboardtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldashboardtitle.Location = new System.Drawing.Point(195, 37);
            this.lbldashboardtitle.Name = "lbldashboardtitle";
            this.lbldashboardtitle.Size = new System.Drawing.Size(344, 24);
            this.lbldashboardtitle.TabIndex = 0;
            this.lbldashboardtitle.Text = "Banking Transaction System Dashboard";
            // 
            // btncustomers
            // 
            this.btncustomers.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncustomers.Location = new System.Drawing.Point(132, 103);
            this.btncustomers.Name = "btncustomers";
            this.btncustomers.Size = new System.Drawing.Size(203, 38);
            this.btncustomers.TabIndex = 1;
            this.btncustomers.Text = "Manage Customers";
            this.btncustomers.UseVisualStyleBackColor = true;
            this.btncustomers.Click += new System.EventHandler(this.btncustomers_Click);
            // 
            // btnaccounts
            // 
            this.btnaccounts.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaccounts.Location = new System.Drawing.Point(387, 103);
            this.btnaccounts.Name = "btnaccounts";
            this.btnaccounts.Size = new System.Drawing.Size(176, 38);
            this.btnaccounts.TabIndex = 2;
            this.btnaccounts.Text = "Manage Accounts";
            this.btnaccounts.UseVisualStyleBackColor = true;
            this.btnaccounts.Click += new System.EventHandler(this.btnaccounts_Click);
            // 
            // btntransactions
            // 
            this.btntransactions.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntransactions.Location = new System.Drawing.Point(132, 168);
            this.btntransactions.Name = "btntransactions";
            this.btntransactions.Size = new System.Drawing.Size(203, 35);
            this.btntransactions.TabIndex = 3;
            this.btntransactions.Text = "Deposits & Withdrawals";
            this.btntransactions.UseVisualStyleBackColor = true;
            this.btntransactions.Click += new System.EventHandler(this.btntransactions_Click);
            // 
            // btntransfers
            // 
            this.btntransfers.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntransfers.Location = new System.Drawing.Point(387, 168);
            this.btntransfers.Name = "btntransfers";
            this.btntransfers.Size = new System.Drawing.Size(176, 35);
            this.btntransfers.TabIndex = 4;
            this.btntransfers.Text = "Fund Transfers";
            this.btntransfers.UseVisualStyleBackColor = true;
            this.btntransfers.Click += new System.EventHandler(this.btntransfers_Click);
            // 
            // btnlogout
            // 
            this.btnlogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogout.Location = new System.Drawing.Point(425, 285);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(114, 33);
            this.btnlogout.TabIndex = 8;
            this.btnlogout.Text = "Logout";
            this.btnlogout.UseVisualStyleBackColor = true;
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnlogout);
            this.Controls.Add(this.btntransfers);
            this.Controls.Add(this.btntransactions);
            this.Controls.Add(this.btnaccounts);
            this.Controls.Add(this.btncustomers);
            this.Controls.Add(this.lbldashboardtitle);
            this.Name = "DashboardForm";
            this.Text = "DashboardForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.DashboardForm_FormClosed);
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbldashboardtitle;
        private System.Windows.Forms.Button btncustomers;
        private System.Windows.Forms.Button btnaccounts;
        private System.Windows.Forms.Button btntransactions;
        private System.Windows.Forms.Button btntransfers;
        private System.Windows.Forms.Button btnlogout;
    }
}