using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2024_Arid_0037_BankingTransactionSystem_GUI
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtofficerid.Text) || string.IsNullOrWhiteSpace(txtofficername.Text))
            {
                MessageBox.Show("Please enter Officer ID and Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtofficerid.Text.Trim(), out int officerId))
            {
                MessageBox.Show("Officer ID must be a number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = DbHelper.GetConnection())
                {
                    string query = "SELECT COUNT(*) FROM BankOfficer WHERE officer_id = @id AND officer_name = @name";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", officerId);
                    cmd.Parameters.AddWithValue("@name", txtofficername.Text.Trim());

                    con.Open();
                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Login Successful! Welcome, " + txtofficername.Text.Trim(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DashboardForm dash = new DashboardForm();
                        dash.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Officer ID or Name.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblofficername_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void txtofficerid_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblofficerid_Click(object sender, EventArgs e)
        {

        }

        private void txtofficername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
