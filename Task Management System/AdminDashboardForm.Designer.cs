namespace Task_Management_System
{
    partial class AdminDashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.PanelControl panelSidebar;
        private DevExpress.XtraBars.Navigation.AccordionControl accordionSidebar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementDashboard;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementReports;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementTasks;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementAnalytics;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementUsers;
        private DevExpress.XtraEditors.PanelControl panelUserInfo;
        private DevExpress.XtraEditors.LabelControl lblAvatar;
        private DevExpress.XtraEditors.LabelControl lblUserName;
        private DevExpress.XtraEditors.LabelControl lblUserRole;
        private DevExpress.XtraEditors.PanelControl panelMainContent;
        private DevExpress.XtraEditors.LabelControl lblPageTitle;
        private DevExpress.Utils.VisualEffects.AdornerUIManager adornerUIManager;
        private DevExpress.Utils.VisualEffects.Badge badgeReports;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelSidebar = new DevExpress.XtraEditors.PanelControl();
            this.accordionSidebar = new DevExpress.XtraBars.Navigation.AccordionControl();
            this.elementDashboard = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elementReports = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elementTasks = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elementAnalytics = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elementUsers = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.panelUserInfo = new DevExpress.XtraEditors.PanelControl();
            this.lblAvatar = new DevExpress.XtraEditors.LabelControl();
            this.lblUserName = new DevExpress.XtraEditors.LabelControl();
            this.lblUserRole = new DevExpress.XtraEditors.LabelControl();
            this.panelMainContent = new DevExpress.XtraEditors.PanelControl();
            this.lblPageTitle = new DevExpress.XtraEditors.LabelControl();
            this.adornerUIManager = new DevExpress.Utils.VisualEffects.AdornerUIManager(this.components);
            this.badgeReports = new DevExpress.Utils.VisualEffects.Badge();
            ((System.ComponentModel.ISupportInitialize)(this.panelSidebar)).BeginInit();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.accordionSidebar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelUserInfo)).BeginInit();
            this.panelUserInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelMainContent)).BeginInit();
            this.panelMainContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.adornerUIManager)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(22)))));
            this.panelSidebar.Appearance.Options.UseBackColor = true;
            this.panelSidebar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelSidebar.Controls.Add(this.accordionSidebar);
            this.panelSidebar.Controls.Add(this.panelUserInfo);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(640, 1766);
            this.panelSidebar.TabIndex = 0;
            // 
            // accordionSidebar
            // 
            this.accordionSidebar.Appearance.AccordionControl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(22)))));
            this.accordionSidebar.Appearance.AccordionControl.ForeColor = System.Drawing.Color.White;
            this.accordionSidebar.Appearance.AccordionControl.Options.UseBackColor = true;
            this.accordionSidebar.Appearance.AccordionControl.Options.UseForeColor = true;
            this.accordionSidebar.Appearance.Item.Hovered.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.accordionSidebar.Appearance.Item.Hovered.Options.UseBackColor = true;
            this.accordionSidebar.Appearance.Item.Normal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.accordionSidebar.Appearance.Item.Normal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this.accordionSidebar.Appearance.Item.Normal.Options.UseFont = true;
            this.accordionSidebar.Appearance.Item.Normal.Options.UseForeColor = true;
            this.accordionSidebar.Appearance.Item.Pressed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.accordionSidebar.Appearance.Item.Pressed.Options.UseBackColor = true;
            this.accordionSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.accordionSidebar.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.elementDashboard,
            this.elementReports,
            this.elementTasks,
            this.elementAnalytics,
            this.elementUsers});
            this.accordionSidebar.Location = new System.Drawing.Point(0, 0);
            this.accordionSidebar.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.accordionSidebar.Name = "accordionSidebar";
            this.accordionSidebar.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Hidden;
            this.accordionSidebar.Size = new System.Drawing.Size(640, 1574);
            this.accordionSidebar.TabIndex = 0;
            this.accordionSidebar.ElementClick += new DevExpress.XtraBars.Navigation.ElementClickEventHandler(this.accordionSidebar_ElementClick);
            // 
            // elementDashboard
            // 
            this.elementDashboard.Name = "elementDashboard";
            this.elementDashboard.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementDashboard.Text = "📊 Dashboard";
            // 
            // elementReports
            // 
            this.elementReports.Name = "elementReports";
            this.elementReports.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementReports.Text = "📑 Reports";
            // 
            // elementTasks
            // 
            this.elementTasks.Name = "elementTasks";
            this.elementTasks.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementTasks.Text = "✅   Tasks";
            this.elementTasks.Click += new System.EventHandler(this.elementTasks_Click);
            // 
            // elementAnalytics
            // 
            this.elementAnalytics.Name = "elementAnalytics";
            this.elementAnalytics.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementAnalytics.Text = "📈 Analytics";
            // 
            // elementUsers
            // 
            this.elementUsers.Name = "elementUsers";
            this.elementUsers.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementUsers.Text = "👥 User Management";
            // 
            // panelUserInfo
            // 
            this.panelUserInfo.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.panelUserInfo.Appearance.Options.UseBackColor = true;
            this.panelUserInfo.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelUserInfo.Controls.Add(this.lblAvatar);
            this.panelUserInfo.Controls.Add(this.lblUserName);
            this.panelUserInfo.Controls.Add(this.lblUserRole);
            this.panelUserInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelUserInfo.Location = new System.Drawing.Point(0, 1574);
            this.panelUserInfo.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panelUserInfo.Name = "panelUserInfo";
            this.panelUserInfo.Size = new System.Drawing.Size(640, 192);
            this.panelUserInfo.TabIndex = 1;
            // 
            // lblAvatar
            // 
            this.lblAvatar.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(74)))), ((int)(((byte)(183)))));
            this.lblAvatar.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAvatar.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblAvatar.Appearance.Options.UseBackColor = true;
            this.lblAvatar.Appearance.Options.UseFont = true;
            this.lblAvatar.Appearance.Options.UseForeColor = true;
            this.lblAvatar.Appearance.Options.UseTextOptions = true;
            this.lblAvatar.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblAvatar.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblAvatar.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblAvatar.Location = new System.Drawing.Point(40, 58);
            this.lblAvatar.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.lblAvatar.Name = "lblAvatar";
            this.lblAvatar.Size = new System.Drawing.Size(80, 77);
            this.lblAvatar.TabIndex = 0;
            this.lblAvatar.Text = "AD";
            // 
            // lblUserName
            // 
            this.lblUserName.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUserName.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Appearance.Options.UseFont = true;
            this.lblUserName.Appearance.Options.UseForeColor = true;
            this.lblUserName.Location = new System.Drawing.Point(140, 67);
            this.lblUserName.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(150, 37);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "Admin User";
            // 
            // lblUserRole
            // 
            this.lblUserRole.Appearance.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUserRole.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(130)))));
            this.lblUserRole.Appearance.Options.UseFont = true;
            this.lblUserRole.Appearance.Options.UseForeColor = true;
            this.lblUserRole.Location = new System.Drawing.Point(140, 106);
            this.lblUserRole.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(141, 31);
            this.lblUserRole.TabIndex = 2;
            this.lblUserRole.Text = "Administrator";
            // 
            // panelMainContent
            // 
            this.panelMainContent.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.panelMainContent.Appearance.Options.UseBackColor = true;
            this.panelMainContent.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelMainContent.Controls.Add(this.lblPageTitle);
            this.panelMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMainContent.Location = new System.Drawing.Point(640, 0);
            this.panelMainContent.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panelMainContent.Name = "panelMainContent";
            this.panelMainContent.Size = new System.Drawing.Size(2560, 1766);
            this.panelMainContent.TabIndex = 1;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblPageTitle.Appearance.Options.UseFont = true;
            this.lblPageTitle.Appearance.Options.UseForeColor = true;
            this.lblPageTitle.Location = new System.Drawing.Point(60, 58);
            this.lblPageTitle.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(363, 50);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Dashboard Overview";
            // 
            // adornerUIManager
            // 
            this.adornerUIManager.Elements.Add(this.badgeReports);
            this.adornerUIManager.Owner = this;
            // 
            // badgeReports
            // 
            this.badgeReports.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.badgeReports.Appearance.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.badgeReports.Appearance.ForeColor = System.Drawing.Color.White;
            this.badgeReports.Appearance.Options.UseBackColor = true;
            this.badgeReports.Appearance.Options.UseFont = true;
            this.badgeReports.Appearance.Options.UseForeColor = true;
            this.badgeReports.Properties.Text = "3";
            // 
            // AdminDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(3200, 1766);
            this.Controls.Add(this.panelMainContent);
            this.Controls.Add(this.panelSidebar);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "AdminDashboardForm";
            this.Text = "Task Management System — Admin Dashboard";
            ((System.ComponentModel.ISupportInitialize)(this.panelSidebar)).EndInit();
            this.panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.accordionSidebar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelUserInfo)).EndInit();
            this.panelUserInfo.ResumeLayout(false);
            this.panelUserInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelMainContent)).EndInit();
            this.panelMainContent.ResumeLayout(false);
            this.panelMainContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.adornerUIManager)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion
    }
}