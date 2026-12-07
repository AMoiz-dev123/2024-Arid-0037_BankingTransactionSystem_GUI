using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace _2024_Arid_0037_BankingTransactionSystem_GUI
{
    public partial class CustomerForm : Form
    {
        int selectedCustomerId = 0;

        public CustomerForm()
        {
            InitializeComponent();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadOfficers();
            LoadCustomers();
        }

        private void LoadOfficers()
        {
            cmbofficer.DataSource = DbHelper.GetData("SELECT officer_id, officer_name FROM BankOfficer");
            cmbofficer.DisplayMember = "officer_name";
            cmbofficer.ValueMember = "officer_id";
        }

        private void LoadCustomers()
        {
            dgvcustomers.DataSource = DbHelper.GetData("SELECT * FROM Customer");
        }

        private void ClearFields()
        {
            selectedCustomerId = 0;
            txtfirstname.Clear();
            txtlastname.Clear();
            txtemail.Clear();
            txtphone.Clear();
            txtaddress.Clear();
            txtsearch.Clear();
            lbltotalbalance.Text = "Total Active Balance: Rs. 0.00";
        }

        private void btninsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtfirstname.Text) || string.IsNullOrWhiteSpace(txtemail.Text))
            {
                MessageBox.Show("First Name and Email are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlParameter[] p = {
                new SqlParameter("@first_name", txtfirstname.Text.Trim()),
                new SqlParameter("@last_name", txtlastname.Text.Trim()),
                new SqlParameter("@email", txtemail.Text.Trim()),
                new SqlParameter("@phone_number", txtphone.Text.Trim()),
                new SqlParameter("@address", txtaddress.Text.Trim()),
                new SqlParameter("@officer_id", cmbofficer.SelectedValue ?? (object)DBNull.Value)
            };

            if (DbHelper.ExecuteStoredProcedure("sp_RegisterCustomer", p, "Customer registered successfully!"))
            {
                LoadCustomers();
                ClearFields();
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("Please click a customer row in the table first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    string query = "UPDATE Customer SET first_name=@fn, last_name=@ln, email=@em, officer_id=@oid WHERE customer_id=@id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", selectedCustomerId);
                    cmd.Parameters.AddWithValue("@fn", txtfirstname.Text.Trim());
                    cmd.Parameters.AddWithValue("@ln", txtlastname.Text.Trim());
                    cmd.Parameters.AddWithValue("@em", txtemail.Text.Trim());
                    cmd.Parameters.AddWithValue("@oid", cmbofficer.SelectedValue);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCustomers();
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
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("Please click a customer row in the table first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this customer?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    con.Open();
                    SqlCommand cmdPhone = new SqlCommand("DELETE FROM Customer_Phone WHERE customer_id=@id", con);
                    cmdPhone.Parameters.AddWithValue("@id", selectedCustomerId);
                    cmdPhone.ExecuteNonQuery();

                    SqlCommand cmd = new SqlCommand("DELETE FROM Customer WHERE customer_id=@id", con);
                    cmd.Parameters.AddWithValue("@id", selectedCustomerId);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Customer deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCustomers();
                    ClearFields();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Cannot delete customer because they have linked bank accounts or transfers.\n" + ex.Message, "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadCustomers();
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            string search = txtsearch.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadCustomers();
                return;
            }

            using (SqlConnection con = DbHelper.GetConnection())
            {
                string query = @"SELECT * FROM Customer 
                                 WHERE CAST(customer_id AS VARCHAR) = @exact 
                                    OR first_name LIKE @s 
                                    OR last_name LIKE @s 
                                    OR email LIKE @s";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@exact", search);
                da.SelectCommand.Parameters.AddWithValue("@s", "%" + search + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvcustomers.DataSource = dt;
            }
        }

        private void dgvcustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvcustomers.Rows[e.RowIndex];
                selectedCustomerId = Convert.ToInt32(row.Cells["customer_id"].Value);
                txtfirstname.Text = row.Cells["first_name"].Value.ToString();
                txtlastname.Text = row.Cells["last_name"].Value.ToString();
                txtemail.Text = row.Cells["email"].Value.ToString();
                txtphone.Text = row.Cells["phone_number"].Value?.ToString();
                txtaddress.Text = row.Cells["address"].Value?.ToString();
                if (row.Cells["officer_id"].Value != DBNull.Value)
                    cmbofficer.SelectedValue = row.Cells["officer_id"].Value;

                DataTable dtBal = DbHelper.GetData($"SELECT dbo.fn_GetCustomerTotalBalance({selectedCustomerId})");
                lbltotalbalance.Text = "Total Active Balance: Rs. " + dtBal.Rows[0][0].ToString();
            }
        }

        private void dgvcustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvcustomers.Rows[e.RowIndex];
                selectedCustomerId = Convert.ToInt32(row.Cells["customer_id"].Value);
                txtfirstname.Text = row.Cells["first_name"].Value.ToString();
                txtlastname.Text = row.Cells["last_name"].Value.ToString();
                txtemail.Text = row.Cells["email"].Value.ToString();
                if (row.Cells["officer_id"].Value != DBNull.Value)
                    cmbofficer.SelectedValue = row.Cells["officer_id"].Value;

                DataTable dtBal = DbHelper.GetData($"SELECT dbo.fn_GetCustomerTotalBalance({selectedCustomerId})");
                if (dtBal.Rows.Count > 0)
                    lbltotalbalance.Text = "Total Active Balance: Rs. " + dtBal.Rows[0][0].ToString();
            }
        }

        private void btnsearch_Click_1(object sender, EventArgs e)
        {
            string search = txtsearch.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadCustomers();
                return;
            }

            using (SqlConnection con = DbHelper.GetConnection())
            {
                string query = @"SELECT * FROM Customer 
                     WHERE CAST(customer_id AS VARCHAR) = @exact 
                        OR first_name LIKE @s 
                        OR last_name LIKE @s 
                        OR email LIKE @s";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@exact", search);
                da.SelectCommand.Parameters.AddWithValue("@s", "%" + search + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvcustomers.DataSource = dt;
            }
        }
    }
}