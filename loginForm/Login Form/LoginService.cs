using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace loginForm
{
    public class LoginService
    {
        private readonly string _connectionString = connection.conn();

        public string Authenticate(string username, string password, string role)
        {
            using (SqlConnection oconn = new SqlConnection(_connectionString)) 
            {
                oconn.Open(); // open connection ke database

                using (SqlCommand cmd = new SqlCommand("sp_login", oconn)) // menjalankan stored procedure sp_login
                {
                    cmd.CommandType = CommandType.StoredProcedure; // mengubah command type menjadi stored procedure
                    cmd.Parameters.Add("@username", SqlDbType.VarChar, 10).Value = username;

                    using (SqlDataReader reader = cmd.ExecuteReader()) // Validasi data
                    {
                        if (!reader.Read()) // cek username
                        {
                            return "USERNAME_NOT_FOUND";
                        }

                        string storedPassword = reader["password"].ToString(); // amnbil data password dari username

                        if (storedPassword != password) // cek password
                        {
                            return "INVALID_PASSWORD";
                        }

                        string storedRole = reader["role"].ToString(); // amnbil data Role dari username

                        if (storedRole!= role) // cek Role
                        {
                            return "INVALID_ROLE";
                        }
                    }
                }
            }
        }
    }
}