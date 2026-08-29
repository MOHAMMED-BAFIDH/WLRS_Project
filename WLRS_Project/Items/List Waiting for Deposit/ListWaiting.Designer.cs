namespace WLRS_Project.Items.List_Waiting_for_Deposit
{
    partial class ListWaiting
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
            this.lblTitleData = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvWaitingItems = new Guna.UI2.WinForms.Guna2DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.DetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.txtClaimCode = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblRecordCount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCloes = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWaitingItems)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitleData
            // 
            this.lblTitleData.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTitleData.AutoSize = true;
            this.lblTitleData.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleData.ForeColor = System.Drawing.Color.Maroon;
            this.lblTitleData.Location = new System.Drawing.Point(440, 275);
            this.lblTitleData.Name = "lblTitleData";
            this.lblTitleData.Size = new System.Drawing.Size(224, 29);
            this.lblTitleData.TabIndex = 53;
            this.lblTitleData.Text = "...لاتوجد أمانات بعد";
            this.lblTitleData.Visible = false;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(955, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 14);
            this.label1.TabIndex = 52;
            this.label1.Text = "Code ابحث على";
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.lblTitle.Location = new System.Drawing.Point(429, 39);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(235, 29);
            this.lblTitle.TabIndex = 50;
            this.lblTitle.Text = "قائمة منتظرة الايداع";
            // 
            // dgvWaitingItems
            // 
            this.dgvWaitingItems.AllowUserToAddRows = false;
            this.dgvWaitingItems.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvWaitingItems.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvWaitingItems.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvWaitingItems.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvWaitingItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvWaitingItems.ColumnHeadersHeight = 4;
            this.dgvWaitingItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvWaitingItems.ContextMenuStrip = this.contextMenuStrip1;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvWaitingItems.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvWaitingItems.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvWaitingItems.Location = new System.Drawing.Point(14, 121);
            this.dgvWaitingItems.Name = "dgvWaitingItems";
            this.dgvWaitingItems.ReadOnly = true;
            this.dgvWaitingItems.RowHeadersVisible = false;
            this.dgvWaitingItems.Size = new System.Drawing.Size(1099, 391);
            this.dgvWaitingItems.TabIndex = 49;
            this.dgvWaitingItems.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvWaitingItems.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Tahoma", 8F);
            this.dgvWaitingItems.ThemeStyle.HeaderStyle.Height = 4;
            this.dgvWaitingItems.ThemeStyle.ReadOnly = true;
            this.dgvWaitingItems.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Tahoma", 8F);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.DetailsToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(112, 26);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // DetailsToolStripMenuItem
            // 
            this.DetailsToolStripMenuItem.Name = "DetailsToolStripMenuItem";
            this.DetailsToolStripMenuItem.Size = new System.Drawing.Size(111, 22);
            this.DetailsToolStripMenuItem.Text = "تفاصيل";
            this.DetailsToolStripMenuItem.Click += new System.EventHandler(this.DetailsToolStripMenuItem_Click);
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
            this.txtClaimCode.Location = new System.Drawing.Point(872, 85);
            this.txtClaimCode.Name = "txtClaimCode";
            this.txtClaimCode.PlaceholderText = "";
            this.txtClaimCode.SelectedText = "";
            this.txtClaimCode.Size = new System.Drawing.Size(218, 30);
            this.txtClaimCode.TabIndex = 51;
            this.txtClaimCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtClaimCode.TextChanged += new System.EventHandler(this.txtClaimCode_TextChanged_1);
            this.txtClaimCode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtClaimCode_KeyPress_1);
            // 
            // lblRecordCount
            // 
            this.lblRecordCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordCount.AutoSize = true;
            this.lblRecordCount.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordCount.Location = new System.Drawing.Point(1039, 521);
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Size = new System.Drawing.Size(40, 16);
            this.lblRecordCount.TabIndex = 55;
            this.lblRecordCount.Text = "[???]";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1077, 521);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 16);
            this.label2.TabIndex = 56;
            this.label2.Text = ":العدد";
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
            this.btnCloes.Location = new System.Drawing.Point(456, 518);
            this.btnCloes.Name = "btnCloes";
            this.btnCloes.Size = new System.Drawing.Size(148, 33);
            this.btnCloes.TabIndex = 57;
            this.btnCloes.Text = "خروج";
            this.btnCloes.Click += new System.EventHandler(this.btnCloes_Click);
            // 
            // ListWaiting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1127, 563);
            this.Controls.Add(this.btnCloes);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblRecordCount);
            this.Controls.Add(this.lblTitleData);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtClaimCode);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvWaitingItems);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ListWaiting";
            this.Text = "ListWaiting";
            this.Load += new System.EventHandler(this.ListWaiting_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWaitingItems)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitleData;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txtClaimCode;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2DataGridView dgvWaitingItems;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem DetailsToolStripMenuItem;
        private System.Windows.Forms.Label lblRecordCount;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2Button btnCloes;
    }
}