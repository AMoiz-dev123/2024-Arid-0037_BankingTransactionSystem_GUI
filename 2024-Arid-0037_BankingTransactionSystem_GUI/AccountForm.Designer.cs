namespace _2024_Arid_0037_BankingTransactionSystem_GUI
{
    partial class AccountForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblcustomer = new System.Windows.Forms.Label();
            this.cmbcustomer = new System.Windows.Forms.ComboBox();
            this.lblbranch = new System.Windows.Forms.Label();
            this.cmbbranch = new System.Windows.Forms.ComboBox();
            this.lblaccounttype = new System.Windows.Forms.Label();
            this.cmbaccounttype = new System.Windows.Forms.ComboBox();
            this.lblbalance = new System.Windows.Forms.Label();
            this.txtbalance = new System.Windows.Forms.TextBox();
            this.lblstatus = new System.Windows.Forms.Label();
            this.cmbstatus = new System.Windows.Forms.ComboBox();
            this.btninsert = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.lblsearch = new System.Windows.Forms.Label();
            this.txtsearch = new System.Windows.Forms.TextBox();
            this.btnsearch = new System.Windows.Forms.Button();
            this.dgvaccounts = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvaccounts)).BeginInit();
            this.SuspendLayout();

            // lblcustomer
            this.lblcustomer.AutoSize = true;
            this.lblcustomer.Location = new System.Drawing.Point(145, 88);
            this.lblcustomer.Name = "lblcustomer";
            this.lblcustomer.Size = new System.Drawing.Size(54, 13);
            this.lblcustomer.Text = "Customer:";

            // cmbcustomer
            this.cmbcustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbcustomer.FormattingEnabled = true;
            this.cmbcustomer.Location = new System.Drawing.Point(235, 85);
            this.cmbcustomer.Name = "cmbcustomer";
            this.cmbcustomer.Size = new System.Drawing.Size(130, 21);

            // lblbranch
            this.lblbranch.AutoSize = true;
            this.lblbranch.Location = new System.Drawing.Point(155, 118);
            this.lblbranch.Name = "lblbranch";
            this.lblbranch.Size = new System.Drawing.Size(44, 13);
            this.lblbranch.Text = "Branch:";

            // cmbbranch
            this.cmbbranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbbranch.FormattingEnabled = true;
            this.cmbbranch.Location = new System.Drawing.Point(235, 115);
            this.cmbbranch.Name = "cmbbranch";
            this.cmbbranch.Size = new System.Drawing.Size(130, 21);

            // lblaccounttype
            this.lblaccounttype.AutoSize = true;
            this.lblaccounttype.Location = new System.Drawing.Point(125, 148);
            this.lblaccounttype.Name = "lblaccounttype";
            this.lblaccounttype.Size = new System.Drawing.Size(76, 13);
            this.lblaccounttype.Text = "Account Type:";

            // cmbaccounttype
            this.cmbaccounttype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbaccounttype.FormattingEnabled = true;
            this.cmbaccounttype.Items.AddRange(new object[] { "Savings", "Current", "Fixed Deposit" });
            this.cmbaccounttype.Location = new System.Drawing.Point(235, 145);
            this.cmbaccounttype.Name = "cmbaccounttype";
            this.cmbaccounttype.Size = new System.Drawing.Size(130, 21);

            // lblbalance
            this.lblbalance.AutoSize = true;
            this.lblbalance.Location = new System.Drawing.Point(125, 178);
            this.lblbalance.Name = "lblbalance";
            this.lblbalance.Size = new System.Drawing.Size(76, 13);
            this.lblbalance.Text = "Initial Balance:";

            // txtbalance
            this.txtbalance.Location = new System.Drawing.Point(235, 175);
            this.txtbalance.Name = "txtbalance";
            this.txtbalance.Size = new System.Drawing.Size(130, 20);

            // lblstatus
            this.lblstatus.AutoSize = true;
            this.lblstatus.Location = new System.Drawing.Point(158, 208);
            this.lblstatus.Name = "lblstatus";
            this.lblstatus.Size = new System.Drawing.Size(40, 13);
            this.lblstatus.Text = "Status:";

            // cmbstatus
            this.cmbstatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbstatus.FormattingEnabled = true;
            this.cmbstatus.Items.AddRange(new object[] { "Active", "Frozen", "Closed" });
            this.cmbstatus.Location = new System.Drawing.Point(235, 205);
            this.cmbstatus.Name = "cmbstatus";
            this.cmbstatus.Size = new System.Drawing.Size(130, 21);

            // btninsert
            this.btninsert.Location = new System.Drawing.Point(165, 315);
            this.btninsert.Name = "btninsert";
            this.btninsert.Size = new System.Drawing.Size(85, 26);
            this.btninsert.Text = "INSERT";
            this.btninsert.UseVisualStyleBackColor = true;
            this.btninsert.Click += new System.EventHandler(this.btninsert_Click);

            // btnupdate
            this.btnupdate.Location = new System.Drawing.Point(275, 315);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(85, 26);
            this.btnupdate.Text = "UPDATE";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);

            // btndelete
            this.btndelete.Location = new System.Drawing.Point(165, 350);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(85, 26);
            this.btndelete.Text = "DELETE";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);

            // btnclear
            this.btnclear.Location = new System.Drawing.Point(275, 350);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(85, 26);
            this.btnclear.Text = "CLEAR";
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);

            // lblsearch
            this.lblsearch.AutoSize = true;
            this.lblsearch.Location = new System.Drawing.Point(455, 83);
            this.lblsearch.Name = "lblsearch";
            this.lblsearch.Size = new System.Drawing.Size(136, 13);
            this.lblsearch.Text = "Search Account/Cust ID:";

            // txtsearch
            this.txtsearch.Location = new System.Drawing.Point(600, 80);
            this.txtsearch.Name = "txtsearch";
            this.txtsearch.Size = new System.Drawing.Size(110, 20);

            // btnsearch
            this.btnsearch.Location = new System.Drawing.Point(725, 78);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(80, 25);
            this.btnsearch.Text = "SEARCH";
            this.btnsearch.UseVisualStyleBackColor = true;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);

            // dgvaccounts
            this.dgvaccounts.AllowUserToAddRows = false;
            this.dgvaccounts.AllowUserToDeleteRows = false;
            this.dgvaccounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvaccounts.Location = new System.Drawing.Point(390, 118);
            this.dgvaccounts.Name = "dgvaccounts";
            this.dgvaccounts.ReadOnly = true;
            this.dgvaccounts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvaccounts.Size = new System.Drawing.Size(485, 265);
            this.dgvaccounts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvaccounts_CellClick);

            // AccountForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 425);
            this.Controls.Add(this.dgvaccounts);
            this.Controls.Add(this.btnsearch);
            this.Controls.Add(this.txtsearch);
            this.Controls.Add(this.lblsearch);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.btninsert);
            this.Controls.Add(this.cmbstatus);
            this.Controls.Add(this.lblstatus);
            this.Controls.Add(this.txtbalance);
            this.Controls.Add(this.lblbalance);
            this.Controls.Add(this.cmbaccounttype);
            this.Controls.Add(this.lblaccounttype);
            this.Controls.Add(this.cmbbranch);
            this.Controls.Add(this.lblbranch);
            this.Controls.Add(this.cmbcustomer);
            this.Controls.Add(this.lblcustomer);
            this.Name = "AccountForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AccountForm";
            this.Load += new System.EventHandler(this.AccountForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvaccounts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblcustomer;
        private System.Windows.Forms.ComboBox cmbcustomer;
        private System.Windows.Forms.Label lblbranch;
        private System.Windows.Forms.ComboBox cmbbranch;
        private System.Windows.Forms.Label lblaccounttype;
        private System.Windows.Forms.ComboBox cmbaccounttype;
        private System.Windows.Forms.Label lblbalance;
        private System.Windows.Forms.TextBox txtbalance;
        private System.Windows.Forms.Label lblstatus;
        private System.Windows.Forms.ComboBox cmbstatus;
        private System.Windows.Forms.Button btninsert;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Label lblsearch;
        private System.Windows.Forms.TextBox txtsearch;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.DataGridView dgvaccounts;
    }
}