using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace _2024_Arid_0037_BankingTransactionSystem_GUI
{
    public partial class TransferForm : Form
    {
        public TransferForm()
        {
            InitializeComponent();
        }

        private void TransferForm_Load(object sender, EventArgs e)
        {
            LoadAccounts();
            LoadTransfers();
        }

        private void LoadAccounts()
        {
            string query = @"SELECT a.account_id, 
                                    CAST(a.account_id AS VARCHAR) + ' - ' + c.first_name + ' ' + c.last_name + ' (' + a.account_type + ')' AS display_text
                             FROM Account a
                             JOIN Customer c ON a.customer_id = c.customer_id";

            DataTable dtFrom = DbHelper.GetData(query);
            cmbfromaccount.DataSource = dtFrom;
            cmbfromaccount.DisplayMember = "display_text";
            cmbfromaccount.ValueMember = "account_id";

            DataTable dtTo = DbHelper.GetData(query);
            cmbtoaccount.DataSource = dtTo;
            cmbtoaccount.DisplayMember = "display_text";
            cmbtoaccount.ValueMember = "account_id";

            if (cmbtoaccount.Items.Count > 1)
                cmbtoaccount.SelectedIndex = 1;

            UpdateBalances();
        }

        private void LoadTransfers()
        {
            string query = "SELECT * FROM Transaction_Log WHERE transaction_type LIKE 'Transfer%' ORDER BY 1 DESC";
            dgvtransfers.DataSource = DbHelper.GetData(query);
        }

        private void UpdateBalances()
        {
            if (cmbfromaccount.SelectedValue != null && !(cmbfromaccount.SelectedValue is DataRowView))
            {
                int fromId = Convert.ToInt32(cmbfromaccount.SelectedValue);
                DataTable dtFrom = DbHelper.GetData("SELECT balance, status FROM Account WHERE account_id = " + fromId);
                if (dtFrom.Rows.Count > 0)
                    lblfrombalance.Text = "Sender Balance: Rs. " + dtFrom.Rows[0]["balance"] + " (" + dtFrom.Rows[0]["status"] + ")";
            }

            if (cmbtoaccount.SelectedValue != null && !(cmbtoaccount.SelectedValue is DataRowView))
            {
                int toId = Convert.ToInt32(cmbtoaccount.SelectedValue);
                DataTable dtTo = DbHelper.GetData("SELECT balance, status FROM Account WHERE account_id = " + toId);
                if (dtTo.Rows.Count > 0)
                    lbltobalance.Text = "Receiver Balance: Rs. " + dtTo.Rows[0]["balance"] + " (" + dtTo.Rows[0]["status"] + ")";
            }
        }

        private void cmbfromaccount_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateBalances();
        }

        private void cmbtoaccount_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateBalances();
        }

        private void btntransfer_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtamount.Text.Trim(), out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid positive transfer amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int fromId = Convert.ToInt32(cmbfromaccount.SelectedValue);
            int toId = Convert.ToInt32(cmbtoaccount.SelectedValue);

            if (fromId == toId)
            {
                MessageBox.Show("Sender and receiver accounts must be different.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = DbHelper.GetConnection())
            {
                con.Open();
                SqlTransaction sqlTx = con.BeginTransaction();

                try
                {
                    SqlCommand cmdCheckFrom = new SqlCommand("SELECT balance, status FROM Account WHERE account_id = @id", con, sqlTx);
                    cmdCheckFrom.Parameters.AddWithValue("@id", fromId);
                    decimal senderBalance = 0;
                    string senderStatus = "";

                    using (SqlDataReader rdr = cmdCheckFrom.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            senderBalance = Convert.ToDecimal(rdr["balance"]);
                            senderStatus = rdr["status"].ToString();
                        }
                    }

                    if (senderStatus != "Active")
                        throw new Exception("Sender Account #" + fromId + " is '" + senderStatus + "' and cannot send funds.");

                    if (senderBalance < amount)
                        throw new Exception("Insufficient balance in Account #" + fromId + ". Available: Rs. " + senderBalance);

                    SqlCommand cmdCheckTo = new SqlCommand("SELECT status FROM Account WHERE account_id = @id", con, sqlTx);
                    cmdCheckTo.Parameters.AddWithValue("@id", toId);
                    string receiverStatus = cmdCheckTo.ExecuteScalar()?.ToString();

                    if (receiverStatus != "Active")
                        throw new Exception("Receiver Account #" + toId + " is '" + receiverStatus + "' and cannot receive funds.");

                    SqlCommand cmdDebit = new SqlCommand("UPDATE Account SET balance = balance - @amt WHERE account_id = @id", con, sqlTx);
                    cmdDebit.Parameters.AddWithValue("@amt", amount);
                    cmdDebit.Parameters.AddWithValue("@id", fromId);
                    cmdDebit.ExecuteNonQuery();

                    SqlCommand cmdCredit = new SqlCommand("UPDATE Account SET balance = balance + @amt WHERE account_id = @id", con, sqlTx);
                    cmdCredit.Parameters.AddWithValue("@amt", amount);
                    cmdCredit.Parameters.AddWithValue("@id", toId);
                    cmdCredit.ExecuteNonQuery();

                    SqlCommand cmdLog = new SqlCommand(
                        "INSERT INTO Transaction_Log (transaction_type, amount, account_id) VALUES (@type, @amt, @id)", con, sqlTx);
                    cmdLog.Parameters.AddWithValue("@type", "Transfer to Acc #" + toId);
                    cmdLog.Parameters.AddWithValue("@amt", amount);
                    cmdLog.Parameters.AddWithValue("@id", fromId);
                    cmdLog.ExecuteNonQuery();

                    sqlTx.Commit();
                    MessageBox.Show("Rs. " + amount + " transferred from Account #" + fromId + " to Account #" + toId + "!", "Transfer Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtamount.Clear();
                    UpdateBalances();
                    LoadTransfers();
                }
                catch (Exception ex)
                {
                    sqlTx.Rollback();
                    MessageBox.Show("Transfer Failed: " + ex.Message, "Transfer Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtamount.Clear();
            txtsearch.Clear();
            LoadTransfers();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            string s = txtsearch.Text.Trim();
            if (string.IsNullOrEmpty(s))
            {
                LoadTransfers();
                return;
            }

            using (SqlConnection con = DbHelper.GetConnection())
            {
                string query = @"SELECT * FROM Transaction_Log 
                                 WHERE transaction_type LIKE 'Transfer%' 
                                   AND (CAST(account_id AS VARCHAR) = @exact 
                                        OR CAST(transaction_id AS VARCHAR) = @exact 
                                        OR transaction_type LIKE @like)";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@exact", s);
                da.SelectCommand.Parameters.AddWithValue("@like", "%" + s + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvtransfers.DataSource = dt;
            }
        }
    }
}