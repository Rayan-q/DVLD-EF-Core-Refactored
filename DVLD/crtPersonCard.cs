using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PersonBusinessL;
using CountriesBusinessL;
using System.Diagnostics.Contracts;
using System.Text.RegularExpressions;
using System.IO;
using DVLD.Properties;
using System.Xml.Serialization;
using DVLD.Global_Classes;



namespace DVLD
{
    public partial class crtPersonCard : UserControl
    {
        // Simple Event
        // Define a custom event handler delegate with parameters
        //public event Action<string> OnAddingComplete;
        // Create a protected method to raise the event with a parameter
        //protected virtual void AddingComplete(string Message)
        //{
        //    Action<string> handler = OnAddingComplete;
        //    if (handler != null)
        //    {
        //        handler(Message); // Raise the event with the parameter
        //    }
        //}


        public class PersonAddedArgs : EventArgs
        {
            public int PersonId { get; }
            public string FirstName { get; }
            public string LastName { get; }
            public string Action { get; }


            public PersonAddedArgs(int PersonId, string FirstName, string LastName, string Action)
            {
                this.PersonId = PersonId;
                this.FirstName = FirstName;
                this.LastName = LastName;
                this.Action = Action;
            }
        }


        public event EventHandler<PersonAddedArgs> OnPersonAdded;

        public void RaisePerseonAdded(int PersonId, string FirstName, string LastName, string Action)
        {
            RaisePerseonAdded(new PersonAddedArgs(PersonId, FirstName, LastName, Action));
        }

        protected virtual void RaisePerseonAdded(PersonAddedArgs e)
        {
            OnPersonAdded?.Invoke(this, e);
        }

        public enum enMode { AddNew = 0, Update = 1 }
        clsPerson _Person;
        private int _PersonID;

        public int PersonID = 0;

        enMode _Mode;
        public crtPersonCard()
        {
            InitializeComponent();
        }

        private void _SpecifyMode(int PersonID)
        {
            _PersonID = PersonID;

            if (PersonID == -1)
            {
                lbCurrentAction.Text = "Add A New Person";
                _Mode = enMode.AddNew;
                _Person = new clsPerson();
                rdFemale.Checked = true;
            }
            else
                _Mode = enMode.Update;
        }

        private void _FillCountriesInComboBox()
        {
            DataTable CountriesTable = clsCountry.GetAllCountries();

            foreach (DataRow row in CountriesTable.Rows)
            {
                cboxCountry.Items.Add(row["CountryName"]);
            }
        }

        private void _LoadData(int PersonID)
        {
            _SpecifyMode(PersonID);
            _FillCountriesInComboBox();

            if (_Mode == enMode.Update)
            {

                _Person = clsPerson.Find(_PersonID);

                if (_Person == null)
                {
                    MessageBox.Show("No Person Found This Form Will Be Closed");
                    return;
                }

                // Loading Person's data to the screen
                LoadPersonDataToScreen();
                return;
            }


            // get the full path to the specific user draft
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string folderPath = Path.Combine(baseDirectory, "PeopleDrafts");

            string fileName = $"userId{clsGlobal.CurrentGlobalUser.UserID}Draft.xml";
            string fullPath = Path.Combine(folderPath, fileName);

            if (isDraftExist(fullPath))
            {
                LoadPersonDraft(fullPath);
            }
            else
            {
                cboxCountry.SelectedIndex = cboxCountry.FindString("Ireland");
            }

        }

