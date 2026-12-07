namespace _2024_Arid_0037_BankingTransactionSystem_GUI
{
    partial class TransferForm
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
            this.lblfromaccount = new System.Windows.Forms.Label();
            this.cmbfromaccount = new System.Windows.Forms.ComboBox();
            this.lblfrombalance = new System.Windows.Forms.Label();
            this.lbltoaccount = new System.Windows.Forms.Label();
            this.cmbtoaccount = new System.Windows.Forms.ComboBox();
            this.lbltobalance = new System.Windows.Forms.Label();
            this.lblamount = new System.Windows.Forms.Label();
            this.txtamount = new System.Windows.Forms.TextBox();
            this.btntransfer = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.lblsearch = new System.Windows.Forms.Label();
            this.txtsearch = new System.Windows.Forms.TextBox();
            this.btnsearch = new System.Windows.Forms.Button();
            this.dgvtransfers = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvtransfers)).BeginInit();
            this.SuspendLayout();

            // lblfromaccount
            this.lblfromaccount.AutoSize = true;
            this.lblfromaccount.Location = new System.Drawing.Point(110, 88);
            this.lblfromaccount.Name = "lblfromaccount";
            this.lblfromaccount.Size = new System.Drawing.Size(80, 13);
            this.lblfromaccount.Text = "From Account:";

            // cmbfromaccount
            this.cmbfromaccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbfromaccount.FormattingEnabled = true;
            this.cmbfromaccount.Location = new System.Drawing.Point(205, 85);
            this.cmbfromaccount.Name = "cmbfromaccount";
            this.cmbfromaccount.Size = new System.Drawing.Size(160, 21);
            this.cmbfromaccount.SelectedIndexChanged += new System.EventHandler(this.cmbfromaccount_SelectedIndexChanged);

            // lblfrombalance
            this.lblfrombalance.AutoSize = true;
            this.lblfrombalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfrombalance.Location = new System.Drawing.Point(110, 118);
            this.lblfrombalance.Name = "lblfrombalance";
            this.lblfrombalance.Size = new System.Drawing.Size(156, 13);
            this.lblfrombalance.Text = "Sender Balance: Rs. 0.00";

            // lbltoaccount
            this.lbltoaccount.AutoSize = true;
            this.lbltoaccount.Location = new System.Drawing.Point(122, 155);
            this.lbltoaccount.Name = "lbltoaccount";
            this.lbltoaccount.Size = new System.Drawing.Size(68, 13);
            this.lbltoaccount.Text = "To Account:";

            // cmbtoaccount
            this.cmbtoaccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbtoaccount.FormattingEnabled = true;
            this.cmbtoaccount.Location = new System.Drawing.Point(205, 152);
            this.cmbtoaccount.Name = "cmbtoaccount";
            this.cmbtoaccount.Size = new System.Drawing.Size(160, 21);
            this.cmbtoaccount.SelectedIndexChanged += new System.EventHandler(this.cmbtoaccount_SelectedIndexChanged);

            // lbltobalance
            this.lbltobalance.AutoSize = true;
            this.lbltobalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltobalance.Location = new System.Drawing.Point(110, 185);
            this.lbltobalance.Name = "lbltobalance";
            this.lbltobalance.Size = new System.Drawing.Size(167, 13);
            this.lbltobalance.Text = "Receiver Balance: Rs. 0.00";

            // lblamount
            this.lblamount.AutoSize = true;
            this.lblamount.Location = new System.Drawing.Point(102, 223);
            this.lblamount.Name = "lblamount";
            this.lblamount.Size = new System.Drawing.Size(88, 13);
            this.lblamount.Text = "Transfer Amount:";

            // txtamount
            this.txtamount.Location = new System.Drawing.Point(205, 220);
            this.txtamount.Name = "txtamount";
            this.txtamount.Size = new System.Drawing.Size(160, 20);

            // btntransfer
            this.btntransfer.Location = new System.Drawing.Point(135, 285);
            this.btntransfer.Name = "btntransfer";
            this.btntransfer.Size = new System.Drawing.Size(105, 28);
            this.btntransfer.Text = "TRANSFER";
            this.btntransfer.UseVisualStyleBackColor = true;
            this.btntransfer.Click += new System.EventHandler(this.btntransfer_Click);

            // btnclear
            this.btnclear.Location = new System.Drawing.Point(255, 285);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(105, 28);
            this.btnclear.Text = "CLEAR";
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);

            // lblsearch
            this.lblsearch.AutoSize = true;
            this.lblsearch.Location = new System.Drawing.Point(455, 83);
            this.lblsearch.Name = "lblsearch";
            this.lblsearch.Size = new System.Drawing.Size(134, 13);
            this.lblsearch.Text = "Search Account/Trans ID:";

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

            // dgvtransfers
            this.dgvtransfers.AllowUserToAddRows = false;
            this.dgvtransfers.AllowUserToDeleteRows = false;
            this.dgvtransfers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvtransfers.Location = new System.Drawing.Point(390, 118);
            this.dgvtransfers.Name = "dgvtransfers";
            this.dgvtransfers.ReadOnly = true;
            this.dgvtransfers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvtransfers.Size = new System.Drawing.Size(485, 265);

            // TransferForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 425);
            this.Controls.Add(this.dgvtransfers);
            this.Controls.Add(this.btnsearch);
            this.Controls.Add(this.txtsearch);
            this.Controls.Add(this.lblsearch);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.btntransfer);
            this.Controls.Add(this.txtamount);
            this.Controls.Add(this.lblamount);
            this.Controls.Add(this.lbltobalance);
            this.Controls.Add(this.cmbtoaccount);
            this.Controls.Add(this.lbltoaccount);
            this.Controls.Add(this.lblfrombalance);
            this.Controls.Add(this.cmbfromaccount);
            this.Controls.Add(this.lblfromaccount);
            this.Name = "TransferForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TransferForm";
            this.Load += new System.EventHandler(this.TransferForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvtransfers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblfromaccount;
        private System.Windows.Forms.ComboBox cmbfromaccount;
        private System.Windows.Forms.Label lblfrombalance;
        private System.Windows.Forms.Label lbltoaccount;
        private System.Windows.Forms.ComboBox cmbtoaccount;
        private System.Windows.Forms.Label lbltobalance;
        private System.Windows.Forms.Label lblamount;
        private System.Windows.Forms.TextBox txtamount;
        private System.Windows.Forms.Button btntransfer;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Label lblsearch;
        private System.Windows.Forms.TextBox txtsearch;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.DataGridView dgvtransfers;
    }
}