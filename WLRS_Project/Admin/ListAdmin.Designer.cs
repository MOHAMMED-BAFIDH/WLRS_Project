namespace WLRS_Project.Admin
{
    partial class ListAdmin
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvAdmin = new Guna.UI2.WinForms.Guna2DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.AddAdminToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.EditAdminToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteAdminToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblRecordCount = new System.Windows.Forms.Label();
            this.btnCloes = new Guna.UI2.WinForms.Guna2Button();
            this.label3 = new System.Windows.Forms.Label();
            this.pbAddAdmin = new System.Windows.Forms.PictureBox();
            this.txtClaimCode = new Guna.UI2.WinForms.Guna2TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdmin)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbAddAdmin)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAdmin
            // 
            this.dgvAdmin.AllowUserToAddRows = false;
            this.dgvAdmin.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvAdmin.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAdmin.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvAdmin.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAdmin.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAdmin.ColumnHeadersHeight = 4;
            this.dgvAdmin.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvAdmin.ContextMenuStrip = this.contextMenuStrip1;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAdmin.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvAdmin.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvAdmin.Location = new System.Drawing.Point(12, 121);
            this.dgvAdmin.Name = "dgvAdmin";
            this.dgvAdmin.ReadOnly = true;
            this.dgvAdmin.RowHeadersVisible = false;
            this.dgvAdmin.Size = new System.Drawing.Size(1184, 372);
            this.dgvAdmin.TabIndex = 55;
            this.dgvAdmin.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvAdmin.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Tahoma", 8F);
            this.dgvAdmin.ThemeStyle.HeaderStyle.Height = 4;
            this.dgvAdmin.ThemeStyle.ReadOnly = true;
            this.dgvAdmin.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Tahoma", 8F);
            this.dgvAdmin.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAdmin_CellContentClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AddAdminToolStripMenuItem1,
            this.EditAdminToolStripMenuItem,
            this.DetailsToolStripMenuItem,
            this.DeleteAdminToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(131, 92);
            // 
            // AddAdminToolStripMenuItem1
            // 
            this.AddAdminToolStripMenuItem1.Name = "AddAdminToolStripMenuItem1";
            this.AddAdminToolStripMenuItem1.Size = new System.Drawing.Size(130, 22);
            this.AddAdminToolStripMenuItem1.Text = "أضافة قسم";
            this.AddAdminToolStripMenuItem1.Click += new System.EventHandler(this.AddAdminToolStripMenuItem1_Click);
            // 
            // EditAdminToolStripMenuItem
            // 
            this.EditAdminToolStripMenuItem.Name = "EditAdminToolStripMenuItem";
            this.EditAdminToolStripMenuItem.Size = new System.Drawing.Size(130, 22);
            this.EditAdminToolStripMenuItem.Text = "تعديل";
            this.EditAdminToolStripMenuItem.Click += new System.EventHandler(this.EditAdminToolStripMenuItem_Click);
            // 
            // DetailsToolStripMenuItem
            // 
            this.DetailsToolStripMenuItem.Name = "DetailsToolStripMenuItem";
            this.DetailsToolStripMenuItem.Size = new System.Drawing.Size(130, 22);
            this.DetailsToolStripMenuItem.Text = "تفاصيل";
            this.DetailsToolStripMenuItem.Click += new System.EventHandler(this.DetailsToolStripMenuItem_Click);
            // 
            // DeleteAdminToolStripMenuItem
            // 
            this.DeleteAdminToolStripMenuItem.Name = "DeleteAdminToolStripMenuItem";
            this.DeleteAdminToolStripMenuItem.Size = new System.Drawing.Size(130, 22);
            this.DeleteAdminToolStripMenuItem.Text = "حذف";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.label2.Location = new System.Drawing.Point(472, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(193, 29);
            this.label2.TabIndex = 56;
            this.label2.Text = "قائمة المشرفين";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1154, 496);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 16);
            this.label1.TabIndex = 66;
            this.label1.Text = ":العدد";
            // 
            // lblRecordCount
            // 
            this.lblRecordCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordCount.AutoSize = true;
            this.lblRecordCount.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordCount.Location = new System.Drawing.Point(1116, 496);
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Size = new System.Drawing.Size(40, 16);
            this.lblRecordCount.TabIndex = 65;
            this.lblRecordCount.Text = "[???]";
            // 
            // btnCloes
            // 
            this.btnCloes.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnCloes.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.btnCloes.BorderRadius = 10;
            this.btnCloes.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCloes.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCloes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCloes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCloes.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCloes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCloes.ForeColor = System.Drawing.Color.White;
            this.btnCloes.Location = new System.Drawing.Point(492, 499);
            this.btnCloes.Name = "btnCloes";
            this.btnCloes.Size = new System.Drawing.Size(148, 33);
            this.btnCloes.TabIndex = 64;
            this.btnCloes.Text = "خروج";
            this.btnCloes.Click += new System.EventHandler(this.btnCloes_Click);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1061, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 14);
            this.label3.TabIndex = 68;
            this.label3.Text = "Code ابحث على";
            // 
            // pbAddAdmin
            // 
            this.pbAddAdmin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbAddAdmin.Image = global::WLRS_Project.Properties.Resources.Add_Person_72;
            this.pbAddAdmin.Location = new System.Drawing.Point(12, 67);
            this.pbAddAdmin.Name = "pbAddAdmin";
            this.pbAddAdmin.Size = new System.Drawing.Size(53, 48);
            this.pbAddAdmin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbAddAdmin.TabIndex = 72;
            this.pbAddAdmin.TabStop = false;
            this.pbAddAdmin.Click += new System.EventHandler(this.pbAddAdmin_Click);
            // 
            // txtClaimCode
            // 
            this.txtClaimCode.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtClaimCode.BorderColor = System.Drawing.Color.Black;
            this.txtClaimCode.BorderRadius = 10;
            this.txtClaimCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtClaimCode.DefaultText = "";
            this.txtClaimCode.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtClaimCode.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtClaimCode.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtClaimCode.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtClaimCode.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtClaimCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtClaimCode.ForeColor = System.Drawing.Color.Black;
            this.txtClaimCode.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtClaimCode.IconLeftSize = new System.Drawing.Size(30, 30);
            this.txtClaimCode.IconRight = global::WLRS_Project.Properties.Resources.Number_32;
            this.txtClaimCode.IconRightSize = new System.Drawing.Size(30, 30);
            this.txtClaimCode.Location = new System.Drawing.Point(978, 85);
            this.txtClaimCode.Name = "txtClaimCode";
            this.txtClaimCode.PlaceholderText = "";
            this.txtClaimCode.SelectedText = "";
            this.txtClaimCode.Size = new System.Drawing.Size(218, 30);
            this.txtClaimCode.TabIndex = 67;
            this.txtClaimCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ListAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1208, 543);
            this.Controls.Add(this.pbAddAdmin);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtClaimCode);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblRecordCount);
            this.Controls.Add(this.btnCloes);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvAdmin);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ListAdmin";
            this.Text = "ListAdmin";
            this.Load += new System.EventHandler(this.ListAdmin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdmin)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbAddAdmin)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridView dgvAdmin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblRecordCount;
        private Guna.UI2.WinForms.Guna2Button btnCloes;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox txtClaimCode;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem DetailsToolStripMenuItem;
        private System.Windows.Forms.PictureBox pbAddAdmin;
        private System.Windows.Forms.ToolStripMenuItem AddAdminToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem EditAdminToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem DeleteAdminToolStripMenuItem;
    }
}