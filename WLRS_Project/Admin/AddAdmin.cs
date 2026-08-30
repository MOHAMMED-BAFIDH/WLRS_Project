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

namespace WLRS_Project.Admin
{
    public partial class AddAdmin : Form
    {
        clsTrustedHubs_BLL _TrustedHubs = new clsTrustedHubs_BLL();

        clsTrustedHubsEntities _TrustedHubsEntities = new clsTrustedHubsEntities();

        enum enMod { AddNew = 1, Update = 2 }

        enMode Mode = enMode.AddNew;

        private int _HubID;
        public AddAdmin()
        {
            InitializeComponent();

            Mode = enMode.AddNew;
        }

        public AddAdmin(int HubID)
        {
            InitializeComponent();

            _HubID = HubID;

            Mode = enMode.Update;
        }

        private async void LoadDataHub()
        {
            _TrustedHubsEntities =await _TrustedHubs.FindHub(_HubID);
            txtHubName.Text = _TrustedHubsEntities.HubName;
            txtHubAddress.Text = _TrustedHubsEntities.AddressDetails;
            txtHubPhone.Text = _TrustedHubsEntities.ContactNumber;

            this.Text = "تعديل على القسم";
            lblTitle.Text = "تعديل على القسم";

            btnAdd.Text = "تعديل";
        }

        private void AddAdmin_Load(object sender, EventArgs e)
        {
            if(Mode== enMode.Update)
            {
                LoadDataHub();
            }
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) { return; }

            _TrustedHubsEntities.HubName = txtHubName.Text.Trim();
            _TrustedHubsEntities.ContactNumber = txtHubPhone.Text.Trim();
            _TrustedHubsEntities.AddressDetails = txtHubAddress.Text.Trim();            

            if (Mode == enMode.AddNew)
            {
                if ( await _TrustedHubs.Save(_TrustedHubsEntities))
                {
                    MessageBox.Show("تم أضافة قسم", "تمت العملية",MessageBoxButtons.OK,MessageBoxIcon.Information);

                    Mode = enMode.Update;
                    this.Text = "تعديل على القسم";
                    lblTitle.Text = "تعديل على القسم";

                    btnAdd.Text = "تعديل";
                }
                else
                    MessageBox.Show("حدث خطأ ما؟؟", "حدث خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            else
            {
                _TrustedHubsEntities.Mode = global::enMode.Update;
                if (await _TrustedHubs.Save(_TrustedHubsEntities))
                {
                    MessageBox.Show("تم التعديل على القسم", "تمت العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                    MessageBox.Show("حدث خطأ ما؟؟", "حدث خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            
        }

        private void txtHubName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHubName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtHubName, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtHubName, "");
            }
        }

        private void txtHubPhone_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHubPhone.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtHubPhone, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtHubPhone, "");
            }
        }

        private void txtHubAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHubAddress.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtHubAddress, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtHubAddress, "");
            }
        }
    }
}
