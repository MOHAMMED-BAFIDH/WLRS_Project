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

namespace WLRS_Project.Items.List_Waiting_for_Deposit
{
    public partial class DepositConfirmatio : Form
    {
        private int _ItemID;       

        public DepositConfirmatio(int ItemID)
        {
            InitializeComponent();

            _ItemID = ItemID;
        }

        private async void LoadInfoPickupLost()
        {
            DataTable dtInfo = new DataTable();

           clsItems_BLL Item = new clsItems_BLL();

          dtInfo = await  Item.InfoPickupandLostAsync(_ItemID);

            foreach(DataRow row in dtInfo.Rows)
            {
                lblPickupName.Text = row["FullNamePickup"].ToString();
                lblLostName.Text = row["FullNameLost"].ToString();
                lblPickupPhone.Text = row["Phone"].ToString();

                return;
            }
        }

        private void DepositConfirmatio_Load(object sender, EventArgs e)
        {
            ctrlItemInfo1.LoadDataItem(_ItemID);

            LoadInfoPickupLost();
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }        

        private async void btnDeposit_Click(object sender, EventArgs e)
        {
            clsClaim_BLL Claim = new clsClaim_BLL();

            if (MessageBox.Show("هل انت متأكد من ايداع المفقود", "هل انت متأكد", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                if (await Claim.DeliveryConfirmationAsync(_ItemID))
                {
                    MessageBox.Show("تم استلام الغرض", "تمت العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    btnDeposit.Enabled = false;
                }
                else
                    MessageBox.Show("حدث خطأ اثناء الاستلام", "حدث خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
