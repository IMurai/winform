using loginForm.user_management.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace loginForm.user_management.Repository
{
    public class getUsers
    {

        private readonly string _connectionString = connection.conn();

        public DataTable writeTable()
        {
            using (SqlConnection oconn = new SqlConnection(_connectionString))
            {
                oconn.Open();

                using (SqlCommand cmd = new SqlCommand("sp_getAllUsers", oconn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;


                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                        
                    return dt;
                }
            }
        }
    }
}
