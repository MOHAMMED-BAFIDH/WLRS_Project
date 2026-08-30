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
using WLRS_Project.Items;
using WLRS_Project.Items.Controls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace WLRS_Project
{
    public partial class LostItems : Form
    {
        public LostItems()
        {
            InitializeComponent();
        }

        clsItems_BLL _Items = new clsItems_BLL();
        DataTable _dtItem;

        private short _PageFrom = 1;
        private short _ToPage;
        private double _TotalItmes = 0;

        private async void LoadAllCategoryName()
        {
            clsCategories_BLL Category = new clsCategories_BLL();

            DataTable AllCategoryName = await Category.GatAllCategoryNameAsync();

            foreach (DataRow row in AllCategoryName.Rows)
            {
                cbCategory.Items.Add(row["CategoryName"].ToString());
            }
        }

        private void RenderItem(DataView dv)
        {
            if(dv == null) { return;}

            try
            {
                flpItem.SuspendLayout();

                for (int i = flpItem.Controls.Count - 1; i >= 0; i--)
                {
                    Control ctrl = flpItem.Controls[i];
                    flpItem.Controls.Remove(ctrl);
                    ctrl.Dispose();
                }

                List<Control> ItemCards = new List<Control>();

                foreach (DataRowView drv in dv)
                {
                    ctrlLostItem Itemcard = new ctrlLostItem();

                    Itemcard.LoadItemData(drv.Row);

                    Itemcard.OnDataLoadItems += RetryLoadItems;

                    ItemCards.Add(Itemcard);

                }

                flpItem.Controls.AddRange(ItemCards.ToArray());
            }
            finally
            {
                flpItem.ResumeLayout(true);
            }

        }

        public void RetryLoadItems(object sender, bool isLoad)
        {
            LoadDataItems(_PageFrom);
            FilterItems();
        }

        private async void LoadDataItems(int PageNumber)
        {
           _dtItem =await  _Items.GetItems(PageNumber);

            if (_dtItem == null || _dtItem.Rows.Count == 0)
            {
                MessageBox.Show("!!لا توجد اي عناصر", "لا يوجد");

                return;
            }

            RenderItem(_dtItem.DefaultView);
        }

        private void TotalPages()
        {
            _TotalItmes =  _Items.GetTotalItems();

            _ToPage  = (short)Math.Ceiling(_TotalItmes / 10);
            lblPageTo.Text = _ToPage.ToString();
        }

        private void ListItems_Load(object sender, EventArgs e)
        {
            LoadAllCategoryName();
            LoadDataItems(1);
            TotalPages();
        }
        
        private async void FilterItems()
        {
            if(_dtItem == null) {  return; }

            List<string> Conditions = new List<string>();

            if(cbSearch.Text == "المفقود")
            {
                Conditions.Add("ItemType = 0");
            }
            else if(cbSearch.Text != "الكل")
            {
                Conditions.Add("ItemType = 1");
            }

            if(cbCategory.Text != "الكل")
            {
                clsCategories_BLL Categories = new clsCategories_BLL();

                int? CategoryID = await Categories.GetCategoryIDByCategoryNameAsync(cbCategory.Text);

                if (CategoryID.HasValue)
                    Conditions.Add($"CategoryID = {CategoryID.Value}");
            }

            if (Conditions.Count > 0)
                _dtItem.DefaultView.RowFilter = string.Join("AND ", Conditions);
            else
                _dtItem.DefaultView.RowFilter = "";


            RenderItem(_dtItem.DefaultView);
        }

        private void cbSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterItems();           
        }

        private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterItems();
        }

        private void ListItems_Shown(object sender, EventArgs e)
        {
            cbCategory.SelectedIndex = 0;
            cbSearch.SelectedIndex = 0;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            _PageFrom++;

            btnBack.Enabled = (_PageFrom > 1);
           
            LoadDataItems(_PageFrom);
            FilterItems();

            btnNext.Enabled = !(_PageFrom == _ToPage);
            lblPageFrom.Text = _PageFrom.ToString();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            _PageFrom--;

            btnBack.Enabled = (_PageFrom > 1);
            btnNext.Enabled = !(_PageFrom == _ToPage);
            LoadDataItems(_PageFrom);
            FilterItems();

            lblPageFrom.Text = _PageFrom.ToString();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            Form frm = new AddItem();

            frm.ShowDialog();

            LoadDataItems(_PageFrom);
            FilterItems();
        }
    }
}