using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace loginForm
{
    public class connection
    {
        // Method untuk mengecek koneksi
        public static string conn()
        {
            string connString = "Data Source=MURAI\\SQLEXPRESS;Initial Catalog=bengkel;Integrated Security=True;TrustServerCertificate=True";

            try
            {
                using (SqlConnection oconn = new SqlConnection(connString))
                {
                    oconn.Open();
                }

                return connString;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Koneksi Gagal: " + ex.Message);
                return null;
            }

        }
    }
}
