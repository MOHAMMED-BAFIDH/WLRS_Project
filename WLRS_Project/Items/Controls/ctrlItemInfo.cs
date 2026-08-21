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

namespace WLRS_Project.Items.Controls
{
    public partial class ctrlItemInfo : UserControl
    {
        public bool IsEqualUserID = false;

        public ctrlItemInfo()
        {
            InitializeComponent();
        }

        private void SelectImageItem(int CategoryID)
        {
            switch ((ctrlLostItem.Categories)CategoryID)
            {
                case Categories.UniversityTools:
                    ImageItem.Image = Resources.CollegeTolls;
                    break;

                case Categories.Money:
                    ImageItem.Image = Resources.Money;
                    break;

                case Categories.Bags:
                    ImageItem.Image = Resources.Bags;
                    break;

                case Categories.KeyAndCars:
                    ImageItem.Image = Resources.KeyAndCars;
                    break;

                case Categories.ElectronicDeevices:
                    ImageItem.Image = Resources.ElectronicDevices;
                    break;

                case Categories.Documents:
                    ImageItem.Image = Resources.Documents;
                    break;

                case Categories.Other:
                    ImageItem.Image = Resources.Other;
                    break;

                default:
                    ImageItem.Image = Resources.Other;
                    break;
            }
        }
        

        public void LoadDataItem(int ItemID)
        {
            clsItems_BLL Item = new clsItems_BLL();
            clsItemsEntities ItemsEntities = new clsItemsEntities();

            ItemsEntities = Item.FindItem(ItemID);

            lblItemID.Text =  ItemsEntities.ItemID.ToString();
            lblItemTitle.Text = ItemsEntities.Title;
            txtDescription.Text = ItemsEntities.GeneralDescription;
            lblStatus.Text = ItemsEntities.StatusText;
            lblIncidentDate.Text = DateTime.Parse(ItemsEntities.IncidentDate.ToString()).ToString("dd/MM/yyy");
            lblCreatedAt.Text = DateTime.Parse(ItemsEntities.CreatedAt.ToString()).ToString("dd/MM/yyy");

            clsCategories_BLL Category = new clsCategories_BLL();
           lblCategory.Text = Category.GetCategoryNameByCategoryID(int.Parse(ItemsEntities.CategoryID.ToString()));

            clsLocation_BLL location = new clsLocation_BLL();
            lblDistrict.Text = location.GetLocationNameByLocationID(int.Parse(ItemsEntities.LocationID.ToString()));

            //clsTrustedHubs_BLL TrustedHub = new clsTrustedHubs_BLL();
            //lblHub.Text = TrustedHub.GetTrustedHubNameByHubID(int.Parse(TrustedHubsEntities.HubID.ToString()));

            if (ItemsEntities.HubID !=null)
            {
                lblHub.Text = "مركز الشرطة";
            }
            else
            {
                lblHub.Text = "لم تحدد";
            }
           
            if(ItemsEntities.ItemType == 0)
            {
                lblItemType.Text = "مفقود";
                lblTitleDate.Text = "تاريخ الذي فقد فيه";
            }
            else
            {
                lblItemType.Text = "معثور عليه";
                lblTitleDate.Text = "تاريخ العثور";
            }

           IsEqualUserID =  (clsGeneralUser.Users.UserID == ItemsEntities.UserID);

            SelectImageItem(int.Parse(ItemsEntities.CategoryID.ToString()));
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void ctrlItemInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
