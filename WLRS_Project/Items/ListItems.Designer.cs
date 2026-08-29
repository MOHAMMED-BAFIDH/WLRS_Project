namespace WLRS_Project.Items
{
    partial class ListItems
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
            this.plWaiting = new Guna.UI2.WinForms.Guna2Panel();
            this.label16 = new System.Windows.Forms.Label();
            this.plDeoosit = new Guna.UI2.WinForms.Guna2Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.plWaiting.SuspendLayout();
            this.plDeoosit.SuspendLayout();
            this.SuspendLayout();
            // 
            // plWaiting
            // 
            this.plWaiting.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.plWaiting.BorderColor = System.Drawing.Color.LightGray;
            this.plWaiting.BorderRadius = 15;
            this.plWaiting.BorderThickness = 1;
            this.plWaiting.Controls.Add(this.label16);
            this.plWaiting.FillColor = System.Drawing.Color.White;
            this.plWaiting.Location = new System.Drawing.Point(507, 136);
            this.plWaiting.Name = "plWaiting";
            this.plWaiting.Size = new System.Drawing.Size(305, 152);
            this.plWaiting.TabIndex = 7;
            this.plWaiting.Click += new System.EventHandler(this.plWaiting_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(63, 68);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(206, 19);
            this.label16.TabIndex = 1;
            this.label16.Text = "جدول أمانات منتظرة الايداع";
            // 
            // plDeoosit
            // 
            this.plDeoosit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.plDeoosit.BorderColor = System.Drawing.Color.LightGray;
            this.plDeoosit.BorderRadius = 15;
            this.plDeoosit.BorderThickness = 1;
            this.plDeoosit.Controls.Add(this.label1);
            this.plDeoosit.FillColor = System.Drawing.Color.White;
            this.plDeoosit.Location = new System.Drawing.Point(140, 136);
            this.plDeoosit.Name = "plDeoosit";
            this.plDeoosit.Size = new System.Drawing.Size(305, 152);
            this.plDeoosit.TabIndex = 8;
            this.plDeoosit.Click += new System.EventHandler(this.plDeoosit_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(46, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(205, 19);
            this.label1.TabIndex = 2;
            this.label1.Text = "جدول أمانات مودعة جاهزة";
            // 
            // ListItems
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(931, 407);
            this.Controls.Add(this.plDeoosit);
            this.Controls.Add(this.plWaiting);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ListItems";
            this.Text = "ListItems";
            this.Load += new System.EventHandler(this.ListItems_Load);
            this.plWaiting.ResumeLayout(false);
            this.plWaiting.PerformLayout();
            this.plDeoosit.ResumeLayout(false);
            this.plDeoosit.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel plWaiting;
        private System.Windows.Forms.Label label16;
        private Guna.UI2.WinForms.Guna2Panel plDeoosit;
        private System.Windows.Forms.Label label1;
    }
}