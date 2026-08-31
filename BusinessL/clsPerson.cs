using System;
using System.Data;
using CountriesBusinessL;
using PersonDataAccessL;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using System.Threading.Tasks;
using DataAccessL.Models;

namespace PersonBusinessL
{
    enum enMode { Addnew = 0, Update = 1 }

    [Serializable]

    

    public class clsPerson
    {
        [XmlIgnore]
        public int PersonId { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int Gendor { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        [XmlIgnore]
        public clsCountry CountryInfo { get; set; }
        public string ImagePath { get; set; }

        enMode Mode;
        public clsPerson()
        {
            NationalNo = "";
            FirstName = "";
            SecondName = "";
            ThirdName = "";
            LastName = "";
            DateOfBirth = DateTime.Now;
            Gendor = 0;
            Address = "";
            Phone = "";
            Email = "";
            ImagePath = "";
            NationalityCountryID = -1;
            CountryInfo = new clsCountry();
            Mode = enMode.Addnew;
        }

        private clsPerson(int PersonID, string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName, string Email,
   string Phone, string Address, DateTime DateOfBirth, int Gendor, int NationalityCountryID, string ImagePath)
        {
            this.PersonId = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.ImagePath = ImagePath;
            this.NationalityCountryID = NationalityCountryID;
            this.CountryInfo = clsCountry.Find(NationalityCountryID);
            Mode = enMode.Update;
        }

        public static async Task<DataTable> GetAllPeople()
        {
            return await clsPersonDataAccess.GetAllPeople();
        }

    

        public static clsPerson Find(int PersonID)
        {
            PersonDTO person = new PersonDTO();

            if (clsPersonDataAccess.GetPersonInfoByID(PersonID, ref person))
            {
                return new clsPerson(PersonID, person.NationalNo, person.FirstName, person.SecondName, person.ThirdName, person.LastName,
                    person.Email, person.Phone, person.Address, person.DateOfBirth, person.Gendor, person.NationalityCountryID, person. ImagePath);
            }
            else
                return null;
        }

        public static clsPerson Find(string NationaNo)
        {
            PersonDTO person = new PersonDTO();

            if (clsPersonDataAccess.GetPersonInfoByNationalNo(NationaNo, ref person))
            {
                return new clsPerson(person.PersonID, NationaNo, person.FirstName, person.SecondName, person.ThirdName, person.LastName,
                    person.Email, person.Phone, person.Address, person.DateOfBirth, person.Gendor, person.NationalityCountryID, person. ImagePath);
            }
            else
                return null;
        }

        public static clsPerson FindByLicense(int LicenseID)
        {
            PersonDTO personDTO = new PersonDTO();
            personDTO.PersonID = 0;

            if (clsPersonDataAccess.GetPersonInfoByLicenseID(LicenseID, ref personDTO))
            {
                return new clsPerson(personDTO.PersonID, personDTO.NationalNo, personDTO.FirstName, personDTO.SecondName, personDTO.ThirdName, personDTO.LastName,
                    personDTO.Email, personDTO.Phone, personDTO.Address, personDTO.DateOfBirth, personDTO.Gendor, personDTO.NationalityCountryID, personDTO.ImagePath);
            }
            else
                return null;
        }



        public static bool isPersonExist(int PersonID)
        {
            return clsPersonDataAccess.isPersonExist(PersonID);
        }
        private bool _AddNewPerson()
        {
            Person person = new Person
            {
                NationalNo = this.NationalNo,
                FirstName = this.FirstName,
                SecondName = this.SecondName,
                ThirdName = this.ThirdName,
                LastName = this.LastName,
                Email = this.Email,
                Phone = this.Phone,
                Address = this.Address,
                DateOfBirth = this.DateOfBirth,
                Gendor = (byte)this.Gendor,
                NationalityCountryID = this.NationalityCountryID,
                ImagePath = this.ImagePath
            };


            Nullable<int>PersonID = clsPersonDataAccess.AddNewPerson(person);
            this.PersonId = PersonID ?? 0;
            return (PersonID.HasValue);
        }

        private async Task<bool> _UpdatePerson()
        {
            PersonDTO person = new PersonDTO
            {
                PersonID = this.PersonId,
                NationalNo = this.NationalNo,
                FirstName = this.FirstName,
                SecondName = this.SecondName,
                ThirdName = this.ThirdName,
                LastName    = this.LastName,
                Email = this.Email,
                Phone = this.Phone,
                Address = this.Address,
                DateOfBirth = this.DateOfBirth,
                Gendor = this.Gendor,
                NationalityCountryID = this.NationalityCountryID,
                ImagePath = this.ImagePath
            };
            return await clsPersonDataAccess.UpdatePerson(person);
        }

        public static async Task<bool> DeletePerson(int PersonID)
        {
            return await clsPersonDataAccess.DeletePerson(PersonID);
        }

        public async Task<bool> Save()
        {
           switch(Mode)
            {
                case enMode.Addnew:
                   if (_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    break;
                case enMode.Update:
                    return await _UpdatePerson();
            }
            return false;
        }


    }
}
