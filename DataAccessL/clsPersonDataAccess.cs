using DataAccessL.Data;
using DataAccessL.Models;
using DataAccessLSettings;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Diagnostics;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;

namespace PersonDataAccessL
{
    public class PersonDTO
    {
        public int PersonID { get; set; }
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
        public string ImagePath { get; set; }

        public PersonDTO()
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
        }
    }

    public class clsPersonDataAccess
    {
        // Get all People in a table
        public static async Task<DataTable> GetAllPeopleADO()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection connectioN = new SqlConnection(DataAccessLSettings.Settings.ConnectionString))
                {
                    await connectioN.OpenAsync();
                    string Query = @"SELECT People.PersonID, People.NationalNo,
              People.FirstName, People.SecondName, People.ThirdName, People.LastName,
			  People.DateOfBirth, People.Gendor,  
				  CASE
                  WHEN People.Gendor = 0 THEN 'Male'

                  ELSE 'Female'

                  END as GendorCaption ,
			  People.Address, People.Phone, People.Email, 
              People.NationalityCountryID, Countries.CountryName, People.ImagePath
              FROM            People INNER JOIN
                         Countries ON People.NationalityCountryID = Countries.CountryID
                ORDER BY People.FirstName";

                    using (SqlCommand Command = new SqlCommand(Query, connectioN))
                    {
                        using(SqlDataReader Reader = await Command.ExecuteReaderAsync())
                        {
                            if (Reader.HasRows)
                            {
                                dt.Load(Reader);
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
            }
            return dt;
        }

        public static async Task<DataTable> GetAllPeople()
        {
            // List<Person> applications = new List<Person>();
            DataTable dt = new DataTable();

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var applications = context.People.Join
                        (
                            context.Countries,
                            person => person.NationalityCountryID,
                            country => country.CountryID,
                            (person, country) => new
                            {
                                person.PersonID,
                                person.NationalNo,
                                person.FirstName,
                                person.SecondName,
                                person.ThirdName,
                                person.LastName,
                                person.DateOfBirth,
                                GendorCaption = person.Gendor == 0 ? "Male" : "Female",
                                person.Address,
                                person.Phone,
                                person.Email,
                                person.NationalityCountryID,
                                person.ImagePath,
                                country.CountryName
                            }

                        ).OrderBy(person => person.FirstName).AsNoTracking().ToList();
                    dt = Settings.ToDataTable(applications);
                }
            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
            }
            return dt;

           
        }


        // Find Person By ID
        public static bool GetPersonInfoByIDADO(int PersonID, ref PersonDTO person)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = "SELECT * FROM People WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // record was found
                    isFound = true;

                    // Map the record to the model
                    person = Settings.ModelMapper(reader, person);

                    if (reader["ImagePath"] != DBNull.Value)
                    {
                        person.ImagePath = (string)reader["ImagePath"];
                    }
                    else
                    {
                        person.ImagePath = "";
                    }

                }
                else
                {
                    // record was not found
                    isFound = false;
                }
                reader.Close();

            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;

        }

        public static bool GetPersonInfoByID(int PersonID, ref PersonDTO person)
        {
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var personInfo = context.People
                        .Where(person => person.PersonID == PersonID)
                        .Select(p => new PersonDTO
                        {
                            NationalNo = p.NationalNo,
                            FirstName = p.FirstName,
                            SecondName = p.SecondName,
                            ThirdName = p.ThirdName,
                            LastName = p.LastName,
                            DateOfBirth = p.DateOfBirth,
                            Gendor = p.Gendor,
                            Address = p.Address,
                            Phone = p.Phone,
                            Email = p.Email,
                            ImagePath = p.ImagePath == null ? "" : p.ImagePath,
                            NationalityCountryID = p.NationalityCountryID
                        }).SingleOrDefault();

                    if (personInfo == null)
                        return false;

                    person = personInfo;// person was found and assigned by reference
                }
            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
            }

            return true;
        }


        // Find Person By National Number
        public static bool GetPersonInfoByNationalNoADO(string NationalNo, ref PersonDTO person)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataAccessLSettings.Settings.ConnectionString);

            string query = "SELECT * FROM People WHERE NationalNo = @NationalNo";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // record was found
                    isFound = true;

                    person = Settings.ModelMapper(reader, person);



                }
                else
                {
                    // record was not found
                    isFound = false;
                }
                reader.Close();

            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;

        }

        public static bool GetPersonInfoByNationalNo(string NationalNo, ref PersonDTO person)
        {
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var personInfo = context.People
                        .Where(person => person.NationalNo == NationalNo)
                        .Select(p => new PersonDTO
                        {
                            PersonID = p.PersonID,
                            FirstName = p.FirstName,
                            SecondName = p.SecondName,
                            ThirdName = p.ThirdName,
                            LastName = p.LastName,
                            DateOfBirth = p.DateOfBirth,
                            Gendor = p.Gendor,
                            Address = p.Address,
                            Phone = p.Phone,
                            Email = p.Email,
                            ImagePath = p.ImagePath == null ? "" : p.ImagePath,
                            NationalityCountryID = p.NationalityCountryID
                        }).SingleOrDefault();

                    if (personInfo == null)
                        return false;

                    person = personInfo;// person was found and assigned by reference
                }
            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
            }

            return true;
        }


        // Find Person By License ID
        public static bool GetPersonInfoByLicenseIDADO(int LicenseID, ref PersonDTO personDTO)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataAccessLSettings.Settings.ConnectionString);

            string query = @"SELECT People.*
                             FROM     Licenses INNER JOIN
                                      Drivers ON Licenses.DriverID = Drivers.DriverID INNER JOIN
                                      People ON Drivers.PersonID = People.PersonID
				             WHERE Licenses.LicenseID = @LicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // record was found
                    isFound = true;

                    Settings.ModelMapper(reader, personDTO);

                    if (reader["ImagePath"] != DBNull.Value)
                    {
                        personDTO.ImagePath = (string)reader["ImagePath"];
                    }
                    else
                    {
                        personDTO.ImagePath = "";
                    }

                }
                else
                {
                    // record was not found
                    isFound = false;
                }
                reader.Close();

            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;

        }

        public static bool GetPersonInfoByLicenseID(int LicenseID, ref PersonDTO person)
        {
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var personInfo = context.Licenses
                        .Where(l => l.LicenseID == LicenseID)
                        .Select(l => l.Driver.Person)// Select is not only about selecting specific columns or properties
                        .Select(p => new PersonDTO// It can also be used to specify navagational properties to do inner joins
                        {
                            PersonID = p.PersonID,
                            FirstName = p.FirstName,
                            SecondName = p.SecondName,
                            ThirdName = p.ThirdName,
                            LastName = p.LastName,
                            DateOfBirth = p.DateOfBirth,
                            Gendor = p.Gendor,
                            Address = p.Address,
                            Phone = p.Phone,
                            Email = p.Email,
                            ImagePath = p.ImagePath == null ? "" : p.ImagePath,
                            NationalityCountryID = p.NationalityCountryID
                        }).SingleOrDefault();

                    if (personInfo == null)
                        return false;

                    person = personInfo;// person was found and assigned by reference
                }
            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
            }

            return true;
        }

        // Checking if a person exists
        public static bool isPersonExistADO(int PersonID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(DataAccessLSettings.Settings.ConnectionString);

            string query = "SELECT Found = 1 FROM People WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isFound = reader.HasRows;
                reader.Close();
            }
            catch (SqlException ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
                isFound = false;
            }
            finally
            {
                connection.Close();

            }
            return isFound;
        }

        public static bool isPersonExist(int PersonID)
        {
            bool isFound = false;


            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    isFound = context.People.Where(p => p.PersonID == PersonID).Any();
                }
            }
            catch (SqlException ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
                isFound = false;
            }

            return isFound;
        }

        // Add a new person
        public static Nullable<int> AddNewPersonADO(string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName, string Email,
   string Phone, string Address, DateTime DateOfBirth, int Gendor, int NationalityCountryId, string ImagePath)
        {
            Nullable<int> PersonID = null;
            SqlConnection connection = new SqlConnection(DataAccessLSettings.Settings.ConnectionString);

            string query = @"INSERT INTO People
                           (
                            NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath
                           )
                             VALUES
                            (
                            @NationalNo, @FirstName, @SecondName, @ThirdName, @LastName, @DateOfBirth, @Gendor, @Address, @Phone, @Email, @NationalityCountryID, @ImagePath
                            )
                            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryId);

            if (ImagePath != "")
            {
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            }
            else
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);


            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    PersonID = insertedID;
                }
            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
            }
            finally
            {
                connection.Close();
            }

            return PersonID;

        }

        public static Nullable<int> AddNewPerson(Person person)
        {
            int PersonID = 0;
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    context.People.Add(person);

                    // this automatically populates the generated
                    // auto increment ID into the newly added person
                    context.SaveChanges();

                    PersonID = person.PersonID;
                }
            }

            catch (Exception ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
            }

            return person.PersonID;
        }

        // Update an existing person
        public static bool UpdatePersonADO(PersonDTO person)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(DataAccessLSettings.Settings.ConnectionString);

            string query = @"Update People
                            set 
                                NationalNo = @NationalNo,
                                FirstName = @FirstName,
                                SecondName = @SecondName,
                                ThirdName = @ThirdName,
                                LastName = @LastName,
                                Email = @Email,
                                Phone = @Phone,
                                Address = @Address,
                                DateOfBirth = @DateOfBirth,
                                Gendor = @Gendor,
                                NationalityCountryID = @NationalityCountryID,
                                ImagePath = @ImagePath
                                Where PersonID = @PersonID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", person.PersonID);
            command.Parameters.AddWithValue("@NationalNo", person.NationalNo);
            command.Parameters.AddWithValue("@FirstName", person.FirstName);
            command.Parameters.AddWithValue("@SecondName", person.SecondName);
            command.Parameters.AddWithValue("@ThirdName", person.ThirdName);
            command.Parameters.AddWithValue("@LastName", person.LastName);
            command.Parameters.AddWithValue("@Email", person.Email);
            command.Parameters.AddWithValue("@Phone", person.Phone);
            command.Parameters.AddWithValue("@Gendor", person.Gendor);
            command.Parameters.AddWithValue("@Address", person.Address);
            command.Parameters.AddWithValue("@DateOfBirth", person.DateOfBirth);
            command.Parameters.AddWithValue("@NationalityCountryID", person.NationalityCountryID);

            if (person.ImagePath != "")
            {
                command.Parameters.AddWithValue("@ImagePath", person.ImagePath);
            }
            else
                command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
                //Console.WriteLine("Error: " + ex.ToString());
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);

        }

        public static async Task<bool> UpdatePerson(PersonDTO personUpdated )
        {
            int affectedRows = 0;
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    // Load-Then-Update method:
                    var person = context.People.Find(personUpdated.PersonID);

                    person.NationalNo = personUpdated.NationalNo;
                    person.FirstName = personUpdated.FirstName;
                    person.SecondName = personUpdated.SecondName;
                    person.ThirdName = personUpdated.ThirdName;
                    person.LastName = personUpdated.LastName;
                    person.Email = personUpdated.Email;
                    person.Phone = personUpdated.Phone;
                    person.Address = personUpdated.Address;
                    person.DateOfBirth = personUpdated.DateOfBirth;
                    person.Gendor = (byte)personUpdated.Gendor;
                    person.NationalityCountryID = personUpdated.NationalityCountryID;
                    person.ImagePath = personUpdated.ImagePath;

                    affectedRows = await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
            }

            return (affectedRows > 0);
        }

        // Delete an Existing Person
        public static bool DeletePersonADO(int PersonID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(DataAccessLSettings.Settings.ConnectionString);

            string query = @"DELETE FROM People
                             WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);
        }

        public static async Task<bool> DeletePerson(int PersonID)
        {
            int affectedRows = 0;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var person = await context.People
                        .Where(p => p.PersonID ==  PersonID)
                        .SingleOrDefaultAsync();

                    context.Remove(person);
                    affectedRows = await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                string sourceName = "DVLD";


                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, ex.Message, EventLogEntryType.Error);
                Console.WriteLine("Error" + ex.Message.ToString());
            }

            return (affectedRows > 0);
        }
    }

    
}
