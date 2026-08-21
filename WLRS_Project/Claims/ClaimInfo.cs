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
    public partial class ClaimInfo : Form
    {
        private int _ClaimID;

        public ClaimInfo(int ClaimID)
        {
            InitializeComponent();

            _ClaimID = ClaimID;
        }

        private void ClaimInfo_Load(object sender, EventArgs e)
        {
            lblClaimID.Text = _ClaimID.ToString();
        }
    }
}
