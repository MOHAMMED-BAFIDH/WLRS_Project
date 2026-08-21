using Business_WLRS;
using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WLRS_Project.Properties;
using WLRS_Project.Users;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace WLRS_Project.List_Users
{
    public partial class LoginScreen : Form
    {       

[DllImport("user32.dll")]
    public static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HT_CAPTION = 0x2;

    private void DragForm_MouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && !(ActiveControl is Button))
            {
                this.SelectNextControl(ActiveControl, true, true, true, true);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        public LoginScreen()
        {
            InitializeComponent();
        }

        /* private void GetAllUsers()
         {
            clsUsers_BLL Users = new clsUsers_BLL();

             _dtAllUsers = Users.GetAllUsers();

             dgvUsers.DataSource = _dtAllUsers;

             if (dgvUsers.Rows.Count > 0)
             {
                 dgvUsers.EnableHeadersVisualStyles = false;

                 dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                 dgvUsers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

                 dgvUsers.ColumnHeadersHeight = 45;
                 dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

                 dgvUsers.RowTemplate.Height = 40;

                 dgvUsers.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                 dgvUsers.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                 dgvUsers.DefaultCellStyle.Font = new Font("Cairo", 10, FontStyle.Regular);
                 dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Cairo", 10, FontStyle.Bold);

                 dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 76, 129);
                 dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

                 dgvUsers.DefaultCellStyle.SelectionBackColor = Color.RoyalBlue;
                 dgvUsers.DefaultCellStyle.SelectionForeColor = Color.White;

                 dgvUsers.GridColor = Color.Gainsboro;
             }

         }*/

        private void btnCloes_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (! this.ValidateChildren() ){ return;}

            clsUsers_BLL User = new clsUsers_BLL();

            clsGeneralUser.Users = User.IsExistUserByEmailOrPhoneAndPassword(txtEmailOrPhone.Text.Trim(), txtPassword.Text.Trim());

            if (clsGeneralUser.Users.UserID > 0)
            { 
                Form frm = new Main();

                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("لايوجد حساب بهذه المعلومات","!! حدث خطأ",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void LinklblLoginBy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtEmailOrPhone.Text = "";

            if (LinklblLoginBy.Text == "الدخول برقم الهاتف")
            {
                LinklblLoginBy.Text = "الدخول بالبريد";
                lblLoginEmailOrPhone.Text = "رقم الهتف";

                txtEmailOrPhone.MaxLength = 12;

               // txtEmailOrPhone.IconRight = Resources.Phone_32;
            }
            else
            {
                LinklblLoginBy.Text = "الدخول برقم الهاتف";
                lblLoginEmailOrPhone.Text = "البريد الاكتروني";
                //txtEmailOrPhone.IconRight = Resources.Email_32;
            }
        }

        private void txtEmailOrPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
           
            if(lblLoginEmailOrPhone.Text == "رقم الهتف")
            {
                if(!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void txtEmailOrPhone_Validating(object sender, CancelEventArgs e)
        {
            if (lblLoginEmailOrPhone.Text == "البريد الاكتروني")
            {
                if (txtEmailOrPhone.Text == "")
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtEmailOrPhone, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
                }
                else if (!clsValidation.ValidateEmail(txtEmailOrPhone.Text))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtEmailOrPhone, "<@gmail.com> ,صيغة البريد الاكتروني غير صحيحة");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider1.SetError(txtEmailOrPhone, "");
                }
            }
            else
            {
                if (txtEmailOrPhone.Text == "")
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtEmailOrPhone, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider1.SetError(txtEmailOrPhone, "");
                }
            }
        }

        private void LinklblAddUser_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           Form frm = new AddNewUpdateUser();

            frm.ShowDialog();
        }

        private void LoginScreen_Shown(object sender, EventArgs e)
        {
            txtEmailOrPhone.Text = "ftko56qy@gmail.com";
            txtPassword.Text = "1234";

            txtEmailOrPhone.Focus();
            btnCloes.CausesValidation = false;
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtPassword.Text == "")
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }            
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, "");
            }
        }
    }
}
