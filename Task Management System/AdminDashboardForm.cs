using DevExpress.XtraEditors;
using DevExpress.XtraBars.Navigation;
using System;
using System.Windows.Forms;

namespace Task_Management_System
{
   
    public partial class AdminDashboardForm : XtraForm
    {
        public AdminDashboardForm()
        {
            InitializeComponent();

            // Optional: highlight Dashboard on load
            accordionSidebar.SelectedElement = elementDashboard;
        }

        
        private void accordionSidebar_ElementClick(object sender, ElementClickEventArgs e)
        {
            // Empty for now — you can add navigation logic later
            // Example:
            // if (e.Element == elementReports) { LoadReports(); }
        }

        private void elementTasks_Click(object sender, EventArgs e)
        {

        }
    }
}
