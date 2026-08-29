namespace WLRS_Project.List_Users
{
    partial class LoginScreen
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
            this.btnLogin = new Guna.UI2.WinForms.Guna2Button();
            this.label2 = new System.Windows.Forms.Label();
            this.LinklblLoginBy = new System.Windows.Forms.LinkLabel();
            this.LinklblAddUser = new System.Windows.Forms.LinkLabel();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblLoginEmailOrPhone = new System.Windows.Forms.Label();
            this.txtEmailOrPhone = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnCloes = new Guna.UI2.WinForms.Guna2Button();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLogin
            // 
            this.btnLogin.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnLogin.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.btnLogin.BorderRadius = 10;
            this.btnLogin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLogin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLogin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLogin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLogin.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(56, 305);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(236, 33);
            this.btnLogin.TabIndex = 24;
            this.btnLogin.Text = "تسجيل";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(225, 158);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 14);
            this.label2.TabIndex = 25;
            this.label2.Text = "كلمة السر";
            // 
            // LinklblLoginBy
            // 
            this.LinklblLoginBy.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LinklblLoginBy.AutoSize = true;
            this.LinklblLoginBy.Font = new System.Drawing.Font("Tahoma", 11F);
            this.LinklblLoginBy.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.LinklblLoginBy.LinkColor = System.Drawing.Color.Gray;
            this.LinklblLoginBy.Location = new System.Drawing.Point(110, 134);
            this.LinklblLoginBy.Name = "LinklblLoginBy";
            this.LinklblLoginBy.Size = new System.Drawing.Size(125, 18);
            this.LinklblLoginBy.TabIndex = 21;
            this.LinklblLoginBy.TabStop = true;
            this.LinklblLoginBy.Text = "الدخول برقم الهاتف";
            this.LinklblLoginBy.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.LinklblLoginBy.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinklblLoginBy_LinkClicked);
            // 
            // LinklblAddUser
            // 
            this.LinklblAddUser.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LinklblAddUser.AutoSize = true;
            this.LinklblAddUser.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LinklblAddUser.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.LinklblAddUser.LinkColor = System.Drawing.Color.Gray;
            this.LinklblAddUser.Location = new System.Drawing.Point(110, 259);
            this.LinklblAddUser.Name = "LinklblAddUser";
            this.LinklblAddUser.Size = new System.Drawing.Size(140, 18);
            this.LinklblAddUser.TabIndex = 20;
            this.LinklblAddUser.TabStop = true;
            this.LinklblAddUser.Text = "تسجيل بحساب جديد";
            this.LinklblAddUser.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinklblAddUser_LinkClicked);
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(21)))), ((int)(((byte)(39)))));
            this.guna2Panel1.BorderRadius = 15;
            this.guna2Panel1.Controls.Add(this.lblLoginEmailOrPhone);
            this.guna2Panel1.Controls.Add(this.txtEmailOrPhone);
            this.guna2Panel1.Controls.Add(this.btnLogin);
            this.guna2Panel1.Controls.Add(this.LinklblAddUser);
            this.guna2Panel1.Controls.Add(this.label2);
            this.guna2Panel1.Controls.Add(this.LinklblLoginBy);
            this.guna2Panel1.Controls.Add(this.txtPassword);
            this.guna2Panel1.CustomBorderColor = System.Drawing.Color.LightGray;
            this.guna2Panel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(10)))), ((int)(((byte)(20)))), ((int)(((byte)(35)))));
            this.guna2Panel1.ForeColor = System.Drawing.Color.White;
            this.guna2Panel1.Location = new System.Drawing.Point(387, 12);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(363, 412);
            this.guna2Panel1.TabIndex = 27;
            // 
            // lblLoginEmailOrPhone
            // 
            this.lblLoginEmailOrPhone.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblLoginEmailOrPhone.AutoSize = true;
            this.lblLoginEmailOrPhone.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoginEmailOrPhone.Location = new System.Drawing.Point(196, 77);
            this.lblLoginEmailOrPhone.Name = "lblLoginEmailOrPhone";
            this.lblLoginEmailOrPhone.Size = new System.Drawing.Size(96, 14);
            this.lblLoginEmailOrPhone.TabIndex = 27;
            this.lblLoginEmailOrPhone.Text = "البريد الاكتروني";
            // 
            // txtEmailOrPhone
            // 
            this.txtEmailOrPhone.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtEmailOrPhone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(28)))), ((int)(((byte)(46)))));
            this.txtEmailOrPhone.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(160)))), ((int)(((byte)(89)))));
            this.txtEmailOrPhone.BorderRadius = 10;
            this.txtEmailOrPhone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmailOrPhone.DefaultText = "";
            this.txtEmailOrPhone.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtEmailOrPhone.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtEmailOrPhone.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEmailOrPhone.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEmailOrPhone.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEmailOrPhone.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtEmailOrPhone.ForeColor = System.Drawing.Color.Black;
            this.txtEmailOrPhone.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEmailOrPhone.IconRight = global::WLRS_Project.Properties.Resources.Email_32;
            this.txtEmailOrPhone.IconRightSize = new System.Drawing.Size(29, 29);
            this.txtEmailOrPhone.Location = new System.Drawing.Point(56, 94);
            this.txtEmailOrPhone.Name = "txtEmailOrPhone";
            this.txtEmailOrPhone.PlaceholderForeColor = System.Drawing.Color.Black;
            this.txtEmailOrPhone.PlaceholderText = "";
            this.txtEmailOrPhone.SelectedText = "";
            this.txtEmailOrPhone.Size = new System.Drawing.Size(236, 37);
            this.txtEmailOrPhone.TabIndex = 22;
            this.txtEmailOrPhone.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEmailOrPhone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEmailOrPhone_KeyPress);
            this.txtEmailOrPhone.Validating += new System.ComponentModel.CancelEventHandler(this.txtEmailOrPhone_Validating);
            // 
            // txtPassword
            // 
            this.txtPassword.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(160)))), ((int)(((byte)(89)))));
            this.txtPassword.BorderRadius = 10;
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.DefaultText = "";
            this.txtPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtPassword.ForeColor = System.Drawing.Color.Black;
            this.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPassword.IconRight = global::WLRS_Project.Properties.Resources.Password_32;
            this.txtPassword.IconRightSize = new System.Drawing.Size(32, 32);
            this.txtPassword.Location = new System.Drawing.Point(56, 175);
            this.txtPassword.MaxLength = 30;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.PlaceholderForeColor = System.Drawing.Color.Black;
            this.txtPassword.PlaceholderText = "";
            this.txtPassword.SelectedText = "";
            this.txtPassword.Size = new System.Drawing.Size(236, 34);
            this.txtPassword.TabIndex = 23;
            this.txtPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtPassword_Validating);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // btnCloes
            // 
            this.btnCloes.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCloes.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCloes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCloes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCloes.FillColor = System.Drawing.Color.Black;
            this.btnCloes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCloes.ForeColor = System.Drawing.Color.White;
            this.btnCloes.Image = global::WLRS_Project.Properties.Resources.Close_64;
            this.btnCloes.ImageSize = new System.Drawing.Size(30, 30);
            this.btnCloes.Location = new System.Drawing.Point(786, -1);
            this.btnCloes.Name = "btnCloes";
            this.btnCloes.Size = new System.Drawing.Size(34, 29);
            this.btnCloes.TabIndex = 28;
            this.btnCloes.Click += new System.EventHandler(this.btnCloes_Click);
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2PictureBox1.Image = global::WLRS_Project.Properties.Resources.Login;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(0, 0);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(818, 462);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 19;
            this.guna2PictureBox1.TabStop = false;
            this.guna2PictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DragForm_MouseDown);
            // 
            // LoginScreen
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(818, 462);
            this.Controls.Add(this.btnCloes);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.guna2PictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginScreen";
            this.Text = "Login Screen";
            this.Shown += new System.EventHandler(this.LoginScreen_Shown);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2Button btnLogin;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtEmailOrPhone;
        private System.Windows.Forms.LinkLabel LinklblLoginBy;
        private System.Windows.Forms.LinkLabel LinklblAddUser;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Label lblLoginEmailOrPhone;
        private Guna.UI2.WinForms.Guna2Button btnCloes;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}