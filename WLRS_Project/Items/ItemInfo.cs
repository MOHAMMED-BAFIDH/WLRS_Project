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
using WLRS_Project.Claims;

namespace WLRS_Project.Items
{
    public partial class ItemInfo : Form
    {
        private int _ItemID;

        public ItemInfo(int ItemID)
        {
            InitializeComponent();

            _ItemID = ItemID;
        }

        private void ItemInfo_Load(object sender, EventArgs e)
        {
            ctrlItemInfo1.LoadDataItem(_ItemID);

            if(ctrlItemInfo1.IsEqualUserID)
            {
                btnVirtuous.Visible = false;
                btnHaveIt.Visible = false;
               
            }
            else
                ImageYouPost.Visible = false;

            clsClaim_BLL Claim = new clsClaim_BLL();

            if (Claim.IsRequiredByItemID(_ItemID))
            {
                btnRequired.Visible = true;
            }
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnHaveIt_Click(object sender, EventArgs e)
        {

        }

        private void btnVirtuous_Click(object sender, EventArgs e)
        {
            Form frm = new AddClaim(_ItemID);

            frm.ShowDialog();
        }

        private void btnRequired_Click(object sender, EventArgs e)
        {
            clsClaim_BLL Claim = new clsClaim_BLL();

            Form frm = new ClaimInfo(Claim.GetClaimIDByItemID(_ItemID));

            frm.ShowDialog();
        }
    }
}
