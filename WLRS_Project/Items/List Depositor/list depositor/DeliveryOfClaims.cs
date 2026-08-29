using Business_WLRS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WLRS_Project.Items.List_Depositor
{
    public partial class DeliveryOfClaims : Form
    {
        private int _ItemID;
        private int _ClaimID;
        public DeliveryOfClaims(int ItemID)
        {
            InitializeComponent();

            _ItemID = ItemID;
        }

        private void LoadInfoPickupLost()
        {
            DataTable dtInfo = new DataTable();

            clsItems_BLL Item = new clsItems_BLL();

            dtInfo = Item.InfoPickupandLost(_ItemID);

            foreach (DataRow row in dtInfo.Rows)
            {
                lblPickupName.Text = row["FullNamePickup"].ToString();
                lblLostName.Text = row["FullNameLost"].ToString();
                lblPickupPhone.Text = row["Phone"].ToString();

                return;
            }
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            clsClaim_BLL Claim = new clsClaim_BLL();

           if (MessageBox.Show("هل انت متأكد من تسليم المفقود", "هل انت متأكد", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                if (Claim.DeliveryDone(_ClaimID))
                {
                    MessageBox.Show("تم تسليم المفقود", "تمت العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    btnDeposit.Enabled = false;
                }
                else
                    MessageBox.Show("حدث خطأ اثناء التسليم", "حدث خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeliveryOfClaims_Load(object sender, EventArgs e)
        {
            clsClaim_BLL Claim = new clsClaim_BLL();

            _ClaimID = Claim.GetClaimIDByItemID(_ItemID);

            ctrlItemInfo1.LoadDataItem(_ItemID);

            LoadInfoPickupLost();
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
