using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace _2024_Arid_0037_BankingTransactionSystem_GUI
{
    public static class DbHelper
    {
        // Replace YOUR_SERVER_NAME with your SSMS Server Name (e.g., localhost\SQLEXPRESS or .)
        public static string ConnectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=BankingSystemDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static DataTable GetData(string query)
        {
            using (SqlConnection con = GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static bool ExecuteStoredProcedure(string procName, SqlParameter[] parameters, string successMsg)
        {
            string sqlPrintMessage = "";
            try
            {
                using (SqlConnection con = GetConnection())
                {
                    con.InfoMessage += (sender, e) => { sqlPrintMessage = e.Message; };
                    SqlCommand cmd = new SqlCommand(procName, con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    if (!string.IsNullOrEmpty(sqlPrintMessage))
                    {
                        MessageBox.Show(sqlPrintMessage, "Database Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    MessageBox.Show(successMsg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}