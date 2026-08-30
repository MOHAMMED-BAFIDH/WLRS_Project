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
using static WLRS_Project.Items.Controls.ctrlLostItem;
using static WLRS_Project.Users.AddNewUpdateUser;

namespace WLRS_Project.Items.Controls
{
    public partial class ctrlLostItem : UserControl
    {
        public int ItemID;

        private clsItems_BLL _item = new clsItems_BLL();

        private clsItemsEntities _ItemsEntities = new clsItemsEntities();

        public ctrlLostItem()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint| ControlStyles.OptimizedDoubleBuffer, true);
        }
         
        public enum Categories { Documents = 1,  ElectronicDeevices = 2,Money = 3, KeyAndCars = 4,Bags =5 ,UniversityTools = 6 , Other =7 };

        Categories _Category = Categories.Other;

        public Categories Category
        {
            get
            {
                return _Category;
            }
            set
            {
                _Category = value;

                switch (value)
                {

                    case Categories.UniversityTools:
                        ImageItem.Image = Resources.CollegeTolls;
                        _Category = Categories.UniversityTools;
                        break;

                    case Categories.Money:
                        ImageItem.Image = Resources.Money;
                        _Category = Categories.Money;
                        break;

                    case Categories.Bags:
                        ImageItem.Image = Resources.Bags;
                        _Category = Categories.Bags;
                        break;

                    case Categories.KeyAndCars:
                        ImageItem.Image = Resources.KeyAndCars;
                        _Category = Categories.KeyAndCars;
                        break;

                    case Categories.ElectronicDeevices:
                        ImageItem.Image = Resources.ElectronicDevices;
                        _Category = Categories.ElectronicDeevices;
                        break;

                    case Categories.Documents:
                        ImageItem.Image = Resources.Documents;
                        _Category = Categories.Documents;
                        break;

                    case Categories.Other:
                        ImageItem.Image = Resources.Other;
                        _Category = Categories.Other;
                        break;

                    default:
                        ImageItem.Image = Resources.Other;
                        _Category = Categories.Other;
                        break;
                }
            }
        }


        public delegate void de_DataLoadItems(object sender, bool isload);

        public event de_DataLoadItems OnDataLoadItems;

        private async void CheckUser(int UserID)
        {
            ImageYouPost.Visible = (clsGeneralUser.CurrentUser.UserID == UserID);
        }

        private async void CheckRequiredByItemID(int UserID, enItemType ItemType)
        {
            clsClaim_BLL Claim = new clsClaim_BLL();           

            enClaimStatus status = await Claim.GetStatusClaimItemAsync(ItemID);

            if (status == enClaimStatus.Unacceptable)
            {

                if(await Claim.IsRequiredByItemIDandOwnerUserIDAsync(ItemID, (int)clsGeneralUser.CurrentUser.UserID))
               { 
                    lblTitle.Text = "تم رفضك؟";
                    this.Enabled = false;
                }

                return;
            }

            if (ItemType == enItemType.Lost )
                lblTitle.Text = "بلاغ مفقود";
            else
            {
                lblTitle.Text = "تم العثور عليه";
                if (_ItemsEntities.Status == enItemStatus.Punlished && status == enClaimStatus.None || status == enClaimStatus.Unacceptable)
                    return;
            }
            int OwnerUserID = ( await Claim.FindClaimAsync(await Claim.GetClaimIDByItemIDAsync(ItemID))).OwnerUserID;

          
            if (_ItemsEntities.Status == enItemStatus.PendingDeposit)
            {
                lblTitle.Text = "قيد التسليم";

                if (clsGeneralUser.CurrentUser.UserID != UserID)
                    this.Enabled = false;
            }
            else
            {
                if ( status == enClaimStatus.Hanging && _ItemsEntities.Status == enItemStatus.Punlished &&
                    _ItemsEntities.ItemType != enItemType.Lost)
                {
                    if (clsGeneralUser.CurrentUser.UserID != UserID)
                    {
                        lblTitle.Text = "قيد المطالبة";
                        this.Enabled = false;
                    }
                    else if(_ItemsEntities.ItemType != enItemType.Lost) 
                        lblTitle.Text = "الغرض مطلوب";
                }
            }
        }

        public async void LoadItemData(DataRow row)
        {
            this.Visible = true;
            ItemID = (int)row["ItemID"];

            _ItemsEntities = await _item.FindItemAsync(ItemID);
            int UserID = (int)row["UserID"];

            CheckRequiredByItemID(UserID, (enItemType)row["ItemType"]);

            Category = (ctrlLostItem.Categories)row["CategoryID"];

            txtTitlePost.Text = row["Title"].ToString();
          
            CheckUser(UserID);
        }

        private void llblDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new ItemInfo(ItemID);

            frm.ShowDialog();

            OnDataLoadItems?.Invoke(this, true);
        }

        private void btnTitlePost_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
