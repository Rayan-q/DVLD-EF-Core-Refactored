//#define Encrypted_Password
// Or define it in the Build property of the project

using DVLD.Global_Classes;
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
using System.Threading;

namespace DVLD
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            clsUser User = clsUser.Find(txtUserName.Text);

            //
            string HashedPassword = txtPassword.Text;

            Thread HashingThread = new Thread(() => clsGlobal.ComputeHash(ref HashedPassword));
            HashingThread.Start(); // Only works with conditional attribute

            if(User != null && HashedPassword == User.Password)
            {
                // Store Login Info to remember
                if(cbRememberMe.Checked)
                {
                    clsGlobal.SaveUserInfoInRegistry(txtUserName.Text.Trim(), txtPassword.Text.Trim());
                    //clsGlobal.SaveUsernameAndPasswordToFile(txtUserName.Text.Trim(), txtPassword.Text.Trim());
                }
                // Store nothing
                else
                {
                    clsGlobal.SaveUserInfoInRegistry("", "");
                    //clsGlobal.RememberUsernameAndPassword("", "");
                }

                if(!User.IsActive)
                {
                    txtUserName.Focus();
                    MessageBox.Show("Your accound is not Active, Contact Admin.", "In Active Account", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.Hide();
                clsGlobal.CurrentGlobalUser = User;
                frmMainForm MainForm = new frmMainForm(User, this);
                MainForm.ShowDialog();
            }
            else
            {
                txtUserName.Focus();
                MessageBox.Show("Invalid Username/Password.", "Wrong Credintials", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            
            
        }

        private void Login_Screen_Load(object sender, EventArgs e)
        {
            txtUserName.Focus();
            string UserName = "", Password = "";
            if(clsGlobal.GetStoredCredential(ref UserName, ref Password))
            {
                txtUserName.Text = UserName;
                txtPassword.Text = Password;
                cbRememberMe.Checked = true;
            }
            else
            {
                cbRememberMe.Checked = false;
            }
        }
    }
}
