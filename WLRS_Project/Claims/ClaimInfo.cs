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
    public partial class ClaimInfo : Form
    {
        private int _ClaimID;

        public ClaimInfo(int ClaimID)
        {
            InitializeComponent();

            _ClaimID = ClaimID;
        }

        private async void LoadDataClaim()
        {
            clsClaim_BLL Claim = new clsClaim_BLL();

            clsClaimsEntities ClaimEntites =await Claim.FindClaimAsync(_ClaimID);

            lblLostUserName.Text = ClaimEntites.OwnerUsersEntities.FullName;

            clsTrustedHubs_BLL TrustedHubs = new clsTrustedHubs_BLL();
            if(ClaimEntites.ItemsEntities.HubID != null)
                lblHubName.Text =await TrustedHubs.GetHubNameByHubID( (int)ClaimEntites.ItemsEntities.HubID);

            lblClaimID.Text = ClaimEntites.ClaimID.ToString();
            txtClaimerDetails.Text = ClaimEntites.ClaimerDetails;
            lblStatus.Text = ClaimEntites.StatusText;
            lblDate.Text = clsFormat.DateFormat(ClaimEntites.Date);
            
            if(ClaimEntites.Status == enClaimStatus.Acceptable || clsGeneralUser.CurrentUser.UserID == ClaimEntites.FinderUserID)
            {
                if(ClaimEntites.Status != enClaimStatus.Unacceptable)
                {
                    PlCodeNumber.Visible = true;
                    lblCodeNumber.Text = ClaimEntites.ClaimCode;
                }               
            }
            else
                PlCodeNumber.Visible = false;
        }

        private void ClaimInfo_Load(object sender, EventArgs e)
        {
            LoadDataClaim();
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void pbCopy_Click(object sender, EventArgs e)
        {
            if (lblCodeNumber.Text != "[???]" || lblCodeNumber.Text != "")
                Clipboard.SetText(lblCodeNumber.Text.Trim());

            pbCopy.Size = new Size(
               pbCopy.Width - 4,
               pbCopy.Height - 4

               );

            await Task.Delay(100);

            pbCopy.Size = new Size(
                     pbCopy.Width + 4,
                     pbCopy.Height + 4
                     );
        }
    }
}
