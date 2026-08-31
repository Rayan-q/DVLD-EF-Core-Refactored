using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UsersBusinessL;

namespace DVLD.Users_Manage
{
    public partial class crtLoginInfo : UserControl
    {
        public crtLoginInfo()
        {
            InitializeComponent();
        }

        public void _LoadData(clsUser User)
        {
            lbUserID.Text = User.UserID.ToString();
            lbUserName.Text = User.UserName;

            switch(User.IsActive)
            {
                case true:
                    lbisActive.Text = "Yes";
                    break;
                case false:
                    lbisActive.Text = "No";
                break;
            }
        }
    }
}
