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
    public partial class AdminInfo : Form
    {
        private int _HubID;
        public AdminInfo(int HubID)
        {
            InitializeComponent();

            _HubID = HubID;
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public async void LoadDataHub()
        {
            clsTrustedHubs_BLL trustedHubs = new clsTrustedHubs_BLL();

            clsTrustedHubsEntities trustedHubsEntities = await trustedHubs.FindHub(_HubID);

            lblHubID.Text = trustedHubsEntities.HubID.ToString();
            lblHubName.Text = trustedHubsEntities.HubName;
            lblHubPhone.Text = trustedHubsEntities.ContactNumber;
            lblAddress.Text = trustedHubsEntities.AddressDetails;

        }

        private void AdminInfo_Load(object sender, EventArgs e)
        {
            LoadDataHub();
        }

        private void llblAdminUpdate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new AddAdmin(_HubID);

            frm.ShowDialog();

            LoadDataHub();
        }
    }
}
