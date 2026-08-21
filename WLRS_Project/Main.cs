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

        private void ListUsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new UserInfo(int.Parse(clsGeneralUser.Users.UserID.ToString()));

            frm.ShowDialog();
        }

        private void ManagementItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new ListItems();

            frm.ShowDialog();
        }

        private void Main_Load_1(object sender, EventArgs e)
        {
        }
    }
}
