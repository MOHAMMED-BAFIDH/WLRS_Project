namespace WLRS_Project.Items
{
    partial class ItemInfo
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
            this.btnRequests = new Guna.UI2.WinForms.Guna2Button();
            this.btnCloes = new Guna.UI2.WinForms.Guna2Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnRequired = new Guna.UI2.WinForms.Guna2Button();
            this.ImageYouPost = new System.Windows.Forms.PictureBox();
            this.lblTitleHub = new System.Windows.Forms.Label();
            this.cbHubName = new Guna.UI2.WinForms.Guna2ComboBox();
            this.ctrlItemInfo1 = new WLRS_Project.Items.Controls.ctrlItemInfo();
            ((System.ComponentModel.ISupportInitialize)(this.ImageYouPost)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRequests
            // 
            this.btnRequests.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRequests.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.btnRequests.BorderRadius = 10;
            this.btnRequests.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRequests.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRequests.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRequests.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRequests.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.btnRequests.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRequests.ForeColor = System.Drawing.Color.White;
            this.btnRequests.Location = new System.Drawing.Point(431, 482);
            this.btnRequests.Name = "btnRequests";
            this.btnRequests.Size = new System.Drawing.Size(148, 33);
            this.btnRequests.TabIndex = 11;
            this.btnRequests.Text = "يخصني";
            this.btnRequests.Click += new System.EventHandler(this.btnRequests_Click);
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
            this.btnCloes.Location = new System.Drawing.Point(585, 482);
            this.btnCloes.Name = "btnCloes";
            this.btnCloes.Size = new System.Drawing.Size(148, 33);
            this.btnCloes.TabIndex = 19;
            this.btnCloes.Text = "خروج";
            this.btnCloes.Click += new System.EventHandler(this.btnCloes_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.lblTitle.Location = new System.Drawing.Point(365, 4);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(201, 29);
            this.lblTitle.TabIndex = 46;
            this.lblTitle.Text = "معلومات المفقود";
            // 
            // btnRequired
            // 
            this.btnRequired.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRequired.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.btnRequired.BorderRadius = 10;
            this.btnRequired.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRequired.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRequired.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRequired.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRequired.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnRequired.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRequired.ForeColor = System.Drawing.Color.White;
            this.btnRequired.Location = new System.Drawing.Point(11, 482);
            this.btnRequired.Name = "btnRequired";
            this.btnRequired.Size = new System.Drawing.Size(128, 33);
            this.btnRequired.TabIndex = 48;
            this.btnRequired.Text = "هذا الغرض مطلوب";
            this.btnRequired.Visible = false;
            this.btnRequired.Click += new System.EventHandler(this.btnRequired_Click);
            // 
            // ImageYouPost
            // 
            this.ImageYouPost.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ImageYouPost.Image = global::WLRS_Project.Properties.Resources.ImageYouPost;
            this.ImageYouPost.Location = new System.Drawing.Point(18, 19);
            this.ImageYouPost.Name = "ImageYouPost";
            this.ImageYouPost.Size = new System.Drawing.Size(74, 26);
            this.ImageYouPost.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ImageYouPost.TabIndex = 56;
            this.ImageYouPost.TabStop = false;
            // 
            // lblTitleHub
            // 
            this.lblTitleHub.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTitleHub.AutoSize = true;
            this.lblTitleHub.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleHub.Location = new System.Drawing.Point(294, 470);
            this.lblTitleHub.Name = "lblTitleHub";
            this.lblTitleHub.Size = new System.Drawing.Size(67, 16);
            this.lblTitleHub.TabIndex = 58;
            this.lblTitleHub.Text = "اختر الموقع";
            // 
            // cbHubName
            // 
            this.cbHubName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbHubName.BackColor = System.Drawing.Color.Transparent;
            this.cbHubName.BorderColor = System.Drawing.Color.Black;
            this.cbHubName.BorderRadius = 10;
            this.cbHubName.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbHubName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHubName.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbHubName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbHubName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbHubName.ForeColor = System.Drawing.Color.Black;
            this.cbHubName.ItemHeight = 30;
            this.cbHubName.Location = new System.Drawing.Point(150, 480);
            this.cbHubName.Name = "cbHubName";
            this.cbHubName.Size = new System.Drawing.Size(245, 36);
            this.cbHubName.TabIndex = 57;
            this.cbHubName.SelectedIndexChanged += new System.EventHandler(this.cbHubName_SelectedIndexChanged);
            // 
            // ctrlItemInfo1
            // 
            this.ctrlItemInfo1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ctrlItemInfo1.BackColor = System.Drawing.Color.White;
            this.ctrlItemInfo1.Location = new System.Drawing.Point(12, 51);
            this.ctrlItemInfo1.Name = "ctrlItemInfo1";
            this.ctrlItemInfo1.Size = new System.Drawing.Size(904, 407);
            this.ctrlItemInfo1.TabIndex = 0;
            // 
            // ItemInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(916, 527);
            this.Controls.Add(this.lblTitleHub);
            this.Controls.Add(this.cbHubName);
            this.Controls.Add(this.ImageYouPost);
            this.Controls.Add(this.btnRequired);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnCloes);
            this.Controls.Add(this.btnRequests);
            this.Controls.Add(this.ctrlItemInfo1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ItemInfo";
            this.Text = "معلومات المفقود";
            this.Load += new System.EventHandler(this.ItemInfo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ImageYouPost)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.ctrlItemInfo ctrlItemInfo1;
        private Guna.UI2.WinForms.Guna2Button btnRequests;
        private Guna.UI2.WinForms.Guna2Button btnCloes;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Button btnRequired;
        private System.Windows.Forms.PictureBox ImageYouPost;
        private System.Windows.Forms.Label lblTitleHub;
        private Guna.UI2.WinForms.Guna2ComboBox cbHubName;
    }
}