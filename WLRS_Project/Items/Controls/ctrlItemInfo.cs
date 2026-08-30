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
using WLRS_Project.Properties;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static WLRS_Project.Items.Controls.ctrlLostItem;

namespace WLRS_Project.Items.Controls
{
    public partial class ctrlItemInfo : UserControl
    {
        private clsItems_BLL _Item = new clsItems_BLL();
        private clsItemsEntities _ItemsEntities = new clsItemsEntities();

        private int _ItemID;
        public int UserID;

        public bool IsEqualUserID = false;
        public int? Status;

        private clsClaim_BLL Claim = new clsClaim_BLL();

        public ctrlItemInfo()
        {
            InitializeComponent();
        }

        private void _CheckLinkEditInfo(int UserID)
        {
            if(UserID == clsGeneralUser.CurrentUser.UserID)
            {
                if(_ItemsEntities.Status == enItemStatus.Punlished)
                {
                    llblEditInfo.Visible = true;
                }
            }
        }

        private async void CheckCodeNomber(string CodeNumber, enItemType ItemType)
        {
           int ClaimID = await Claim.GetClaimIDByItemIDAsync(_ItemID);
            if(ClaimID <= 0)
            {
                PlCodeNumber.Visible = false;
                return;
            }

            clsClaimsEntities claimsEntities = await Claim.FindClaimAsync(ClaimID);

            if(claimsEntities == null)
            {
                PlCodeNumber.Visible = false;
                return;
            }

            int CurrentUserID = (int)clsGeneralUser.CurrentUser.UserID;
            bool isHubAdmin = clsGeneralUser.CurrentUser.HubID != null;
            bool ShouldShowCode = false;

            if(isHubAdmin)
                ShouldShowCode = true;

            else if(CurrentUserID == claimsEntities.FinderUserID 
                && claimsEntities.Status == enClaimStatus.Acceptable)
            {
                ShouldShowCode = true;
            }

            else if(CurrentUserID == claimsEntities.OwnerUserID && _ItemsEntities.Status == enItemStatus.Deposited)
            {
                ShouldShowCode = true;
            }

            PlCodeNumber.Visible = ShouldShowCode;
            if(ShouldShowCode && !string.IsNullOrEmpty(CodeNumber))
                lblCodeNumber.Text = CodeNumber;
        }

        public async void LoadDataItem(int ItemID)
        {
            _ItemID = ItemID;
           
           
            _ItemsEntities =await _Item.FindItemAsync(ItemID);

            if(_ItemsEntities.Status == enItemStatus.PendingDeposit)
                CheckCodeNomber((await _Item.GetCodeItemByItemIDAsync(ItemID)).Trim(), _ItemsEntities.ItemType);

            UserID = (int)_ItemsEntities.UserID;

            _CheckLinkEditInfo(UserID);

            lblItemID.Text =  _ItemsEntities.ItemID.ToString();
            lblItemTitle.Text = _ItemsEntities.Title;
            txtDescription.Text = _ItemsEntities.GeneralDescription;
            Status = (int)_ItemsEntities.Status;
            lblStatus.Text = _ItemsEntities.StatusText;
            lblIncidentDate.Text = clsFormat.DateFormat(DateTime.Parse(_ItemsEntities.IncidentDate.ToString()));
            lblCreatedAt.Text = clsFormat.DateFormat(DateTime.Parse(_ItemsEntities.CreatedAt.ToString()));
            lblCategory.Text = _ItemsEntities.CategoriesEntities.CategoryName;
            lblDistrict.Text = _ItemsEntities.LocationEntities.District;

            if (_ItemsEntities.HubID !=null)
            {
                lblHub.Text = _ItemsEntities.HubsEntities.HubName;
            }
            else
            {
                lblHub.Text = "لم تحدد";
            }
           
            if(_ItemsEntities.ItemType == enItemType.Lost)
            {
                lblItemType.Text = "مفقود";
                lblTitleDate.Text = "تاريخ الذي فقد فيه";
            }
            else
            {
                lblItemType.Text = "معثور عليه";
                lblTitleDate.Text = "تاريخ العثور";
            }

           IsEqualUserID =  (clsGeneralUser.CurrentUser.UserID == _ItemsEntities.UserID);
        }

        private void llblEditInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new AddItem(_ItemID);

            frm.ShowDialog();

            LoadDataItem(_ItemID);
        }

 
        private void guna2Panel6_Paint(object sender, PaintEventArgs e)
        {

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
