using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace loginForm
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        public void login()
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            string role;

            LoginService loginService = new LoginService(); // Intance ke login service
            string result = loginService.Authenticate(username, password); // variabel untuk menampung result

            if(result == "USERNAME_NOT_FOUND") // jika username tidak di temukan
            {
                MessageBox.Show("Username Tidak Ditemukan");
                return;
            }

            if (result == "INVALID_PASSWORD") // jika password salah
            {
                MessageBox.Show("Password salah. Silakan coba lagi");
                return;
            }

            switch (result) // switch case untuk role
            {
                case "Admin":
                    MessageBox.Show("role Admin");
                    break;
                case "User":
                    MessageBox.Show("role User");
                    break;
                default:
                    MessageBox.Show("role tidak ditemukan");
                    break;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            login();
        }

        private void rbUser_CheckedChanged(object sender, EventArgs e)
        {
            
        }
    }
}
