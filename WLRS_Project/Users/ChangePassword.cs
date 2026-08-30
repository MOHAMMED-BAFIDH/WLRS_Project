using Business_WLRS;
using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WLRS_Project.Users
{
    public partial class ChangePassword : Form
    {
        private int _UserID;

        clsUsers_BLL _User = new clsUsers_BLL();

        private string _CurrentPassword ;

        public ChangePassword(int UserID)
        {
            InitializeComponent();

            _UserID = UserID;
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

        private async void ChangePassword_Load(object sender, EventArgs e)
        {
            ctrlUserCard1.LoadDataUserInfo(_UserID);

            _CurrentPassword = (await _User.FindUserAsync(_UserID))?.Password;

        }

        private void txtOldPassword_Validating(object sender, CancelEventArgs e)
        {
            
            if (txtOldPassword.Text != "")
            {
                if (_CurrentPassword != clsValidation.ComputeHash(txtOldPassword.Text))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtOldPassword, "!!كلمة السر غير صحيحه");
                }
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtOldPassword, "");
            }
        }

        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace( txtOldPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtOldPassword, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtOldPassword, "");
            }
        }

        private void txtPasswordConfirmation_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOldPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtOldPassword, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else if(txtNewPassword.Text != txtPasswordConfirmation.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPasswordConfirmation, "!!يحب ان تكون كلمات السر متشابهه للتاكيد");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtOldPassword, "");
            }
        }

        private void ChangePassword_Shown(object sender, EventArgs e)
        {
            txtOldPassword.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) { return; }

            if(_User.ChangePassword(_UserID,txtNewPassword.Text.Trim()))
            {
                MessageBox.Show("تم تغيير كلمة السر","تمت العملية",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("حدث خطأ ما؟؟", "حدث خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

            btnSave.Enabled = false;
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
