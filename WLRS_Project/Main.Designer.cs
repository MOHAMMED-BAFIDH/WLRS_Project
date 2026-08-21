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
            this.ManagementUsersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ManagementItemsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.MenuUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // MenuUser
            // 
            this.MenuUser.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ManagementUsersToolStripMenuItem,
            this.ManagementItemsToolStripMenuItem});
            this.MenuUser.Location = new System.Drawing.Point(0, 0);
            this.MenuUser.Name = "MenuUser";
            this.MenuUser.Size = new System.Drawing.Size(1184, 28);
            this.MenuUser.TabIndex = 0;
            this.MenuUser.Text = "menuStrip1";
            // 
            // ManagementUsersToolStripMenuItem
            // 
            this.ManagementUsersToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.ManagementUsersToolStripMenuItem.Name = "ManagementUsersToolStripMenuItem";
            this.ManagementUsersToolStripMenuItem.Size = new System.Drawing.Size(98, 24);
            this.ManagementUsersToolStripMenuItem.Text = "أدارة حسابي";
            this.ManagementUsersToolStripMenuItem.Click += new System.EventHandler(this.ListUsersToolStripMenuItem_Click);
            // 
            // ManagementItemsToolStripMenuItem
            // 
            this.ManagementItemsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.ManagementItemsToolStripMenuItem.Name = "ManagementItemsToolStripMenuItem";
            this.ManagementItemsToolStripMenuItem.Size = new System.Drawing.Size(122, 24);
            this.ManagementItemsToolStripMenuItem.Text = "أدارة المفقودات";
            this.ManagementItemsToolStripMenuItem.Click += new System.EventHandler(this.ManagementItemsToolStripMenuItem_Click);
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
            this.Load += new System.EventHandler(this.Main_Load_1);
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
    }
}

