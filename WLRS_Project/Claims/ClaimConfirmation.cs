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
    public partial class ClaimConfirmation : Form
    {
        private int _ClaimID;
        private int _HubID;

        public ClaimConfirmation(int ClaimID,int HubID)
        {
            InitializeComponent();

            _ClaimID = ClaimID;
            _HubID = HubID;
        }

        private async void LoadDateClaim()
        {
            clsClaim_BLL Claim = new clsClaim_BLL();

            clsClaimsEntities ClaimsEntities = new clsClaimsEntities();

            ClaimsEntities =await Claim.FindClaimAsync(_ClaimID);

            lblClaimID.Text = _ClaimID.ToString();
            lblStatus.Text = ClaimsEntities.StatusText;
            lblDate.Text = clsFormat.DateFormat(ClaimsEntities.Date);
            txtClaimerDetails.Text =ClaimsEntities.ClaimerDetails.ToString();

           lblLostUserName.Text = ClaimsEntities.OwnerUsersEntities.FullName;
        }

        private void ClaimInfo_Load(object sender, EventArgs e)
        {
            LoadDateClaim();
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnWorth_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("?هل انت متأكد هذه المعلومات صحيحه", "هل انت  متأكد؟؟", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsClaim_BLL Claim = new clsClaim_BLL();

                clsClaimsEntities ClaimEntities = new clsClaimsEntities();

                ClaimEntities =await Claim.FindClaimAsync(_ClaimID);

                if (await Claim.DeliveryOfTheLostAsync(ClaimEntities, _HubID))
                {
                    MessageBox.Show($"تم الموافقة على الطلب", "تمت العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close();
                }
            }
            else
            {
                MessageBox.Show($"جدث خطأ عند اختيار النقطة", "حدث خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnRefusal_Click(object sender, EventArgs e)
        {
            clsClaim_BLL Claim = new clsClaim_BLL();

            
            if(MessageBox.Show("هل انت  متأكد من رفض هذا الطلب", "هل انت  متأكد؟؟", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) ==DialogResult.Yes )
            {
                if (Claim.RequestRefusal(_ClaimID))
                {
                    MessageBox.Show("تم رفض الطلب", "تم الرفض", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close();
                }
                else
                    MessageBox.Show("حدث خطأ عند الرفض", "!!حدث خطأ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
