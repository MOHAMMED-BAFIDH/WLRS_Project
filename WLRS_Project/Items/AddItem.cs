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

        private short _ItemType = 1;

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

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && !(ActiveControl is Button))
            {
                this.SelectNextControl(ActiveControl, true, true, true, true);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnPost_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            { return; }

            _ItemsEntities.UserID = clsGeneralUser.Users.UserID;
            _ItemsEntities.ItemType = _ItemType;
            _ItemsEntities.Title = txtPostTitle.Text;
            _ItemsEntities.GeneralDescription = txtGeneralDescription.Text;
            _ItemsEntities.IncidentDate = DTPIncidenDate.Value;

            clsLocation_BLL Location = new clsLocation_BLL();
            _ItemsEntities.LocationID = int.Parse(Location.GetLocationIDByLocationName(cbDistrict.Text).ToString());

            clsCategories_BLL Category = new clsCategories_BLL();
            _ItemsEntities.CategoryID = Category.GetCategoryIDByCategoryName(cbCategory.Text);

            _ItemsEntities.ImagePath = null;
            // _ItemsEntities.ImagePath =
             
            if(Mode == enMode.AddNew)
                _ItemsEntities.Mode = global::enMode.AddNew;
            else
                _ItemsEntities.Mode = global::enMode.Update;

            if (Mode == enMode.AddNew)
            {
                if(_Itemis.SaveItem(_ItemsEntities))
                {
                    Mode = enMode.Update;
                    this.Text = "تعديل على البلاغ";
                    lblTitle.Text = "تعديل على البلاغ";

                    MessageBox.Show("تم رفع البلاغ", "تمت العملية بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    return;
                }
                else
                    MessageBox.Show("حدث خطأ عند الارسال", "حدث خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (Mode == enMode.Update)
            {
                if (_Itemis.SaveItem(_ItemsEntities))
                {
                    MessageBox.Show("تمت التعديل بنجاح", "تمت العملية بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else
                    MessageBox.Show("حدث خطأ عند التعديل", "حدث خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void LoadAllDistrict()
        {
            clsLocation_BLL Location = new clsLocation_BLL();

            DataTable AllDistrict = Location.GetAllDistrict();

            foreach (DataRow row in AllDistrict.Rows)
            {
                cbDistrict.Items.Add(row["District"].ToString());
            }

            cbDistrict.SelectedIndex = 0;
        }

        private void LoadAllCategoryName()
        {
            clsCategories_BLL Category = new clsCategories_BLL();

            DataTable AllCategoryName = Category.GatAllCategoryName();

            foreach (DataRow row in AllCategoryName.Rows)
            {
                cbCategory.Items.Add(row["CategoryName"].ToString());
            }

            cbCategory.SelectedIndex = 0;
        }

        private void LoadDataItem()
        {
            _ItemsEntities = _Itemis.FindItem(int.Parse(_ItemID.ToString()));

            //_ItemsEntities = _Itemis.FindItem(2);

            txtPostTitle.Text= _ItemsEntities.Title;
            txtGeneralDescription.Text = _ItemsEntities.GeneralDescription;
            DTPIncidenDate.Value = _ItemsEntities.IncidentDate.Value;

            if(_ItemsEntities.ItemType == 0)
            {
                rbtnMissing.Checked = true;
            }
            else
            {
                rbtnObtained.Checked = true;
            }

            txtPostTitle.Text = _ItemsEntities.Title;
            txtPostTitle.Text = _ItemsEntities.Title;

            clsLocation_BLL Location = new clsLocation_BLL();
            cbDistrict.Text = Location.GetLocationNameByLocationID(int.Parse(_ItemsEntities.LocationID.ToString()));

            clsCategories_BLL Category = new clsCategories_BLL();
            cbCategory.Text = Category.GetCategoryNameByCategoryID(int.Parse(_ItemsEntities.CategoryID.ToString()));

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
            if (txtPostTitle.Text == "")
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
            if (txtGeneralDescription.Text == "")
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
    }
}