        private void LoadPersonDataToScreen()
        {
            if(_Mode == enMode.Update)
                lbID.Text = _PersonID.ToString();

            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtNationalNo.Text = _Person.NationalNo;
            dateBirthDate.Value = _Person.DateOfBirth;
            txtPhone.Text = _Person.Phone;
            txtEmail.Text = _Person.Email;
            rtxtAddress.Text = _Person.Address;

            switch (_Person.Gendor)
            {
                case 0:
                    rdMale.Checked = true;
                    pictureBox1.Image = Resources.Male_512;
                    break;
                case 1:
                    rdFemale.Checked = true;
                    pictureBox1.Image = Resources.Female_512;
                    break;
            }

            if (_Person.ImagePath != "")
            {
                try
                {
                    pictureBox1.Load(_Person.ImagePath);

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            // Visibility of Remove Image option
            llRemoveImage.Visible = (_Person.ImagePath != "");

            cboxCountry.SelectedIndex = cboxCountry.FindString(clsCountry.Find(_Person.NationalityCountryID).CountryName);
        }

        public void MakePersonDraft()
        {
            if (!string.IsNullOrWhiteSpace(txtNationalNo.Text) ||
               !string.IsNullOrWhiteSpace(txtFirstName.Text) ||
               !string.IsNullOrWhiteSpace(txtSecondName.Text) ||
               !string.IsNullOrWhiteSpace(txtThirdName.Text) ||
               !string.IsNullOrWhiteSpace(txtLastName.Text) ||
               !string.IsNullOrWhiteSpace(txtPhone.Text) ||
               !string.IsNullOrWhiteSpace(txtEmail.Text) ||
               !string.IsNullOrWhiteSpace(rtxtAddress.Text))
            {
                clsPerson personDraft = new clsPerson();

                personDraft.NationalNo = txtNationalNo.Text;
                personDraft.FirstName = txtFirstName.Text;
                personDraft.SecondName = txtSecondName.Text;
                personDraft.ThirdName = txtThirdName.Text;
                personDraft.LastName = txtLastName.Text;
                personDraft.DateOfBirth = dateBirthDate.Value;


                personDraft.Gendor = rdFemale.Checked ? 1 : 0;

                personDraft.Address = rtxtAddress.Text;
                personDraft.Phone = txtPhone.Text;
                personDraft.Email = txtEmail.Text;
                personDraft.ImagePath = _Person.ImagePath;
                personDraft.NationalityCountryID = clsCountry.Find(cboxCountry.SelectedItem.ToString()).CountryID;

                clsGlobal.SerializeObject(personDraft, clsGlobal.CurrentGlobalUser.UserID, "PeopleDrafts");
            }
            else
            {
                clsGlobal.ClearDraft();
            }

        }

        private void LoadPersonDraft(string fullpath)
        {

            clsGlobal.DeserializeObject(ref _Person, fullpath);

            if(_Person != null)
            {
                LoadPersonDataToScreen();
            }
        }

        private bool isDraftExist(string folderPath)
        {
            if (File.Exists(folderPath))
                return true;
            return false;
        }



        private async void btnSave_Click(object sender, EventArgs e)
        {
            // Validate Form
            if (!ValidateForm())
            {
                MessageBox.Show("Fill the required fields");
                return;
            }
            int CountryID = clsCountry.Find(cboxCountry.Text).CountryID;

            // Set Personal Info
            _Person.FirstName = txtFirstName.Text;
            _Person.SecondName = txtSecondName.Text;
            _Person.ThirdName = txtThirdName.Text;
            _Person.LastName = txtLastName.Text;
            _Person.NationalNo = txtNationalNo.Text;
            _Person.DateOfBirth = dateBirthDate.Value;
            _Person.Phone = txtPhone.Text;
            _Person.Email = txtEmail.Text;
            _Person.Address = rtxtAddress.Text;
            _Person.NationalityCountryID = CountryID;


            // Set The Gender
            if (rdFemale.Checked == true)
            {
                _Person.Gendor = 1;
            }
            else
                _Person.Gendor = 0;

            // Handle Image Path
            if (pictureBox1.ImageLocation == null)
            {
                _Person.ImagePath = "";
            }

            if (await _Person.Save())
            {
                // Simple Event
                //if(OnAddingComplete != null)
                //{
                //    AddingComplete("Person wass added, Message Source: On Adding Complete Event");
                //}

                // Clear draft
                clsGlobal.ClearDraft();
                if (OnPersonAdded != null)
                {
                    string Action = "Added";

                    if (_Mode == enMode.Update)
                        Action = "Updated";


                    RaisePerseonAdded(new PersonAddedArgs(_Person.PersonId, _Person.FirstName, _Person.LastName, Action));
                }
            }
            else
            {
                MessageBox.Show("Error: Person not saved ");
            }

            _Mode = enMode.Update;
            lbCurrentAction.Text = "Edit Person Info";
            lbID.Text = _Person.PersonId.ToString();
            PersonID = _Person.PersonId;

        }

        // Destination Directory
        private string _ProfilePictureDirectory = "C:\\Programming\\19 DVLD Project\\DVLDProfilePictures";


        private void llblSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Process the selected file
                string selectedImagePath = openFileDialog1.FileName;
                pictureBox1.Load(selectedImagePath);
                // ...
                string fileName = Path.GetFileName(selectedImagePath);

                // Ensure destination directory exists
                if (!Directory.Exists(_ProfilePictureDirectory))
                {
                    // Create one if it doesn't exist
                    Directory.CreateDirectory(_ProfilePictureDirectory);
                }

                // Determine the destination path for the new image
                string destinationPath = Path.Combine(_ProfilePictureDirectory, fileName);

                //if (_Person.ImagePath != null && File.Exists(_Person.ImagePath))
                //{
                //    File.Delete(_Person.ImagePath);
                //}

                File.Copy(selectedImagePath, destinationPath, true);

                _Person.ImagePath = destinationPath;
            }
        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBox1.ImageLocation = null;
            switch (_Person.Gendor)
            {
                case 0:
                    rdMale.Checked = true;
                    pictureBox1.Image = Resources.Male_512;
                    break;
                case 1:
                    rdFemale.Checked = true;
                    pictureBox1.Image = Resources.Female_512;
                    break;
            }
            llRemoveImage.Visible = false;
        }

