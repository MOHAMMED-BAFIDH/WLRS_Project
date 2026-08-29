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
using WLRS_Project.Items.List_Depositor;
using WLRS_Project.Items.List_Waiting_for_Deposit;

namespace WLRS_Project.Items
{
    public partial class ListItems : Form
    {
        private int _HubID;
        public ListItems(int HubID)
        {
            InitializeComponent();

            _HubID = HubID;
        }

        private void txtClaimCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }


        private void plWaiting_Click(object sender, EventArgs e)
        {
            Form frm = new ListWaiting(_HubID);

            frm.ShowDialog();
        }

        private void plDeoosit_Click(object sender, EventArgs e)
        {
            Form frm = new ListDepositor(_HubID);

            frm.ShowDialog();
        }

        private void ListItems_Load(object sender, EventArgs e)
        {

        }
    }
}
