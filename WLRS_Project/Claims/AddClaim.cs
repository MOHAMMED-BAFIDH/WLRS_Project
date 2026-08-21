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
    public partial class AddClaim : Form
    {
        private int _ItemID;

        public AddClaim(int ItemID)
        {
            InitializeComponent();

            _ItemID = ItemID;
        }

        private void AddClaim_Load(object sender, EventArgs e)
        {
            lblItemID.Text = _ItemID.ToString();
        }
    }
}
