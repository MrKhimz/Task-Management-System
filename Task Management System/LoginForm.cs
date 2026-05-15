using DevExpress.XtraEditors;
using System;
using System.Windows.Forms;

namespace Task_Management_System
{
    public partial class LoginForm : XtraForm
    {
        public LoginForm()
        {
            InitializeComponent();

            
            btnLogin.Click += BtnLogin_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "admin" && txtPassword.Text == "admin123")
            {
                XtraMessageBox.Show("Login successful!", "Task Management System", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                AdminDashForm dashboard = new AdminDashForm();
                dashboard.Show();
                this.Hide();
            }
            else
            {
                XtraMessageBox.Show("Invalid credentials.", "Task Management System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
