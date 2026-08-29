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

namespace WLRS_Project.Users
{
    public partial class UserInfo : Form
    {

      private clsUsers_BLL _User = new clsUsers_BLL();
      private  clsUsersEntities _UserEntities = new clsUsersEntities();

        private int _UserID;
        public UserInfo(int UserID)
        {
            InitializeComponent();

            _UserID = UserID;
        }

        private void ManagementUser_Shown(object sender, EventArgs e)
        {
            
        }

        private void ManagementUser_Load(object sender, EventArgs e)
        {
            ctrlUserCard1.LoadDataUserInfo(_UserID);
        }

        private void btnCloes_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
