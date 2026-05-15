using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Task_Management_System
{
    public partial class LoginXtraForm : DevExpress.XtraEditors.XtraForm
    {
        public LoginXtraForm()
        {
            InitializeComponent();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            // Admin login check
            if (username == "admin" && password == "admin123")
            {
                XtraMessageBox.Show("Welcome Admin!", "Login Successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Open Admin Dashboard Form
                AdminDashboardForm dashboard = new AdminDashboardForm();
                dashboard.Show();
                this.Hide();
            }
            else
            {
                XtraMessageBox.Show("Invalid credentials!", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}