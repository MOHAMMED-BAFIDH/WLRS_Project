using Business_WLRS;
using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WLRS_Project.Claims;

namespace WLRS_Project.Items
{
    public partial class ItemInfo : Form
    {
        private int _ItemID;

        private clsItems_BLL _Item = new clsItems_BLL();
        private clsItemsEntities _itemsEntities = new clsItemsEntities();

        private clsClaim_BLL _Claim = new clsClaim_BLL();

        private clsTrustedHubs_BLL _Hubs = new clsTrustedHubs_BLL();
        private int _HubID;

        public ItemInfo(int ItemID)
        {
            InitializeComponent();

            _ItemID = ItemID;
        }

        private void LoadItem()
        {
            ctrlItemInfo1.LoadDataItem(_ItemID);
            _itemsEntities = _Item.FindItem(_ItemID);

            enClaimStatus Status = _Claim.GetStatusClaimItem(_ItemID);

            if (_itemsEntities.ItemType == enItemType.Lost)
            {
                btnRequests.Text = "هذا الغرض بحوزتي";

                if (ctrlItemInfo1.IsEqualUserID)
                    btnRequests.Visible = false;
                else
                    btnRequests.Visible = true;

                if (Status == enClaimStatus.Hanging && _itemsEntities.Status == enItemStatus.PendingDeposit)
                {
                    btnRequests.Visible = false;
                    lblTitleHub.Visible = false;
                    cbHubName.Visible = false;
                }
            }
            else if(_itemsEntities.ItemType == enItemType.Found && Status == enClaimStatus.None)
            {
                btnRequests.Text = "يخصني";

                lblTitleHub.Visible = false;
                cbHubName.Visible = false;
            }
            else if(_itemsEntities.ItemType == enItemType.Found && Status == enClaimStatus.Hanging)
                btnRequests.Visible = false;

            if (ctrlItemInfo1.IsEqualUserID)
            {
                btnRequests.Visible = false;
                if (Status == enClaimStatus.Hanging && _itemsEntities.Status == enItemStatus.Punlished && _itemsEntities.ItemType != enItemType.Lost)
                {
                    btnRequired.Visible = true;

                    lblTitleHub.Visible = true;
                    cbHubName.Visible = true;
                }
                else
                {
                    btnRequired.Visible = false;
                    lblTitleHub.Visible = false;
                    cbHubName.Visible = false;
                }
            }
            else
                ImageYouPost.Visible = false;
        }

        private void LoadAllTrurstedHubsName()
        {
            DataTable AllHubsName = _Hubs.GetTrurstedHubsName();

            foreach (DataRow row in AllHubsName.Rows)
            {
                cbHubName.Items.Add(row["HubName"].ToString());
            }

            cbHubName.SelectedIndex = 0;
        }

        private void ItemInfo_Load(object sender, EventArgs e)
        {
            LoadItem();

            LoadAllTrurstedHubsName();
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRequired_Click(object sender, EventArgs e)
        {
            Form frm = new ClaimConfirmation(_Claim.GetClaimIDByItemID(_ItemID),_HubID);

            frm.ShowDialog();

            LoadItem();
        }

        private void btnRequests_Click(object sender, EventArgs e)
        {
            if (_itemsEntities.ItemType == enItemType.Lost)
            {
                if (MessageBox.Show("هل انت متأكد ان هذا المفقود لديك؟؟", "هل انت متأكد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    clsClaimsEntities claimsEntities = new clsClaimsEntities();

                    claimsEntities.ClaimID = _Claim.GetClaimIDByItemID(_ItemID);
                    claimsEntities.ClaimerDetails = _itemsEntities.GeneralDescription.Trim();
                    claimsEntities.ItemID = _ItemID;
                    claimsEntities.FinderUserID = (int)clsGeneralUser.CurrentUser.UserID;

                    if (_Claim.DeliveryOfTheLost(claimsEntities, _HubID))
                    {
                        MessageBox.Show($"سيتم تسليم الغرض الى {cbHubName.Text}", "تمت العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        lblTitleHub.Visible = false;
                        cbHubName.Visible = false;
                    }
                    else
                    {
                        MessageBox.Show($"حدث خطأ عند اختيار النقطة", "حدث خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                Form frm = new AddClaim(_ItemID, (int)_itemsEntities.UserID);

                frm.ShowDialog();
            }

            LoadItem();
        }

        private void cbHubName_SelectedIndexChanged(object sender, EventArgs e)
        {
            string HubName = cbHubName.Text;

          _HubID = _Hubs.GetHubIDByHubName(HubName);
        }
    }
}
