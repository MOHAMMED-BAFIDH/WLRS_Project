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
using WLRS_Project.Admin;
using WLRS_Project.Claims;
using WLRS_Project.Items;
using WLRS_Project.Items.Controls;
using WLRS_Project.List_Users;
using WLRS_Project.Users;

namespace WLRS_Project
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void ManagementItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new LostItems();

            frm.ShowDialog();
        }


        private void ListItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new ListItems((int)clsGeneralUser.CurrentUser.HubID);

            frm.ShowDialog();
        }

        private void Main_Shown(object sender, EventArgs e)
        {
            switch(clsGeneralUser.CurrentUser.UserRole)
            {
                case 1:
                    ListItemsToolStripMenuItem.Visible = false;
                    ManagementAdminToolStripMenuItem.Visible = false;
                    break;

                case 2:
                    ManagementAdminToolStripMenuItem.Visible = false;
                    break;

                case 3:
                    break;
            }
        }

        private void ClaimNotificationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new ClaimNotification();

            frm.ShowDialog();
        }

        private void DetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new UserInfo(int.Parse(clsGeneralUser.CurrentUser.UserID.ToString()));

            frm.ShowDialog();
        }

        private void SignOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ManagementAdminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new ListAdmin();

            frm.ShowDialog();
        }

        private void ChangePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new ChangePassword((int)clsGeneralUser.CurrentUser.UserID);

            frm.ShowDialog();
        }
    }
}