        public void Execute(int PersonID)
        {
            _LoadData(PersonID);
        }

        private bool ValidateForm()
        {
            bool IsFirstNameValid = RequiredField(txtFirstName);
            bool IsLastNameValid = RequiredField(txtLastName);
            bool IsNationalNoValid = ValidateNationalNo();
            bool IsPhoneNoValid = RequiredField(txtPhone);
            bool IsEmailValid = ValidateEmail();

            return IsNationalNoValid && IsPhoneNoValid && IsEmailValid && IsFirstNameValid && IsLastNameValid;
        }

        private bool ValidateNationalNo()
        {
            // Check Number is required
            if (!RequiredField(txtNationalNo))
            {
                return false;
            }
            // Check National Number is unique
            else if (clsPerson.Find(txtNationalNo.Text) != null && _Mode == enMode.AddNew)
            {
                errorProvider1.SetError(txtNationalNo, "National Number Must Be Unique");
                return false;
            }
            else
            {

                errorProvider1.SetError(txtNationalNo, "");
            }
            return true;
        }

        private bool ValidateEmail()
        {
            if (!RequiredField(txtEmail))
            {
                return false;
            }

            else if (!ValidateEmailFormat(txtEmail.Text))
            {
                errorProvider1.SetError(txtEmail, "Invalid email format.");
                return false;
            }
            else
            {
                errorProvider1.SetError(txtEmail, ""); // Clear error if valid
            }
            return true;
        }

        private bool ValidateEmailFormat(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private bool RequiredField(Control sender)
        {
            if (string.IsNullOrWhiteSpace(sender.Text))
            {
                errorProvider1.SetError(sender, "This Field Is Required");
                return false;
            }

            errorProvider1.SetError(sender, "");
            return true;
        }

        private void rdMale_CheckedChanged(object sender, EventArgs e)
        {
            if (_Person.ImagePath == "")
            {
                pictureBox1.Image = Resources.Male_512;
            }
        }

        private void rdFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (_Person.ImagePath == "")
            {
                pictureBox1.Image = Resources.Female_512;
            }
        }

        

    }
    
}
