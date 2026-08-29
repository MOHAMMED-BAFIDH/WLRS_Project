namespace WLRS_Project
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.MenuUser = new System.Windows.Forms.MenuStrip();
            this.ManagementItemsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ListItemsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ManagementAdminToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ManagementUsersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ChangePasswordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.SignOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ClaimNotificationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // MenuUser
            // 
            this.MenuUser.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ManagementItemsToolStripMenuItem,
            this.ListItemsToolStripMenuItem,
            this.ManagementAdminToolStripMenuItem,
            this.ManagementUsersToolStripMenuItem,
            this.ClaimNotificationToolStripMenuItem});
            this.MenuUser.Location = new System.Drawing.Point(0, 0);
            this.MenuUser.Name = "MenuUser";
            this.MenuUser.Size = new System.Drawing.Size(1184, 28);
            this.MenuUser.TabIndex = 0;
            this.MenuUser.Text = "menuStrip1";
            // 
            // ManagementItemsToolStripMenuItem
            // 
            this.ManagementItemsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.ManagementItemsToolStripMenuItem.Name = "ManagementItemsToolStripMenuItem";
            this.ManagementItemsToolStripMenuItem.Size = new System.Drawing.Size(89, 24);
            this.ManagementItemsToolStripMenuItem.Text = "المفقودات";
            this.ManagementItemsToolStripMenuItem.Click += new System.EventHandler(this.ManagementItemsToolStripMenuItem_Click);
            // 
            // ListItemsToolStripMenuItem
            // 
            this.ListItemsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.ListItemsToolStripMenuItem.Name = "ListItemsToolStripMenuItem";
            this.ListItemsToolStripMenuItem.Size = new System.Drawing.Size(122, 24);
            this.ListItemsToolStripMenuItem.Text = "أدارة المفقودات";
            this.ListItemsToolStripMenuItem.Click += new System.EventHandler(this.ListItemsToolStripMenuItem_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::WLRS_Project.Properties.Resources.MainImage;
            this.pictureBox1.Location = new System.Drawing.Point(0, 28);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1184, 452);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // ManagementAdminToolStripMenuItem
            // 
            this.ManagementAdminToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.ManagementAdminToolStripMenuItem.Image = global::WLRS_Project.Properties.Resources._20260825_052746;
            this.ManagementAdminToolStripMenuItem.Name = "ManagementAdminToolStripMenuItem";
            this.ManagementAdminToolStripMenuItem.Size = new System.Drawing.Size(127, 24);
            this.ManagementAdminToolStripMenuItem.Text = "أدارة المشرفين";
            this.ManagementAdminToolStripMenuItem.Click += new System.EventHandler(this.ManagementAdminToolStripMenuItem_Click);
            // 
            // ManagementUsersToolStripMenuItem
            // 
            this.ManagementUsersToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.DetailsToolStripMenuItem,
            this.ChangePasswordToolStripMenuItem,
            this.SignOutToolStripMenuItem});
            this.ManagementUsersToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.ManagementUsersToolStripMenuItem.Image = global::WLRS_Project.Properties.Resources.account_settings_64;
            this.ManagementUsersToolStripMenuItem.Name = "ManagementUsersToolStripMenuItem";
            this.ManagementUsersToolStripMenuItem.Size = new System.Drawing.Size(114, 24);
            this.ManagementUsersToolStripMenuItem.Text = "أدارة حسابي";
            // 
            // DetailsToolStripMenuItem
            // 
            this.DetailsToolStripMenuItem.Image = global::WLRS_Project.Properties.Resources.PersonDetails_32;
            this.DetailsToolStripMenuItem.Name = "DetailsToolStripMenuItem";
            this.DetailsToolStripMenuItem.Size = new System.Drawing.Size(189, 24);
            this.DetailsToolStripMenuItem.Text = "معلومات الحساب";
            this.DetailsToolStripMenuItem.Click += new System.EventHandler(this.DetailsToolStripMenuItem_Click);
            // 
            // ChangePasswordToolStripMenuItem
            // 
            this.ChangePasswordToolStripMenuItem.Image = global::WLRS_Project.Properties.Resources.Password_32;
            this.ChangePasswordToolStripMenuItem.Name = "ChangePasswordToolStripMenuItem";
            this.ChangePasswordToolStripMenuItem.Size = new System.Drawing.Size(189, 24);
            this.ChangePasswordToolStripMenuItem.Text = "تغيير كلمة السر";
            this.ChangePasswordToolStripMenuItem.Click += new System.EventHandler(this.ChangePasswordToolStripMenuItem_Click);
            // 
            // SignOutToolStripMenuItem
            // 
            this.SignOutToolStripMenuItem.Image = global::WLRS_Project.Properties.Resources.sign_out_32__2;
            this.SignOutToolStripMenuItem.Name = "SignOutToolStripMenuItem";
            this.SignOutToolStripMenuItem.Size = new System.Drawing.Size(189, 24);
            this.SignOutToolStripMenuItem.Text = "تسجيل الخروج";
            this.SignOutToolStripMenuItem.Click += new System.EventHandler(this.SignOutToolStripMenuItem_Click);
            // 
            // ClaimNotificationToolStripMenuItem
            // 
            this.ClaimNotificationToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.ClaimNotificationToolStripMenuItem.Image = global::WLRS_Project.Properties.Resources._20260824_161616;
            this.ClaimNotificationToolStripMenuItem.Name = "ClaimNotificationToolStripMenuItem";
            this.ClaimNotificationToolStripMenuItem.Size = new System.Drawing.Size(90, 24);
            this.ClaimNotificationToolStripMenuItem.Text = "اشعارات";
            this.ClaimNotificationToolStripMenuItem.Click += new System.EventHandler(this.ClaimNotificationToolStripMenuItem_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 480);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.MenuUser);
            this.MainMenuStrip = this.MenuUser;
            this.Name = "Main";
            this.Text = "القائمة الرئيسية";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Shown += new System.EventHandler(this.Main_Shown);
            this.MenuUser.ResumeLayout(false);
            this.MenuUser.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip MenuUser;
        private System.Windows.Forms.ToolStripMenuItem ManagementUsersToolStripMenuItem;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ToolStripMenuItem ManagementItemsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ListItemsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ManagementAdminToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ClaimNotificationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem DetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ChangePasswordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem SignOutToolStripMenuItem;
    }
}

