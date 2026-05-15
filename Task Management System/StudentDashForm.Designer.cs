using DevExpress.XtraBars.Navigation;
using System;

namespace Task_Management_System
{
    partial class StudentDashForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelSidebar = new DevExpress.XtraEditors.PanelControl();
            this.accordionSidebar = new DevExpress.XtraBars.Navigation.AccordionControl();
            this.elementDashboard = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elementMyTasks = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elementSchedule = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elementSubjects = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elementProgress = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.panelUserInfo = new DevExpress.XtraEditors.PanelControl();
            this.pictureEditAvatar = new DevExpress.XtraEditors.PictureEdit();
            this.lblUserName = new DevExpress.XtraEditors.LabelControl();
            this.lblUserRole = new DevExpress.XtraEditors.LabelControl();
            this.splitter = new DevExpress.XtraEditors.SplitterControl();
            this.panelMainContent = new DevExpress.XtraEditors.PanelControl();
            this.lblPageTitle = new DevExpress.XtraEditors.LabelControl();
            this.behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager(this.components);
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelSidebar)).BeginInit();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.accordionSidebar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelUserInfo)).BeginInit();
            this.panelUserInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEditAvatar.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMainContent)).BeginInit();
            this.panelMainContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(22)))));
            this.panelSidebar.Appearance.Options.UseBackColor = true;
            this.panelSidebar.Controls.Add(this.accordionSidebar);
            this.panelSidebar.Controls.Add(this.panelUserInfo);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(450, 1406);
            this.panelSidebar.TabIndex = 2;
            // 
            // accordionSidebar
            // 
            this.accordionSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.accordionSidebar.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.elementDashboard,
            this.elementMyTasks,
            this.elementSchedule,
            this.elementSubjects,
            this.elementProgress});
            this.accordionSidebar.Location = new System.Drawing.Point(3, 337);
            this.accordionSidebar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.accordionSidebar.Name = "accordionSidebar";
            this.accordionSidebar.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Hidden;
            this.accordionSidebar.Size = new System.Drawing.Size(444, 1066);
            this.accordionSidebar.TabIndex = 0;
            this.accordionSidebar.ElementClick += new DevExpress.XtraBars.Navigation.ElementClickEventHandler(this.accordionSidebar_ElementClick);
            // 
            // elementDashboard
            // 
            this.elementDashboard.Name = "elementDashboard";
            this.elementDashboard.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementDashboard.Text = "📊 Dashboard";
            // 
            // elementMyTasks
            // 
            this.elementMyTasks.Name = "elementMyTasks";
            this.elementMyTasks.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementMyTasks.Text = "📝 My Tasks";
            // 
            // elementSchedule
            // 
            this.elementSchedule.Name = "elementSchedule";
            this.elementSchedule.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementSchedule.Text = "📅 Schedule";
            // 
            // elementSubjects
            // 
            this.elementSubjects.Name = "elementSubjects";
            this.elementSubjects.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementSubjects.Text = "📚 Subjects";
            // 
            // elementProgress
            // 
            this.elementProgress.Name = "elementProgress";
            this.elementProgress.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elementProgress.Text = "📈 Progress";
            // 
            // panelUserInfo
            // 
            this.panelUserInfo.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.panelUserInfo.Appearance.Options.UseBackColor = true;
            this.panelUserInfo.Controls.Add(this.pictureEditAvatar);
            this.panelUserInfo.Controls.Add(this.lblUserName);
            this.panelUserInfo.Controls.Add(this.lblUserRole);
            this.panelUserInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelUserInfo.Location = new System.Drawing.Point(3, 3);
            this.panelUserInfo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panelUserInfo.Name = "panelUserInfo";
            this.panelUserInfo.Size = new System.Drawing.Size(444, 334);
            this.panelUserInfo.TabIndex = 1;
            // 
            // pictureEditAvatar
            // 
            this.pictureEditAvatar.Location = new System.Drawing.Point(105, 29);
            this.pictureEditAvatar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureEditAvatar.Name = "pictureEditAvatar";
            this.pictureEditAvatar.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            this.pictureEditAvatar.Size = new System.Drawing.Size(203, 159);
            this.pictureEditAvatar.TabIndex = 0;
            // 
            // lblUserName
            // 
            this.lblUserName.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblUserName.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Appearance.Options.UseFont = true;
            this.lblUserName.Appearance.Options.UseForeColor = true;
            this.lblUserName.Location = new System.Drawing.Point(105, 188);
            this.lblUserName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(123, 45);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "Khimuel";
            // 
            // lblUserRole
            // 
            this.lblUserRole.Appearance.Font = new System.Drawing.Font("Tahoma", 10.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserRole.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.lblUserRole.Appearance.Options.UseFont = true;
            this.lblUserRole.Appearance.Options.UseForeColor = true;
            this.lblUserRole.LineVisible = true;
            this.lblUserRole.Location = new System.Drawing.Point(135, 222);
            this.lblUserRole.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(115, 35);
            this.lblUserRole.TabIndex = 2;
            this.lblUserRole.Text = "Student";
            this.lblUserRole.Click += new System.EventHandler(this.lblUserRole_Click);
            // 
            // splitter
            // 
            this.splitter.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.splitter.Appearance.Options.UseBackColor = true;
            this.splitter.Cursor = System.Windows.Forms.Cursors.VSplit;
            this.splitter.Location = new System.Drawing.Point(450, 0);
            this.splitter.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.splitter.MinSize = 220;
            this.splitter.Name = "splitter";
            this.splitter.Size = new System.Drawing.Size(20, 1406);
            this.splitter.TabIndex = 1;
            this.splitter.TabStop = false;
            // 
            // panelMainContent
            // 
            this.panelMainContent.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.panelMainContent.Appearance.Options.UseBackColor = true;
            this.panelMainContent.Controls.Add(this.simpleButton1);
            this.panelMainContent.Controls.Add(this.lblPageTitle);
            this.panelMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMainContent.Location = new System.Drawing.Point(470, 0);
            this.panelMainContent.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panelMainContent.Name = "panelMainContent";
            this.panelMainContent.Size = new System.Drawing.Size(1930, 1406);
            this.panelMainContent.TabIndex = 0;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblPageTitle.Appearance.Options.UseFont = true;
            this.lblPageTitle.Appearance.Options.UseForeColor = true;
            this.lblPageTitle.Location = new System.Drawing.Point(60, 55);
            this.lblPageTitle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(220, 59);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Dashboard";
            // 
            // simpleButton1
            // 
            this.simpleButton1.Location = new System.Drawing.Point(1696, 0);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(234, 70);
            this.simpleButton1.TabIndex = 1;
            this.simpleButton1.Text = "Log Out";
            // 
            // StudentDashForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2400, 1406);
            this.Controls.Add(this.panelMainContent);
            this.Controls.Add(this.splitter);
            this.Controls.Add(this.panelSidebar);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "StudentDashForm";
            this.Text = "Task Management System - Student Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.panelSidebar)).EndInit();
            this.panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.accordionSidebar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelUserInfo)).EndInit();
            this.panelUserInfo.ResumeLayout(false);
            this.panelUserInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEditAvatar.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelMainContent)).EndInit();
            this.panelMainContent.ResumeLayout(false);
            this.panelMainContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).EndInit();
            this.ResumeLayout(false);

        }

        private void accordionSidebar_ElementClick(object sender, ElementClickEventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        // ==================== Controls Declaration ====================
        private DevExpress.XtraEditors.PanelControl panelSidebar;
        private DevExpress.XtraEditors.PanelControl panelUserInfo;
        private DevExpress.XtraEditors.PictureEdit pictureEditAvatar;
        private DevExpress.XtraEditors.LabelControl lblUserName;
        private DevExpress.XtraEditors.LabelControl lblUserRole;

        private DevExpress.XtraBars.Navigation.AccordionControl accordionSidebar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementDashboard;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementMyTasks;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementSchedule;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementSubjects;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elementProgress;

        private DevExpress.XtraEditors.SplitterControl splitter;
        private DevExpress.XtraEditors.PanelControl panelMainContent;
        private DevExpress.XtraEditors.LabelControl lblPageTitle;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.Utils.Behaviors.BehaviorManager behaviorManager1;
    }
}