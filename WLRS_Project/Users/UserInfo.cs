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

        private void _LoadDataUserInfo()
        {
            _UserEntities= _User.FindUser(_UserID);

           lblUserID.Text = _UserEntities.UserID.ToString();
           lblFirstName.Text = _UserEntities.FirstName;
           lblSecondName.Text = _UserEntities.SecondName;
           lblThirdName.Text = _UserEntities.ThirdName;
           lblLastName.Text = _UserEntities.LastName;
           lblPhone.Text = _UserEntities.Phone;
           lblEmail.Text = _UserEntities.Email;
           lblAreaName.Text = _UserEntities.AreaName;
           lblDateEnroll.Text = _UserEntities.CreatedAt.ToString("dd/MM/yyy");

            clsLocation_BLL Location = new clsLocation_BLL();
            lblDistrict.Text = Location.GetLocationNameByLocationID( _UserID );
        }

        private void ManagementUser_Shown(object sender, EventArgs e)
        {
            _LoadDataUserInfo();
        }

        private void ManagementUser_Load(object sender, EventArgs e)
        {

        }

        private void llblUserUpdate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new AddNewUpdateUser(_UserID);

            frm.ShowDialog();

            _LoadDataUserInfo();
        }
    }
}
