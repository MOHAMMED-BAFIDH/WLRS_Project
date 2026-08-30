namespace WLRS_Project.Items.Controls
{
    partial class ctrlLostItem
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.guna2Panel6 = new Guna.UI2.WinForms.Guna2Panel();
            this.txtTitlePost = new Guna.UI2.WinForms.Guna2Button();
            this.llblDetails = new System.Windows.Forms.LinkLabel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.ImageYouPost = new System.Windows.Forms.PictureBox();
            this.ImageItem = new System.Windows.Forms.PictureBox();
            this.guna2Panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ImageYouPost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImageItem)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Panel6
            // 
            this.guna2Panel6.BorderColor = System.Drawing.Color.LightGray;
            this.guna2Panel6.BorderRadius = 15;
            this.guna2Panel6.BorderThickness = 1;
            this.guna2Panel6.Controls.Add(this.ImageYouPost);
            this.guna2Panel6.Controls.Add(this.txtTitlePost);
            this.guna2Panel6.Controls.Add(this.llblDetails);
            this.guna2Panel6.Controls.Add(this.ImageItem);
            this.guna2Panel6.FillColor = System.Drawing.Color.White;
            this.guna2Panel6.Location = new System.Drawing.Point(3, 13);
            this.guna2Panel6.Name = "guna2Panel6";
            this.guna2Panel6.Size = new System.Drawing.Size(196, 197);
            this.guna2Panel6.TabIndex = 50;
            // 
            // txtTitlePost
            // 
            this.txtTitlePost.BorderRadius = 10;
            this.txtTitlePost.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.txtTitlePost.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.txtTitlePost.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.txtTitlePost.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.txtTitlePost.FillColor = System.Drawing.Color.White;
            this.txtTitlePost.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTitlePost.ForeColor = System.Drawing.Color.Black;
            this.txtTitlePost.Location = new System.Drawing.Point(5, 138);
            this.txtTitlePost.Name = "txtTitlePost";
            this.txtTitlePost.Size = new System.Drawing.Size(185, 28);
            this.txtTitlePost.TabIndex = 53;
            this.txtTitlePost.Text = "[???]";
            this.txtTitlePost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTitlePost.Click += new System.EventHandler(this.btnTitlePost_Click);
            // 
            // llblDetails
            // 
            this.llblDetails.AutoSize = true;
            this.llblDetails.Font = new System.Drawing.Font("Tahoma", 11F);
            this.llblDetails.Location = new System.Drawing.Point(47, 169);
            this.llblDetails.Name = "llblDetails";
            this.llblDetails.Size = new System.Drawing.Size(98, 18);
            this.llblDetails.TabIndex = 48;
            this.llblDetails.TabStop = true;
            this.llblDetails.Text = "عرض التفاصيل";
            this.llblDetails.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llblDetails_LinkClicked);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblTitle.Location = new System.Drawing.Point(63, -1);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(85, 18);
            this.lblTitle.TabIndex = 51;
            this.lblTitle.Text = " بلاغ مفقود ";
            // 
            // ImageYouPost
            // 
            this.ImageYouPost.Image = global::WLRS_Project.Properties.Resources.ImageYouPost;
            this.ImageYouPost.Location = new System.Drawing.Point(90, 12);
            this.ImageYouPost.Name = "ImageYouPost";
            this.ImageYouPost.Size = new System.Drawing.Size(75, 20);
            this.ImageYouPost.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ImageYouPost.TabIndex = 55;
            this.ImageYouPost.TabStop = false;
            // 
            // ImageItem
            // 
            this.ImageItem.Image = global::WLRS_Project.Properties.Resources.Other;
            this.ImageItem.Location = new System.Drawing.Point(30, 15);
            this.ImageItem.Name = "ImageItem";
            this.ImageItem.Size = new System.Drawing.Size(135, 120);
            this.ImageItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ImageItem.TabIndex = 54;
            this.ImageItem.TabStop = false;
            // 
            // ctrlLostItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.guna2Panel6);
            this.Name = "ctrlLostItem";
            this.Size = new System.Drawing.Size(202, 215);
            this.guna2Panel6.ResumeLayout(false);
            this.guna2Panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ImageYouPost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImageItem)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Panel guna2Panel6;
        private System.Windows.Forms.LinkLabel llblDetails;
        private System.Windows.Forms.PictureBox ImageItem;
        public System.Windows.Forms.Label lblTitle;
        public Guna.UI2.WinForms.Guna2Button txtTitlePost;
        private System.Windows.Forms.PictureBox ImageYouPost;
    }
}
