using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace _2024_Arid_0037_BankingTransactionSystem_GUI
{
    public partial class TransactionForm : Form
    {
        public TransactionForm()
        {
            InitializeComponent();
        }

        private void TransactionForm_Load(object sender, EventArgs e)
        {
            if (cmbtype.Items.Count > 0) cmbtype.SelectedIndex = 0;
            LoadAccounts();
            LoadTransactions();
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

            UpdateSelectedBalance();
        }

        private void LoadTransactions()
        {
            dgvtransactions.DataSource = DbHelper.GetData("SELECT * FROM Transaction_Log ORDER BY 1 DESC");
        }

        private void UpdateSelectedBalance()
        {
            if (cmbfromaccount.SelectedValue == null || cmbfromaccount.SelectedValue is DataRowView)
                return;

            int accId = Convert.ToInt32(cmbfromaccount.SelectedValue);
            DataTable dt = DbHelper.GetData($"SELECT balance, status FROM Account WHERE account_id = {accId}");
            if (dt.Rows.Count > 0)
            {
                lblcurrentbalance.Text = $"Available Balance: Rs. {dt.Rows[0]["balance"]} ({dt.Rows[0]["status"]})";
            }
        }

        private void cmbtype_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbtoaccount.Enabled = (cmbtype.Text == "Transfer");
        }

        private void cmbfromaccount_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSelectedBalance();
        }

        private void btnexecute_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtamount.Text.Trim(), out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid positive amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string txType = cmbtype.Text;
            int fromId = Convert.ToInt32(cmbfromaccount.SelectedValue);
            int toId = Convert.ToInt32(cmbtoaccount.SelectedValue);

            if (txType == "Transfer" && fromId == toId)
            {
                MessageBox.Show("Source and destination accounts must be different.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = DbHelper.GetConnection())
            {
                con.Open();
                SqlTransaction sqlTx = con.BeginTransaction();

                try
                {
                    SqlCommand checkCmd = new SqlCommand("SELECT balance, status FROM Account WHERE account_id = @id", con, sqlTx);
                    checkCmd.Parameters.AddWithValue("@id", fromId);
                    decimal currentBal = 0;
                    string status = "";

                    using (SqlDataReader rdr = checkCmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            currentBal = Convert.ToDecimal(rdr["balance"]);
                            status = rdr["status"].ToString();
                        }
                    }

                    if (status != "Active")
                        throw new Exception($"Account #{fromId} is currently '{status}' and cannot perform transactions.");

                    if ((txType == "Withdrawal" || txType == "Transfer") && currentBal < amount)
                        throw new Exception($"Insufficient balance in Account #{fromId}. Available: Rs. {currentBal}");

                    if (txType == "Deposit")
                    {
                        SqlCommand cmdDep = new SqlCommand("UPDATE Account SET balance = balance + @amt WHERE account_id = @id", con, sqlTx);
                        cmdDep.Parameters.AddWithValue("@amt", amount);
                        cmdDep.Parameters.AddWithValue("@id", fromId);
                        cmdDep.ExecuteNonQuery();
                    }
                    else if (txType == "Withdrawal")
                    {
                        SqlCommand cmdWith = new SqlCommand("UPDATE Account SET balance = balance - @amt WHERE account_id = @id", con, sqlTx);
                        cmdWith.Parameters.AddWithValue("@amt", amount);
                        cmdWith.Parameters.AddWithValue("@id", fromId);
                        cmdWith.ExecuteNonQuery();
                    }
                    else if (txType == "Transfer")
                    {
                        SqlCommand checkTo = new SqlCommand("SELECT status FROM Account WHERE account_id = @id", con, sqlTx);
                        checkTo.Parameters.AddWithValue("@id", toId);
                        string toStatus = checkTo.ExecuteScalar()?.ToString();
                        if (toStatus != "Active")
                            throw new Exception($"Destination Account #{toId} is '{toStatus}' and cannot receive funds.");

                        SqlCommand cmdSub = new SqlCommand("UPDATE Account SET balance = balance - @amt WHERE account_id = @id", con, sqlTx);
                        cmdSub.Parameters.AddWithValue("@amt", amount);
                        cmdSub.Parameters.AddWithValue("@id", fromId);
                        cmdSub.ExecuteNonQuery();

                        SqlCommand cmdAdd = new SqlCommand("UPDATE Account SET balance = balance + @amt WHERE account_id = @id", con, sqlTx);
                        cmdAdd.Parameters.AddWithValue("@amt", amount);
                        cmdAdd.Parameters.AddWithValue("@id", toId);
                        cmdAdd.ExecuteNonQuery();
                    }

                    SqlCommand cmdLog = new SqlCommand(
                        "INSERT INTO Transaction_Log (transaction_type, amount, account_id) VALUES (@type, @amt, @id)", con, sqlTx);
                    cmdLog.Parameters.AddWithValue("@type", txType);
                    cmdLog.Parameters.AddWithValue("@amt", amount);
                    cmdLog.Parameters.AddWithValue("@id", fromId);
                    cmdLog.ExecuteNonQuery();

                    sqlTx.Commit();
                    MessageBox.Show($"{txType} of Rs. {amount} completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtamount.Clear();
                    UpdateSelectedBalance();
                    LoadTransactions();
                }
                catch (Exception ex)
                {
                    sqlTx.Rollback();
                    MessageBox.Show("Transaction Failed: " + ex.Message, "Transaction Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtamount.Clear();
            txtsearch.Clear();
            if (cmbtype.Items.Count > 0) cmbtype.SelectedIndex = 0;
            LoadTransactions();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            string s = txtsearch.Text.Trim();
            if (string.IsNullOrEmpty(s))
            {
                LoadTransactions();
                return;
            }

            using (SqlConnection con = DbHelper.GetConnection())
            {
                string query = "SELECT * FROM Transaction_Log WHERE CAST(account_id AS VARCHAR) = @exact OR transaction_type LIKE @like";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@exact", s);
                da.SelectCommand.Parameters.AddWithValue("@like", "%" + s + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvtransactions.DataSource = dt;
            }
        }
    }
}