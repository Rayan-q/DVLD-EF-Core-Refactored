using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using PersonBusinessL;
using System.Configuration;
using DVLD.Global_Classes;

namespace DVLD.People_Manage
{
    public partial class frmAddEditPerson : Form
    {
        int _PersonID;
        public frmAddEditPerson(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }
        public delegate void PersonIDSendHandler(object sender, int PersonID);
        public event PersonIDSendHandler SendPersoinID;

        private void frmAddPerson_Load(object sender, EventArgs e)
        {
            crtPersonCard1.Execute(_PersonID);
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            int PersonID;
            if (crtPersonCard1.PersonID != 0)
            {
                PersonID = crtPersonCard1.PersonID;
            }

            this.Close();
        }

        //private void crtPersonCard1_OnAddingComplete(string obj)
        //{
        //    MessageBox.Show(obj);
        //}

        private void crtPersonCard1_OnPersonAdded(object sender, crtPersonCard.PersonAddedArgs e)
        {
            MessageBox.Show($"Person was {e.Action}\nID: {e.PersonId} \nName: {e.FirstName} {e.LastName}");
            _PersonID = e.PersonId;
        }

        private void frmAddEditPerson_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Save draft in adding
            if(_PersonID < 0)
            {
                crtPersonCard1.MakePersonDraft();
            }
            else
            {
                clsGlobal.ClearDraft();
            }

        }
    }
}
