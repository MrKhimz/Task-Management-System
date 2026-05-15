namespace Task_Management_System
{
    partial class StudentDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.PanelControl panelSidebar;
        private DevExpress.XtraBars.Navigation.AccordionControl accordionSidebar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementDashboard;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementMyTasks;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementSchedule;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementSubjects;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementProgress;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementNotifications;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementMessages;
        private DevExpress.XtraEditors.PanelControl panelUserInfo;
        private DevExpress.XtraEditors.LabelControl lblAvatar;
        private DevExpress.XtraEditors.LabelControl lblUserName;
        private DevExpress.XtraEditors.LabelControl lblUserRole;
        private DevExpress.XtraEditors.PanelControl panelMainContent;
        private DevExpress.XtraEditors.LabelControl lblPageTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.panelSidebar = new DevExpress.XtraEditors.PanelControl();
            this.accordionSidebar = new DevExpress.XtraBars.Navigation.AccordionControl();
            this.elementDashboard = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elementMyTasks = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elementSchedule = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elementSubjects = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elementProgress = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elementNotifications = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elementMessages = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.panelUserInfo = new DevExpress.XtraEditors.PanelControl();
            this.lblAvatar = new DevExpress.XtraEditors.LabelControl();
            this.lblUserName = new DevExpress.XtraEditors.LabelControl();
            this.lblUserRole = new DevExpress.XtraEditors.LabelControl();
            this.panelMainContent = new DevExpress.XtraEditors.PanelControl();
            this.lblPageTitle = new DevExpress.XtraEditors.LabelControl();

            ((System.ComponentModel.ISupportInitialize)(this.panelSidebar)).BeginInit();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.accordionSidebar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelUserInfo)).BeginInit();
            this.panelUserInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelMainContent)).BeginInit();
            this.panelMainContent.SuspendLayout();
            this.SuspendLayout();

            // panelSidebar
            this.panelSidebar.Appearance.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.panelSidebar.Appearance.Options.UseBackColor = true;
            this.panelSidebar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelSidebar.Controls.Add(this.accordionSidebar);
            this.panelSidebar.Controls.Add(this.panelUserInfo);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(300, 1080);

            // accordionSidebar
            this.accordionSidebar.Appearance.AccordionControl.BackColor = System.Drawing.Color.FromArgb(22, 22, 22);
            this.accordionSidebar.Appearance.AccordionControl.ForeColor = System.Drawing.Color.White;
            this.accordionSidebar.Appearance.AccordionControl.Options.UseBackColor = true;
            this.accordionSidebar.Appearance.AccordionControl.Options.UseForeColor = true;
            this.accordionSidebar.Appearance.Item.Hovered.BackColor = System.Drawing.Color.FromArgb(38, 38, 38);
            this.accordionSidebar.Appearance.Item.Hovered.ForeColor = System.Drawing.Color.White;
            this.accordionSidebar.Appearance.Item.Hovered.Options.UseBackColor = true;
            this.accordionSidebar.Appearance.Item.Hovered.Options.UseForeColor = true;
            this.accordionSidebar.Appearance.Item.Normal.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.accordionSidebar.Appearance.Item.Normal.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.accordionSidebar.Appearance.Item.Normal.Options.UseFont = true;
            this.accordionSidebar.Appearance.Item.Normal.Options.UseForeColor = true;
            this.accordionSidebar.Appearance.Item.Pressed.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.accordionSidebar.Appearance.Item.Pressed.ForeColor = System.Drawing.Color.White;
            this.accordionSidebar.Appearance.Item.Pressed.Options.UseBackColor = true;
            this.accordionSidebar.Appearance.Item.Pressed.Options.UseForeColor = true;
            this.accordionSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.accordionSidebar.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
                this.elementDashboard,
                this.elementMyTasks,
                this.elementSchedule,
                this.elementSubjects,
                this.elementProgress,
                this.elementNotifications,
                this.elementMessages});
            this.accordionSidebar.Name = "accordionSidebar";
            this.accordionSidebar.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Hidden;
            this.accordionSidebar.ShowFilterControl = DevExpress.XtraBars.Navigation.ShowFilterControl.Never;
            this.accordionSidebar.Size = new System.Drawing.Size(300, 980);
            this.accordionSidebar.ElementClick += new DevExpress.XtraBars.Navigation.ElementClickEventHandler(this.accordionSidebar_ElementClick);

            // elementDashboard
            this.elementDashboard.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementDashboard.Text = "📊 Dashboard";

            // elementMyTasks
            this.elementMyTasks.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementMyTasks.Text = "📝 My Tasks";

            // elementSchedule
            this.elementSchedule.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementSchedule.Text = "📅 Schedule";

            // elementSubjects
            this.elementSubjects.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementSubjects.Text = "📚 Subjects";

            // elementProgress
            this.elementProgress.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementProgress.Text = "📈 Progress";

            // elementNotifications
            this.elementNotifications.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementNotifications.Text = "🔔 Notifications";

            // elementMessages
            this.elementMessages.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementMessages.Text = "💬 Messages";

            // panelUserInfo
            this.panelUserInfo.Appearance.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.panelUserInfo.Appearance.Options.UseBackColor = true;
            this.panelUserInfo.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelUserInfo.Controls.Add(this.lblAvatar);
            this.panelUserInfo.Controls.Add(this.lblUserName);
            this.panelUserInfo.Controls.Add(this.lblUserRole);
            this.panelUserInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelUserInfo.Location = new System.Drawing.Point(0, 980);
            this.panelUserInfo.Name = "panelUserInfo";
            this.panelUserInfo.Size = new System.Drawing.Size(300, 100);

            // lblAvatar
            this.lblAvatar.Appearance.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
            this.lblAvatar.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAvatar.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblAvatar.Appearance.Options.UseBackColor = true;
            this.lblAvatar.Appearance.Options.UseFont = true;
            this.lblAvatar.Appearance.Options.UseForeColor = true;
            this.lblAvatar.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblAvatar.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblAvatar.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblAvatar.Location = new System.Drawing.Point(20, 30);
            this.lblAvatar.Name = "lblAvatar";
            this.lblAvatar.Size = new System.Drawing.Size(40, 40);
            this.lblAvatar.Text = "ST";

            // lblUserName
            this.lblUserName.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUserName.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Appearance.Options.UseFont = true;
            this.lblUserName.Appearance.Options.UseForeColor = true;
            this.lblUserName.Location = new System.Drawing.Point(70, 35);
            this.lblUserName.Text = "Student User";

            // lblUserRole
            this.lblUserRole.Appearance.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUserRole.Appearance.ForeColor = System.Drawing.Color.FromArgb(130, 130, 130);
            this.lblUserRole.Appearance.Options.UseFont = true;
            this.lblUserRole.Appearance.Options.UseForeColor = true;
            this.lblUserRole.Location = new System.Drawing.Point(70, 55);
            this.lblUserRole.Text = "Student";

            // panelMainContent
            this.panelMainContent.Appearance.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.panelMainContent.Appearance.Options.UseBackColor = true;
            this.panelMainContent.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelMainContent.Controls.Add(this.lblPageTitle);
            this.panelMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMainContent.Location = new System.Drawing.Point(300, 0);
            this.panelMainContent.Name = "panelMainContent";
            this.panelMainContent.Size = new System.Drawing.Size(1300, 1080);

            // lblPageTitle
            this.lblPageTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblPageTitle.Appearance.Options.UseFont = true;
            this.lblPageTitle.Appearance.Options.UseForeColor = true;
            this.lblPageTitle.Location = new System.Drawing.Point(30, 30);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Text = "My Tasks";

            // StudentDashboard (Main Form)
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(18, 18, 18);
            this.ClientSize = new System.Drawing.Size(1600, 1080);
            this.Controls.Add(this.panelMainContent);
            this.Controls.Add(this.panelSidebar);
            this.Name = "StudentDashboard";
            this.Text = "Task Management System — Student Dashboard";

            // End Initialization
            ((System.ComponentModel.ISupportInitialize)(this.panelSidebar)).EndInit();
            this.panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.accordionSidebar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelUserInfo)).EndInit();
            this.panelUserInfo.ResumeLayout(false);
            this.panelUserInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelMainContent)).EndInit();
            this.panelMainContent.ResumeLayout(false);
            this.panelMainContent.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion
    }
}