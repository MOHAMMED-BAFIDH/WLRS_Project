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
    public partial class ListItems : Form
    {
        public ListItems()
        {
            InitializeComponent();
        }

        clsItems_BLL _Items = new clsItems_BLL();
        DataTable _dtItem;
        private int _ItemType = -1;

        private int _CategoryID = 0;

        private short _PageFrom = 1;
        private double _TotalItmes = 0;


        private void LoadAllCategoryName()
        {
            clsCategories_BLL Category = new clsCategories_BLL();

            DataTable AllCategoryName = Category.GatAllCategoryName();

            foreach (DataRow row in AllCategoryName.Rows)
            {
                cbCategory.Items.Add(row["CategoryName"].ToString());
            }
        }

        private void RenderItem(DataView dv)
        {
            try
            {
                while (flpItem.Controls.Count > 0)
                {
                    Control ctrl = flpItem.Controls[0];
                    flpItem.Controls.Remove(ctrl);
                    ctrl.Dispose();
                }


                foreach (DataRowView drv in dv)
                {
                    ctrlLostItem Itemcard = new ctrlLostItem();

                    Itemcard.LoadItemData(drv.Row);

                    flpItem.Controls.Add(Itemcard);

                }
            }
            finally
            {
                flpItem.ResumeLayout();
            }

        }
        private void LoadDataItems(int PageNumber)
        {
           _dtItem =  _Items.GetItems(PageNumber);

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

            lblPageTo.Text = Math.Ceiling(_TotalItmes / 10).ToString();
        }

        private void ListItems_Load(object sender, EventArgs e)
        {
            LoadAllCategoryName();
            LoadDataItems(1);
            TotalPages();
        }
        
        private void FilterItems()
        {
            if(_dtItem == null) {  return; }

            List<string> Conditions = new List<string>();

            if(cbSearch.Text == "المفقود")
            {
                //_dtItem.DefaultView.RowFilter = string.Format($"ItemType = 0");
                Conditions.Add("ItemType = 0");
            }
            else if(cbSearch.Text != "الكل")
            {
                //_dtItem.DefaultView.RowFilter = string.Format($"ItemType = 1");
                Conditions.Add("ItemType = 1");
            }

            if(cbCategory.Text != "الكل")
            {
                clsCategories_BLL Categories = new clsCategories_BLL();

                int? CategoryID = Categories.GetCategoryIDByCategoryName(cbCategory.Text);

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

            btnNext.Enabled = !(_PageFrom == 3);
            lblPageFrom.Text = _PageFrom.ToString();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            _PageFrom--;

            btnBack.Enabled = (_PageFrom > 1);
            btnNext.Enabled = !(_PageFrom == _TotalItmes);
            LoadDataItems(_PageFrom);
            FilterItems();

            lblPageFrom.Text = _PageFrom.ToString();
        }
    }
}