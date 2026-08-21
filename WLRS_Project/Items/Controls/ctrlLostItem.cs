using Business_WLRS;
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

namespace WLRS_Project.Items.Controls
{
    public partial class ctrlLostItem : UserControl
    {
        public int ItemID;

        public ctrlLostItem()
        {
            InitializeComponent();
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

        private void CheckUser(int UserID)
        {
            ImageYouPost.Visible = (clsGeneralUser.Users.UserID == UserID);
        }

        private void CheckRequiredByItemID(int UserID,int ItemType)
        {
            clsClaim_BLL Claim = new clsClaim_BLL();

            if (Claim.IsRequiredByItemID(ItemID))
            {
                lblTitle.Text = "قيد المطالبة";
                if (clsGeneralUser.Users.UserID != UserID)
                    this.Enabled = false;
            }
            else if (ItemType == 0)
                lblTitle.Text = "مفقود";
            else
                lblTitle.Text = "محصول عليه";
        }

        public void LoadItemData(DataRow row)
        {
            this.Visible = true;
            ItemID = (int)row["ItemID"];
            int UserID = (int)row["UserID"];

            CheckRequiredByItemID(UserID, (int)row["ItemType"]);

            Category = (ctrlLostItem.Categories)row["CategoryID"];

            btnTitlePost.Text = row["Title"].ToString();
          
            CheckUser(UserID);
        }

        private void llblDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new ItemInfo(ItemID);

            frm.ShowDialog();
        }

        private void btnTitlePost_Click(object sender, EventArgs e)
        {

        }
    }
}
