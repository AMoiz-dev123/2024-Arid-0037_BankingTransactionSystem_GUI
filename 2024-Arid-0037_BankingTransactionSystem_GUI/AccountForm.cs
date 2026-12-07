using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace _2024_Arid_0037_BankingTransactionSystem_GUI
{
    public partial class AccountForm : Form
    {
        int selectedAccountId = 0;

        public AccountForm()
        {
            InitializeComponent();
        }

        private void AccountForm_Load(object sender, EventArgs e)
        {
            LoadDropdowns();
            LoadAccounts();
            if (cmbaccounttype.Items.Count > 0) cmbaccounttype.SelectedIndex = 0;
            if (cmbstatus.Items.Count > 0) cmbstatus.SelectedIndex = 0;
        }

        private void LoadDropdowns()
        {
            cmbcustomer.DataSource = DbHelper.GetData("SELECT customer_id, first_name + ' ' + last_name AS full_name FROM Customer");
            cmbcustomer.DisplayMember = "full_name";
            cmbcustomer.ValueMember = "customer_id";

            cmbbranch.DataSource = DbHelper.GetData("SELECT branch_id, branch_name FROM Branch");
            cmbbranch.DisplayMember = "branch_name";
            cmbbranch.ValueMember = "branch_id";
        }

        private void LoadAccounts()
        {
            string query = @"SELECT a.account_id, a.customer_id, c.first_name + ' ' + c.last_name AS customer_name,
                                    a.branch_id, b.branch_name, a.account_type, a.balance, a.status
                             FROM Account a
                             JOIN Customer c ON a.customer_id = c.customer_id
                             JOIN Branch b ON a.branch_id = b.branch_id";
            dgvaccounts.DataSource = DbHelper.GetData(query);
        }

        private void ClearFields()
        {
            selectedAccountId = 0;
            txtbalance.Clear();
            txtsearch.Clear();
            if (cmbaccounttype.Items.Count > 0) cmbaccounttype.SelectedIndex = 0;
            if (cmbstatus.Items.Count > 0) cmbstatus.SelectedIndex = 0;
        }

        private void btninsert_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtbalance.Text.Trim(), out decimal initialBalance) || initialBalance < 0)
            {
                MessageBox.Show("Please enter a valid initial balance (0 or greater).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    string query = @"INSERT INTO Account (customer_id, branch_id, account_type, balance, status)
                                     VALUES (@cid, @bid, @type, @bal, @status)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@cid", cmbcustomer.SelectedValue);
                    cmd.Parameters.AddWithValue("@bid", cmbbranch.SelectedValue);
                    cmd.Parameters.AddWithValue("@type", cmbaccounttype.Text);
                    cmd.Parameters.AddWithValue("@bal", initialBalance);
                    cmd.Parameters.AddWithValue("@status", cmbstatus.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Bank account opened successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAccounts();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening account: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (selectedAccountId == 0)
            {
                MessageBox.Show("Please select an account row from the table first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtbalance.Text.Trim(), out decimal updatedBalance) || updatedBalance < 0)
            {
                MessageBox.Show("Please enter a valid balance (0 or greater).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    string query = "UPDATE Account SET branch_id=@bid, account_type=@type, balance=@bal, status=@status WHERE account_id=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", selectedAccountId);
                    cmd.Parameters.AddWithValue("@bid", cmbbranch.SelectedValue);
                    cmd.Parameters.AddWithValue("@type", cmbaccounttype.Text);
                    cmd.Parameters.AddWithValue("@bal", updatedBalance);
                    cmd.Parameters.AddWithValue("@status", cmbstatus.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Account updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAccounts();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (selectedAccountId == 0)
            {
                MessageBox.Show("Please select an account row from the table first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete this bank account?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM Account WHERE account_id=@id", con);
                    cmd.Parameters.AddWithValue("@id", selectedAccountId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Account deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAccounts();
                    ClearFields();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Cannot delete account because it has linked cards or transactions.\n" + ex.Message, "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadAccounts();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            string s = txtsearch.Text.Trim();
            if (string.IsNullOrEmpty(s))
            {
                LoadAccounts();
                return;
            }

            using (SqlConnection con = DbHelper.GetConnection())
            {
                string query = @"SELECT a.account_id, a.customer_id, c.first_name + ' ' + c.last_name AS customer_name,
                                        a.branch_id, b.branch_name, a.account_type, a.balance, a.status
                                 FROM Account a
                                 JOIN Customer c ON a.customer_id = c.customer_id
                                 JOIN Branch b ON a.branch_id = b.branch_id
                                 WHERE CAST(a.account_id AS VARCHAR) = @exact
                                    OR CAST(a.customer_id AS VARCHAR) = @exact
                                    OR c.first_name LIKE @like
                                    OR c.last_name LIKE @like";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@exact", s);
                da.SelectCommand.Parameters.AddWithValue("@like", "%" + s + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvaccounts.DataSource = dt;
            }
        }

        private void dgvaccounts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvaccounts.Rows[e.RowIndex];
                selectedAccountId = Convert.ToInt32(row.Cells["account_id"].Value);
                cmbcustomer.SelectedValue = row.Cells["customer_id"].Value;
                cmbbranch.SelectedValue = row.Cells["branch_id"].Value;
                cmbaccounttype.Text = row.Cells["account_type"].Value.ToString();
                txtbalance.Text = row.Cells["balance"].Value.ToString();
                cmbstatus.Text = row.Cells["status"].Value.ToString();
            }
        }
    }
}