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

namespace WLRS_Project.Claims
{
    public partial class AddClaim : Form
    {
        private int _ItemID;
        private int _FinderUserID;
        public AddClaim(int ItemID,int FinderUserID)
        {
            InitializeComponent();

            _ItemID = ItemID;
            _FinderUserID = FinderUserID;
        }

        private void AddClaim_Load(object sender, EventArgs e)
        {
           
        }

        private async void btnRifaaOrder_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) { return; }   

            clsClaim_BLL Claim = new clsClaim_BLL();

            clsClaimsEntities ClaimsEntities = new clsClaimsEntities();

            ClaimsEntities.ClaimerDetails = txtClaimerDetails.Text.Trim();
            ClaimsEntities.ItemID = _ItemID;
            ClaimsEntities.OwnerUserID = (int)clsGeneralUser.CurrentUser.UserID;
            ClaimsEntities.FinderUserID = _FinderUserID;

            if (MessageBox.Show("هل انت  متأكد ان هذه المعلومات صحيحه", "هل انت  متأكد؟؟", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
            {
                if ( await Claim.AddClaimAsync(ClaimsEntities))
                {
                    MessageBox.Show("تم رفع الطلب", "تمت العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                    MessageBox.Show("لم يتم رفع الطلب", "حدث خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtClaimerDetails_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtClaimerDetails.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtClaimerDetails, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtClaimerDetails, "");
            }
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
