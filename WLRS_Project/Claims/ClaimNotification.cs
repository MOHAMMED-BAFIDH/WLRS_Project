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

namespace WLRS_Project.Claims
{
    public partial class ClaimNotification : Form
    {
        public ClaimNotification()
        {
            InitializeComponent();
        }

        private DataTable _dtAllClaims;

        private async void GetAllClaims()
        {
            clsClaim_BLL Claim = new clsClaim_BLL();

            _dtAllClaims =await Claim.GetAllClaimsByUserIDAsync((int)clsGeneralUser.CurrentUser.UserID);

            dgvClaims.DataSource = _dtAllClaims;

            if (dgvClaims.Rows.Count > 0)
            {
                lblRecordCount.Text = dgvClaims.Rows.Count.ToString();

                dgvClaims.Columns[0].HeaderText = "الرقم الخاص";
                dgvClaims.Columns[0].Width = 100;

                dgvClaims.Columns[1].HeaderText = "عنوان الطلب";
                dgvClaims.Columns[1].Width = 150;

                dgvClaims.Columns[2].HeaderText = "الوصف";
                dgvClaims.Columns[2].Width = 250;

                dgvClaims.Columns[3].HeaderText = "تاريخ الطلب";
                dgvClaims.Columns[3].Width = 110;

                dgvClaims.Columns[4].HeaderText = "حالة الطلب";
                dgvClaims.Columns[4].Width = 100;

                dgvClaims.Columns[5].HeaderText = "دوري";
                dgvClaims.Columns[5].Width = 90;

                dgvClaims.Columns[6].HeaderText =  "اسم الطرف الاخر";
                dgvClaims.Columns[6].Width = 200;


                dgvClaims.EnableHeadersVisualStyles = false;

                dgvClaims.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dgvClaims.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

                dgvClaims.ColumnHeadersHeight = 35;
                dgvClaims.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

                dgvClaims.RowTemplate.Height = 40;

                dgvClaims.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvClaims.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dgvClaims.DefaultCellStyle.Font = new Font("Cairo", 10, FontStyle.Regular);
                dgvClaims.ColumnHeadersDefaultCellStyle.Font = new Font("Cairo", 10, FontStyle.Bold);

                dgvClaims.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 76, 129);
                dgvClaims.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

                dgvClaims.DefaultCellStyle.SelectionBackColor = Color.RoyalBlue;
                dgvClaims.DefaultCellStyle.SelectionForeColor = Color.White;

                dgvClaims.GridColor = Color.Gainsboro;
            }
            else
               { 
                lblTitleData.Visible = true;

                lblRecordCount.Visible = false;
            }
        }

        private void ClaimNotification_Load(object sender, EventArgs e)
        {
            GetAllClaims();
        }

        private void DetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new ClaimInfo((int)dgvClaims.CurrentRow.Cells[0].Value);

            frm.ShowDialog();
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
