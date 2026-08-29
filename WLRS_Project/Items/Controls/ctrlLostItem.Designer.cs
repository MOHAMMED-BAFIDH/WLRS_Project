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
            this.ImageYouPost = new System.Windows.Forms.PictureBox();
            this.txtTitlePost = new Guna.UI2.WinForms.Guna2Button();
            this.label1 = new System.Windows.Forms.Label();
            this.llblDetails = new System.Windows.Forms.LinkLabel();
            this.ImageItem = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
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
            this.guna2Panel6.Controls.Add(this.label1);
            this.guna2Panel6.Controls.Add(this.llblDetails);
            this.guna2Panel6.Controls.Add(this.ImageItem);
            this.guna2Panel6.FillColor = System.Drawing.Color.White;
            this.guna2Panel6.Location = new System.Drawing.Point(3, 6);
            this.guna2Panel6.Name = "guna2Panel6";
            this.guna2Panel6.Size = new System.Drawing.Size(208, 217);
            this.guna2Panel6.TabIndex = 50;
            // 
            // ImageYouPost
            // 
            this.ImageYouPost.Image = global::WLRS_Project.Properties.Resources.ImageYouPost;
            this.ImageYouPost.Location = new System.Drawing.Point(90, 7);
            this.ImageYouPost.Name = "ImageYouPost";
            this.ImageYouPost.Size = new System.Drawing.Size(75, 20);
            this.ImageYouPost.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ImageYouPost.TabIndex = 55;
            this.ImageYouPost.TabStop = false;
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
            this.txtTitlePost.Location = new System.Drawing.Point(3, 154);
            this.txtTitlePost.Name = "txtTitlePost";
            this.txtTitlePost.Size = new System.Drawing.Size(185, 40);
            this.txtTitlePost.TabIndex = 53;
            this.txtTitlePost.Text = "[???]";
            this.txtTitlePost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTitlePost.Click += new System.EventHandler(this.btnTitlePost_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 11F);
            this.label1.Location = new System.Drawing.Point(133, 133);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 18);
            this.label1.TabIndex = 52;
            this.label1.Text = ":أعلان عن";
            // 
            // llblDetails
            // 
            this.llblDetails.AutoSize = true;
            this.llblDetails.Font = new System.Drawing.Font("Tahoma", 11F);
            this.llblDetails.Location = new System.Drawing.Point(62, 197);
            this.llblDetails.Name = "llblDetails";
            this.llblDetails.Size = new System.Drawing.Size(79, 18);
            this.llblDetails.TabIndex = 48;
            this.llblDetails.TabStop = true;
            this.llblDetails.Text = "تفاصيل اكثر";
            this.llblDetails.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llblDetails_LinkClicked);
            // 
            // ImageItem
            // 
            this.ImageItem.Image = global::WLRS_Project.Properties.Resources.Other;
            this.ImageItem.Location = new System.Drawing.Point(30, 10);
            this.ImageItem.Name = "ImageItem";
            this.ImageItem.Size = new System.Drawing.Size(135, 120);
            this.ImageItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ImageItem.TabIndex = 54;
            this.ImageItem.TabStop = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblTitle.Location = new System.Drawing.Point(82, -5);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(46, 18);
            this.lblTitle.TabIndex = 51;
            this.lblTitle.Text = "مفقود";
            // 
            // ctrlLostItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.guna2Panel6);
            this.Name = "ctrlLostItem";
            this.Size = new System.Drawing.Size(214, 227);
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
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label lblTitle;
        public Guna.UI2.WinForms.Guna2Button txtTitlePost;
        private System.Windows.Forms.PictureBox ImageYouPost;
    }
}
