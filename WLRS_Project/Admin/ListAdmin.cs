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

namespace WLRS_Project.Admin
{
    public partial class ListAdmin : Form
    {
        private DataTable _dtAllAdmin;

        public ListAdmin()
        {
            InitializeComponent();
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void LoadDataAdmin()
        {
            clsTrustedHubs_BLL TrustedHubs = new clsTrustedHubs_BLL();

            _dtAllAdmin =await TrustedHubs.GetTrurstedHubsAsync();

            dgvAdmin.DataSource = _dtAllAdmin;

            if (dgvAdmin.Rows.Count > 0)
            {

                lblRecordCount.Text = _dtAllAdmin.Rows.Count.ToString();

                dgvAdmin.Columns[0].HeaderText = "الرقم الخاص";
                
                dgvAdmin.Columns[1].HeaderText = "اسم القسم";
               
                dgvAdmin.Columns[2].HeaderText = "عنوان القسم";
               
                dgvAdmin.Columns[3].HeaderText = "رقم القسم";
               
                dgvAdmin.EnableHeadersVisualStyles = false;

                dgvAdmin.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dgvAdmin.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

                dgvAdmin.ColumnHeadersHeight = 35;
                dgvAdmin.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

                dgvAdmin.RowTemplate.Height = 40;

                dgvAdmin.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvAdmin.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dgvAdmin.DefaultCellStyle.Font = new Font("Cairo", 10, FontStyle.Regular);
                dgvAdmin.ColumnHeadersDefaultCellStyle.Font = new Font("Cairo", 10, FontStyle.Bold);

                dgvAdmin.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 76, 129);
                dgvAdmin.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

                dgvAdmin.DefaultCellStyle.SelectionBackColor = Color.RoyalBlue;
                dgvAdmin.DefaultCellStyle.SelectionForeColor = Color.White;

                dgvAdmin.GridColor = Color.Gainsboro;
            }
            else
            {
                lblRecordCount.Visible = false;
                txtClaimCode.Enabled = false;
            }
        }

        private void ListAdmin_Load(object sender, EventArgs e)
        {
            LoadDataAdmin();
        }

        private void dgvAdmin_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void AddAdminToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frm = new AddAdmin();

            frm.ShowDialog();

            LoadDataAdmin();
        }

        private void EditAdminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new AddAdmin((int)dgvAdmin.CurrentRow.Cells[0].Value);

            frm.ShowDialog();

            LoadDataAdmin();
        }

        private void DetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new AdminInfo((int)dgvAdmin.CurrentRow.Cells[0].Value);

            frm.ShowDialog();
        }

        private void pbAddAdmin_Click(object sender, EventArgs e)
        {
            Form frm = new AddAdmin();

            frm.ShowDialog();

            LoadDataAdmin();
        }
    }
}
