using Business_WLRS;
using Entities_WLRS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WLRS_Project.Items
{
    public partial class AddItem : Form
    {
        private int? _ItemID;
        clsItems_BLL _Itemis = new clsItems_BLL();

        clsItemsEntities _ItemsEntities = new clsItemsEntities();

        private short _ItemType = 0;

        private enum enMode { AddNew = 1, Update = 2 }

        enMode Mode = enMode.AddNew;

        public AddItem()
        {
            InitializeComponent();

            Mode = enMode.AddNew;
        }

        public AddItem(int ItemID)
        {
            InitializeComponent();

            Mode = enMode.Update;

            _ItemID = ItemID;
        }

        private async void btnPost_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            { return; }

            _ItemsEntities.UserID = clsGeneralUser.CurrentUser.UserID;
            _ItemsEntities.ItemType = (enItemType)_ItemType;
            _ItemsEntities.Title = txtPostTitle.Text;
            _ItemsEntities.GeneralDescription = txtGeneralDescription.Text;
            _ItemsEntities.IncidentDate = DTPIncidenDate.Value;

            clsLocation_BLL Location = new clsLocation_BLL();
            _ItemsEntities.LocationID =   (int)await Location.GetLocationIDByLocationNameAsync(cbDistrict.Text);

            clsCategories_BLL Category = new clsCategories_BLL();
            _ItemsEntities.CategoryID = await Category.GetCategoryIDByCategoryNameAsync(cbCategory.Text);
             
            if(Mode == enMode.AddNew)
                _ItemsEntities.Mode = global::enMode.AddNew;
            else
                _ItemsEntities.Mode = global::enMode.Update;

            if (Mode == enMode.AddNew)
            {
               
                if(await _Itemis.SaveItemAsync(_ItemsEntities))
                {

                    Mode = enMode.Update;
                    this.Text = "تعديل على البلاغ";
                    lblTitle.Text = "تعديل على البلاغ";
                    btnPost.Text = "تعديل البلاغ";

                    MessageBox.Show("تم رفع البلاغ", "تمت العملية بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    DTPIncidenDate.Enabled = false;
                    return;
                }
                else
                    MessageBox.Show("حدث خطأ عند الارسال", "حدث خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (Mode == enMode.Update)
            {
                if (await _Itemis.SaveItemAsync( _ItemsEntities))
                {
                    DTPIncidenDate.Enabled = false;

                    MessageBox.Show("تمت التعديل بنجاح", "تمت العملية بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else
                    MessageBox.Show("حدث خطأ عند التعديل", "حدث خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void LoadAllDistrict()
        {
            clsLocation_BLL Location = new clsLocation_BLL();

            DataTable AllDistrict = await Location.GetAllDistrictAsync();

            foreach (DataRow row in AllDistrict.Rows)
            {
                cbDistrict.Items.Add(row["District"].ToString());
            }

            cbDistrict.SelectedIndex = 0;
        }

        private async void LoadAllCategoryName()
        {
            clsCategories_BLL Category = new clsCategories_BLL();

            DataTable AllCategoryName = await Category.GatAllCategoryNameAsync();

            foreach (DataRow row in AllCategoryName.Rows)
            {
                cbCategory.Items.Add(row["CategoryName"].ToString());
            }

            cbCategory.SelectedIndex = 0;
        }

        private async void LoadDataItem()
        {
            _ItemsEntities =await _Itemis.FindItemAsync((int)_ItemID);


            txtPostTitle.Text= _ItemsEntities.Title;
            txtGeneralDescription.Text = _ItemsEntities.GeneralDescription;
            DTPIncidenDate.Value = _ItemsEntities.IncidentDate.Value;

            if(_ItemsEntities.ItemType == enItemType.Lost)
            {
                rbtnMissing.Checked = true;
            }
            else
            {
                rbtnObtained.Checked = true;
            }

            txtPostTitle.Text = _ItemsEntities.Title;
            txtPostTitle.Text = _ItemsEntities.Title;
            cbDistrict.Text = _ItemsEntities.LocationEntities.District;

            cbCategory.Text = _ItemsEntities.CategoriesEntities.CategoryName;
        
            DTPIncidenDate.Enabled = false;
        }

        private void AddItem_Load(object sender, EventArgs e)
        {
            LoadAllDistrict();
            LoadAllCategoryName();

            if (Mode == enMode.Update)
            {
                LoadDataItem();
            }
        }

        private void RBtnCheckedChanged(object sender, EventArgs e)
        {
            if(rbtnObtained.Checked == true)
            {
                lblTitleDistrict.Text = "الحصول عليه";
                lblTitleIncidenDate.Text = "تاريخ العثور";
                _ItemType = 1;
            }
            else
            {
                lblTitleDistrict.Text = "ضائع حول";
                lblTitleIncidenDate.Text = "تاريخ الفقدان";   
                _ItemType = 0;
            }
        }

        private void txtPostTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPostTitle.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPostTitle, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPostTitle, "");
            }
        }

        private void txtGeneralDescription_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace( txtGeneralDescription.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtGeneralDescription, "هذا الحقل مطلوب ولا يمكن تركه فارغ");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtGeneralDescription, "");
            }
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
