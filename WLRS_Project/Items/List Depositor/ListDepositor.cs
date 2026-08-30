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

namespace WLRS_Project.Items.List_Depositor
{
    public partial class ListDepositor : Form
    {
        private int _HubID;
        public ListDepositor(int HubID)
        {
            InitializeComponent();

            _HubID = HubID;
        }


        private DataTable _dtDepositItems;

        private async void LoadDepositItems()
        {
            clsItems_BLL Item = new clsItems_BLL();

            _dtDepositItems =await Item.GetDepositItems(_HubID);

            dgvDepositItems.DataSource = _dtDepositItems;

            if (dgvDepositItems.Rows.Count > 0)
            {
                lblRecordCount.Text = _dtDepositItems.Rows.Count.ToString();

                dgvDepositItems.Columns[0].HeaderText = "الرقم الخاص";

                dgvDepositItems.Columns[1].HeaderText = "الاسم الفاقد";

                dgvDepositItems.Columns[2].HeaderText = "المفقود";

                dgvDepositItems.Columns[3].HeaderText = "تاريخ العثور";

                dgvDepositItems.Columns[4].HeaderText = "الرقم التسلسلي";

                dgvDepositItems.EnableHeadersVisualStyles = false;

                dgvDepositItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dgvDepositItems.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

                dgvDepositItems.ColumnHeadersHeight = 35;
                dgvDepositItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

                dgvDepositItems.RowTemplate.Height = 40;

                dgvDepositItems.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvDepositItems.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dgvDepositItems.DefaultCellStyle.Font = new Font("Cairo", 10, FontStyle.Regular);
                dgvDepositItems.ColumnHeadersDefaultCellStyle.Font = new Font("Cairo", 10, FontStyle.Bold);

                dgvDepositItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 76, 129);
                dgvDepositItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

                dgvDepositItems.DefaultCellStyle.SelectionBackColor = Color.RoyalBlue;
                dgvDepositItems.DefaultCellStyle.SelectionForeColor = Color.White;

                dgvDepositItems.GridColor = Color.Gainsboro;
            }
            else
            {
                lblTitleData.Visible = true;
                lblRecordCount.Visible = false;
                txtClaimCode.Enabled = false;
            }
        }

        private void ListDepositor_Load(object sender, EventArgs e)
        {
            LoadDepositItems();
        }

        private void DetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new DeliveryOfClaims((int)dgvDepositItems.CurrentRow.Cells[0].Value);

            frm.ShowDialog();

            LoadDepositItems();
        }

        private void txtClaimCode_TextChanged(object sender, EventArgs e)
        {
            if (txtClaimCode.Text != "" || txtClaimCode.Text != null)
            {
                _dtDepositItems.DefaultView.RowFilter = string.Format("ClaimCode LIKE '{0}%'", txtClaimCode.Text.Trim());
            }
            else
                _dtDepositItems.DefaultView.RowFilter = "";

            lblRecordCount.Text = _dtDepositItems.Rows.Count.ToString();
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtClaimCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
