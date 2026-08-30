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

namespace WLRS_Project.Items.List_Waiting_for_Deposit
{
    public partial class ListWaiting : Form
    {
        private int _HubID;
        public ListWaiting(int HubID)
        {
            InitializeComponent();

            _HubID = HubID;
        }

        private DataTable _dtWaitingItems;

        private async void LoadWaitingItems()
        {
            clsItems_BLL Item = new clsItems_BLL();

            _dtWaitingItems = await Item.GetWaitingItems(_HubID);

            dgvWaitingItems.DataSource = _dtWaitingItems;

            if (dgvWaitingItems.Rows.Count > 0)
            {

                lblRecordCount.Text = _dtWaitingItems.Rows.Count.ToString();

                dgvWaitingItems.Columns[0].HeaderText = "الرقم الخاص";
               // dgvWaitingItems.Columns[0].Width = 100;
                                      
                dgvWaitingItems.Columns[1].HeaderText = "الاسم الفاقد";
                //dgvWaitingItems.Columns[1].Width = 200;
                                   
                dgvWaitingItems.Columns[2].HeaderText = "المفقود";
               // dgvWaitingItems.Columns[2].Width = 200;
                                     
                dgvWaitingItems.Columns[3].HeaderText = "تاريخ العثور";
              //  dgvWaitingItems.Columns[3].Width = 110;
                                     
                dgvWaitingItems.Columns[4].HeaderText = "الرقم التسلسلي";
               // dgvWaitingItems.Columns[4].Width = 120;


                dgvWaitingItems.EnableHeadersVisualStyles = false;

                dgvWaitingItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dgvWaitingItems.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

                dgvWaitingItems.ColumnHeadersHeight = 35;
                dgvWaitingItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

                dgvWaitingItems.RowTemplate.Height = 40;

                dgvWaitingItems.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvWaitingItems.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dgvWaitingItems.DefaultCellStyle.Font = new Font("Cairo", 10, FontStyle.Regular);
                dgvWaitingItems.ColumnHeadersDefaultCellStyle.Font = new Font("Cairo", 10, FontStyle.Bold);

                dgvWaitingItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 76, 129);
                dgvWaitingItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

                dgvWaitingItems.DefaultCellStyle.SelectionBackColor = Color.RoyalBlue;
                dgvWaitingItems.DefaultCellStyle.SelectionForeColor = Color.White;

                dgvWaitingItems.GridColor = Color.Gainsboro;
            }
            else
            {
                lblTitleData.Visible = true; 
                lblRecordCount.Visible = false;
                txtClaimCode.Enabled = false;
            }
        }

        private void ListWaiting_Load(object sender, EventArgs e)
        {
            LoadWaitingItems();
        }

        private void DetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new DepositConfirmatio((int)dgvWaitingItems.CurrentRow.Cells[0].Value);

            frm.ShowDialog();

            LoadWaitingItems();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }


        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtClaimCode_TextChanged_1(object sender, EventArgs e)
        {
            if (txtClaimCode.Text != "" || txtClaimCode.Text != null)
            {
                _dtWaitingItems.DefaultView.RowFilter = string.Format("ClaimCode LIKE '{0}%'", txtClaimCode.Text.Trim());
            }
            else
                _dtWaitingItems.DefaultView.RowFilter = "";

            lblRecordCount.Text = _dtWaitingItems.Rows.Count.ToString();
        }

        private void txtClaimCode_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
