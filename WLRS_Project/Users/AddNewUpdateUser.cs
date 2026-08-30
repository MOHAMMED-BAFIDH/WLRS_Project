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
    public partial class AddNewUpdateUser : Form
    {
        private enum enMode { AddNew =1,Update =2}

        private enMode Mode = enMode.AddNew;

        public class UserInfoLoginEventArgs : EventArgs
        {
            public string Email { get;}
            public string Phone { get;}
            public string Password { get;}

            public UserInfoLoginEventArgs(string Email,string Phone,string Password)
            {
                this.Email = Email;
                this.Phone = Phone;
                this.Password = Password;
            }
        }

        public delegate void de_UserInfoLogin(object sender,UserInfoLoginEventArgs e);

        public event de_UserInfoLogin OnUserInfoLogin;


        private clsUsersEntities _UserEntity = new clsUsersEntities();

        private clsUsers_BLL _User = new clsUsers_BLL();

        private int _UserID;

        public AddNewUpdateUser()
        {
            InitializeComponent();

            Mode = enMode.AddNew;
        }

        public AddNewUpdateUser(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
            Mode = enMode.Update;
        }

        private async void LoadAllDistrict()
        {
            clsLocation_BLL Location = new clsLocation_BLL();

           DataTable AllDistrict = await Location.GetAllDistrictAsync();

            foreach(DataRow row in  AllDistrict.Rows)
            {
                cbDistrict.Items.Add(row["District"].ToString());
            }
            
            cbDistrict.SelectedIndex = 0;
        }

        private async void LoadDataUser()
        {
            this.Text = "تعديل البيانات";
            lblTitle.Text = "تعديل البيانات";

            _UserEntity = await _User.FindUserAsync(_UserID);

            txtFirstName.Text = _UserEntity.FirstName;
            txtSecondName.Text = _UserEntity.SecondName;
            txtThirdName.Text = _UserEntity.ThirdName;
            txtLastName.Text = _UserEntity.LastName;
            txtPhone.Text = _UserEntity.Phone;
            txtEmail.Text = _UserEntity.Email;
            txtAreaName.Text = _UserEntity.AreaName;

            cbDistrict.Enabled = false;
            txtPassword.Visible = false;
            txtPasswordConfirmation.Visible = false;
            lblPass.Visible = false;
            lblPassCon.Visible = false;
        }

        private void AddNewUpdateUser_Load(object sender, EventArgs e)
        {
            LoadAllDistrict();

            if (Mode  == enMode.Update)
            {
                LoadDataUser();
            }
        }

        private void AddNewUpdateUser_Shown(object sender, EventArgs e)
        {
            if (Mode == enMode.AddNew) { txtFirstName.Focus(); } 
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren(ValidationConstraints.Enabled | ValidationConstraints.Visible)) { return ;}

            _UserEntity.FirstName = txtFirstName.Text.Trim();
            _UserEntity.SecondName = txtSecondName.Text.Trim();
            _UserEntity.ThirdName = txtThirdName.Text.Trim();
            _UserEntity.LastName = txtLastName.Text.Trim();
            _UserEntity.Phone = txtPhone.Text.Trim();
            _UserEntity.Email = txtEmail.Text.Trim();
            _UserEntity.AreaName = txtAreaName.Text.Trim();
            

            if (Mode == enMode.AddNew)
            {
                _UserEntity.Password = txtPassword.Text.Trim();

                clsLocation_BLL Location = new clsLocation_BLL();

                _UserEntity.LocationID = await Location.GetLocationIDByLocationNameAsync(cbDistrict.Text);

                if (await _User.SaveUserAsync(_UserEntity))
                {
                    Mode = enMode.Update;
                    this.Text = "تعديل البيانات";
                    lblTitle.Text = "تعديل البيانات";
                    cbDistrict.Enabled = false;

                    MessageBox.Show("تمت أضافتك بنجاح","تمت العملية بنجاح",MessageBoxButtons.OK,MessageBoxIcon.Information);

                    if (OnUserInfoLogin != null)
                    {
                        OnUserInfoLogin?.Invoke(this, new UserInfoLoginEventArgs( _UserEntity.Email, _UserEntity.Phone,txtPassword.Text.Trim()));
                    }

                    return;
                }
                else
                    MessageBox.Show("حدث خطأ عند الاضافة", "حدث خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if(Mode == enMode.Update)
            {
                _UserEntity.Mode = global::enMode.Update;

                if (await _User.SaveUserAsync(_UserEntity))
                {
                    MessageBox.Show("تمت التعديل بنجاح", "تمت العملية بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else
                    MessageBox.Show("حدث خطأ عند التعديل", "حدث خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if(keyData == Keys.Enter && !(ActiveControl is Button))
            {
                this.SelectNextControl(ActiveControl,true,true,true,true);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void txtFirstName_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrWhiteSpace( txtFirstName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFirstName, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtFirstName, "");
            } 
        }

        private void txtSecondName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSecondName.Text ))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtSecondName, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtSecondName, "");
            }
        }

        private void txtThirdName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtThirdName.Text ))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtThirdName, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtThirdName, "");
            }
        }

        private void txtLastName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text ))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtLastName, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtLastName, "");
            }
        }

        private void txtPhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text ))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPhone, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else if(_User.CheckPhoneIsExist(txtPhone.Text)&& Mode == enMode.AddNew)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPhone, "رقم الهاتف مسجل من قبل لا يمكنك التسجيل به");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPhone, "");
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtEmail.Text )) { return; }

            if (!clsValidation.ValidateEmail(txtEmail.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "<@gmail.com> ,صيغة البريد الاكتروني غير صحيحة");
            }
            else if (_User.CheckEmailIsExist(txtEmail.Text) && Mode == enMode.AddNew)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "هذا البريد مسجل من قبل لا يمكنك التسجيل عبره");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtEmail, "");
            }
        }

        private void txtAreaName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAreaName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtAreaName, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtAreaName, "");
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPhone, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPhone, "");
            }
        }

        private void txtPasswordConfirmation_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPasswordConfirmation.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPasswordConfirmation, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else if(txtPasswordConfirmation.Text != txtPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPasswordConfirmation, "!!يحب ان تكون كلمات السر متشابهه للتاكيد");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPasswordConfirmation, "");
            }
        }

        private void txtFirstName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ' || (!char.IsControl(e.KeyChar) && ! char.IsLetter(e.KeyChar)))
                e.Handled = true;
            else if(e.KeyChar == (char)13)
                e.Handled= true;
        }

        private void txtSecondName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ' || (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar)))
                e.Handled = true;
            else if (e.KeyChar == (char)13)
                e.Handled = true;
        }

        private void txtThirdName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ' || (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar)))
                e.Handled = true;
            else if (e.KeyChar == (char)13)
                e.Handled = true;
        }

        private void txtLastName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ' || (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar)))
                e.Handled = true;
            else if (e.KeyChar == (char)13)
                e.Handled = true;
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
            else if (e.KeyChar == (char)13)
                e.Handled = true;
        }

        private void txtEmail_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ' || (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar !='@' && e.KeyChar != '.'))
                e.Handled = true;
            else if (e.KeyChar == (char)13)
                e.Handled = true;
        }

        private void txtAreaName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ' || (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar)))
                e.Handled = true;
            else if (e.KeyChar == (char)13)
                e.Handled = true;
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ')
                e.Handled = true;
            else if (e.KeyChar == (char)13)
                e.Handled = true;
        }

        private void txtPasswordConfirmation_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ' )
                e.Handled = true;
            else if (e.KeyChar == (char)13)
                e.Handled = true;
        }

    }
}
