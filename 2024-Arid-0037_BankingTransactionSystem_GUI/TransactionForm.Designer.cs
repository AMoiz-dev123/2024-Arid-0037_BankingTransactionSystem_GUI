namespace _2024_Arid_0037_BankingTransactionSystem_GUI
{
    partial class TransactionForm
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
            this.lbltype = new System.Windows.Forms.Label();
            this.cmbtype = new System.Windows.Forms.ComboBox();
            this.lblfromaccount = new System.Windows.Forms.Label();
            this.cmbfromaccount = new System.Windows.Forms.ComboBox();
            this.lbltoaccount = new System.Windows.Forms.Label();
            this.cmbtoaccount = new System.Windows.Forms.ComboBox();
            this.lblamount = new System.Windows.Forms.Label();
            this.txtamount = new System.Windows.Forms.TextBox();
            this.lblcurrentbalance = new System.Windows.Forms.Label();
            this.btnexecute = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.lblsearch = new System.Windows.Forms.Label();
            this.txtsearch = new System.Windows.Forms.TextBox();
            this.btnsearch = new System.Windows.Forms.Button();
            this.dgvtransactions = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvtransactions)).BeginInit();
            this.SuspendLayout();

            // lbltype
            this.lbltype.AutoSize = true;
            this.lbltype.Location = new System.Drawing.Point(105, 88);
            this.lbltype.Name = "lbltype";
            this.lbltype.Size = new System.Drawing.Size(93, 13);
            this.lbltype.Text = "Transaction Type:";

            // cmbtype
            this.cmbtype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbtype.FormattingEnabled = true;
            this.cmbtype.Items.AddRange(new object[] { "Deposit", "Withdrawal", "Transfer" });
            this.cmbtype.Location = new System.Drawing.Point(215, 85);
            this.cmbtype.Name = "cmbtype";
            this.cmbtype.Size = new System.Drawing.Size(150, 21);
            this.cmbtype.SelectedIndexChanged += new System.EventHandler(this.cmbtype_SelectedIndexChanged);

            // lblfromaccount
            this.lblfromaccount.AutoSize = true;
            this.lblfromaccount.Location = new System.Drawing.Point(118, 123);
            this.lblfromaccount.Name = "lblfromaccount";
            this.lblfromaccount.Size = new System.Drawing.Size(80, 13);
            this.lblfromaccount.Text = "From Account:";

            // cmbfromaccount
            this.cmbfromaccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbfromaccount.FormattingEnabled = true;
            this.cmbfromaccount.Location = new System.Drawing.Point(215, 120);
            this.cmbfromaccount.Name = "cmbfromaccount";
            this.cmbfromaccount.Size = new System.Drawing.Size(150, 21);
            this.cmbfromaccount.SelectedIndexChanged += new System.EventHandler(this.cmbfromaccount_SelectedIndexChanged);

            // lbltoaccount
            this.lbltoaccount.AutoSize = true;
            this.lbltoaccount.Location = new System.Drawing.Point(130, 158);
            this.lbltoaccount.Name = "lbltoaccount";
            this.lbltoaccount.Size = new System.Drawing.Size(68, 13);
            this.lbltoaccount.Text = "To Account:";

            // cmbtoaccount
            this.cmbtoaccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbtoaccount.Enabled = false;
            this.cmbtoaccount.FormattingEnabled = true;
            this.cmbtoaccount.Location = new System.Drawing.Point(215, 155);
            this.cmbtoaccount.Name = "cmbtoaccount";
            this.cmbtoaccount.Size = new System.Drawing.Size(150, 21);

            // lblamount
            this.lblamount.AutoSize = true;
            this.lblamount.Location = new System.Drawing.Point(152, 193);
            this.lblamount.Name = "lblamount";
            this.lblamount.Size = new System.Drawing.Size(46, 13);
            this.lblamount.Text = "Amount:";

            // txtamount
            this.txtamount.Location = new System.Drawing.Point(215, 190);
            this.txtamount.Name = "txtamount";
            this.txtamount.Size = new System.Drawing.Size(150, 20);

            // lblcurrentbalance
            this.lblcurrentbalance.AutoSize = true;
            this.lblcurrentbalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcurrentbalance.Location = new System.Drawing.Point(125, 235);
            this.lblcurrentbalance.Name = "lblcurrentbalance";
            this.lblcurrentbalance.Size = new System.Drawing.Size(166, 13);
            this.lblcurrentbalance.Text = "Available Balance: Rs. 0.00";

            // btnexecute
            this.btnexecute.Location = new System.Drawing.Point(145, 290);
            this.btnexecute.Name = "btnexecute";
            this.btnexecute.Size = new System.Drawing.Size(100, 28);
            this.btnexecute.Text = "EXECUTE";
            this.btnexecute.UseVisualStyleBackColor = true;
            this.btnexecute.Click += new System.EventHandler(this.btnexecute_Click);

            // btnclear
            this.btnclear.Location = new System.Drawing.Point(260, 290);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(100, 28);
            this.btnclear.Text = "CLEAR";
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);

            // lblsearch
            this.lblsearch.AutoSize = true;
            this.lblsearch.Location = new System.Drawing.Point(455, 83);
            this.lblsearch.Name = "lblsearch";
            this.lblsearch.Size = new System.Drawing.Size(123, 13);
            this.lblsearch.Text = "Search Account/Tx ID:";

            // txtsearch
            this.txtsearch.Location = new System.Drawing.Point(590, 80);
            this.txtsearch.Name = "txtsearch";
            this.txtsearch.Size = new System.Drawing.Size(120, 20);

            // btnsearch
            this.btnsearch.Location = new System.Drawing.Point(725, 78);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(80, 25);
            this.btnsearch.Text = "SEARCH";
            this.btnsearch.UseVisualStyleBackColor = true;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);

            // dgvtransactions
            this.dgvtransactions.AllowUserToAddRows = false;
            this.dgvtransactions.AllowUserToDeleteRows = false;
            this.dgvtransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvtransactions.Location = new System.Drawing.Point(390, 118);
            this.dgvtransactions.Name = "dgvtransactions";
            this.dgvtransactions.ReadOnly = true;
            this.dgvtransactions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvtransactions.Size = new System.Drawing.Size(485, 265);

            // TransactionForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 425);
            this.Controls.Add(this.dgvtransactions);
            this.Controls.Add(this.btnsearch);
            this.Controls.Add(this.txtsearch);
            this.Controls.Add(this.lblsearch);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.btnexecute);
            this.Controls.Add(this.lblcurrentbalance);
            this.Controls.Add(this.txtamount);
            this.Controls.Add(this.lblamount);
            this.Controls.Add(this.cmbtoaccount);
            this.Controls.Add(this.lbltoaccount);
            this.Controls.Add(this.cmbfromaccount);
            this.Controls.Add(this.lblfromaccount);
            this.Controls.Add(this.cmbtype);
            this.Controls.Add(this.lbltype);
            this.Name = "TransactionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TransactionForm";
            this.Load += new System.EventHandler(this.TransactionForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvtransactions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbltype;
        private System.Windows.Forms.ComboBox cmbtype;
        private System.Windows.Forms.Label lblfromaccount;
        private System.Windows.Forms.ComboBox cmbfromaccount;
        private System.Windows.Forms.Label lbltoaccount;
        private System.Windows.Forms.ComboBox cmbtoaccount;
        private System.Windows.Forms.Label lblamount;
        private System.Windows.Forms.TextBox txtamount;
        private System.Windows.Forms.Label lblcurrentbalance;
        private System.Windows.Forms.Button btnexecute;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Label lblsearch;
        private System.Windows.Forms.TextBox txtsearch;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.DataGridView dgvtransactions;
    }
}