using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.Net;
using System.Security.Policy;
using DataAccessLSettings;
using DataAccessL.Data;
using Microsoft.EntityFrameworkCore;
using DataAccessL.Models;


namespace DriversDataAccessL
{
    public class DriverDTO
    {
        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }

        public DriverDTO()
        {
            DriverID = 0;
            PersonID = 0;
            CreatedByUserID = 0;
            CreatedDate = DateTime.Now;
        }
    }
    public class clsDriverDataAccess
    {
        // Drivers
        public static DataTable GetAllDrivers()
        {
            DataTable dt = new DataTable();
            try
            {
                using(var context = new AppDbContext(Settings.options))
                {
                    var drivers = context.Drivers
                        .AsNoTracking()
                        .Select(d => new
                        {
                            d.DriverID,
                            d.PersonID,
                            d.Person.FirstName,
                            d.Person.LastName,
                            d.CreatedDate,
                            d.CreatedByUserID
                        })
                        .ToList();

                    if(drivers != null)
                    {
                        dt = Settings.ToDataTable(drivers);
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
            }
            return dt;
        }
        public static DataTable GetAllDriversADO()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"SELECT * FROM Drivers";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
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
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        public static bool GetDriverInfo(int PersonID, ref DriverDTO Driver)
        {
            bool isFound = false;

            try
            {
                using(var context = new AppDbContext(Settings.options))
                {
                    var driver = context.Drivers
                        .AsNoTracking()
                        .SingleOrDefault(d => d.PersonID == PersonID);

                    if(driver  != null)
                    {
                        Driver.DriverID = driver.DriverID;
                        Driver.PersonID = driver.PersonID;
                        Driver.CreatedDate = driver.CreatedDate;
                        Driver.CreatedByUserID = driver.CreatedByUserID;

                        isFound = true;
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
            }

            return isFound;
        }

        public static bool GetDriverInfoADO(int PersonID, ref DriverDTO Driver)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = "SELECT * FROM Drivers WHERE PersonID = @PersonID";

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

                    Settings.ModelMapper(reader, Driver);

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

        public static bool GetDriverInfoByID(int DriverID, ref int PersonID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool isFound = false;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var driver = context.Drivers
                        .AsNoTracking()
                        .SingleOrDefault(d => d.DriverID == DriverID);

                    if (driver != null)
                    {
                        PersonID = driver.PersonID;
                        CreatedDate = driver.CreatedDate;
                        CreatedByUserID = driver.CreatedByUserID;

                        isFound = true;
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
            }

            return isFound;
        }

        public static bool GetDriverInfoByIDADO(int DriverID, ref int PersonID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = "SELECT * FROM Drivers WHERE DriverID = @DriverID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // record was found
                    isFound = true;

                    PersonID = (int)reader["PersonID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];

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

        public static int AddNewDriver(int PersonID, int CreatedByUserID, DateTime CreatedDate)
        {
            int DriverId = -1;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var driver = new Driver
                    {
                        PersonID = PersonID,
                        CreatedByUserID = CreatedByUserID,
                        CreatedDate = CreatedDate
                    };

                    context.Add(driver);

                    context.SaveChanges();

                    DriverId = driver.DriverID;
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
            }

            return DriverId;
        }

        public static int AddNewDriverADO(int PersonID, int CreatedByUserID, DateTime CreatedDate)
        {
            int DriverID = -1;
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"INSERT INTO Drivers
                           (
                            PersonID, CreatedByUserID, CreatedDate
                           )
                             VALUES
                            (
                            @PersonID, @CreatedByUserID, @CreatedDate
                            )
                            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@CreatedDate", CreatedDate);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    DriverID = insertedID;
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
            }
            finally
            {
                connection.Close();
            }

            return DriverID;

        }

        public static bool isDriverExist(int PersonID)
        {
            bool isFound = false;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    isFound = context.Drivers
                        .AsNoTracking()
                        .Where(d => d.PersonID == PersonID)
                        .Any();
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
            }

            return isFound;
        }

        public static bool isDriverExistADO(int PersonID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = "SELECT Found = 1 FROM Drivers WHERE PersonID = @PersonID";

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

                isFound = false;
            }
            finally
            {
                connection.Close();

            }
            return isFound;
        }



        // Licneses

        // Ge license by applicationID and ClassID
        public static bool GetLDLicenseInfo(int ApplicationID, int ClassID, ref int LicenseID, ref int DriverID, ref int LicenseClassID, ref DateTime IssueDate,
            ref DateTime ExpDate, ref string Notes, ref Decimal PaidFees, ref bool isActive, ref int IssueReason, ref int CreatedByUserID)
        {
            bool isFound = false;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var license = context.Licenses
                        .AsNoTracking()
                        .SingleOrDefault(l => l.ApplicationID == ApplicationID && l.LicenseClass == ClassID);

                    if(license != null)
                    {
                        LicenseID = license.LicenseID;
                        DriverID = license.DriverID;
                        LicenseClassID = license.LicenseClass;
                        IssueDate = license.IssueDate;
                        ExpDate = license.ExpirationDate;
                        Notes = license.Notes;
                        PaidFees = license.PaidFees;
                        isActive = license.IsActive;
                        IssueReason = license.IssueReason;
                        CreatedByUserID = license.CreatedByUserID;

                        isFound = true;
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
            }

            return isFound;
        }

        public static bool GetLDLicenseInfoADO(int ApplicationID, int ClassID, ref int LicenseID, ref int DriverID, ref int LicenseClassID, ref DateTime IssueDate,
            ref DateTime ExpDate, ref string Notes, ref Decimal PaidFees, ref bool isActive, ref int IssueReason, ref int CreatedByUserID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = "SELECT * FROM Licenses WHERE ApplicationID = @ApplicationID AND LicenseClass = @ClassID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@ClassID", ClassID);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // record was found
                    isFound = true;

                    LicenseID = (int)reader["LicenseID"];
                    DriverID = (int)reader["DriverID"];
                    LicenseClassID = (int)reader["LicenseClass"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpDate = (DateTime)reader["ExpirationDate"];
                    PaidFees = (decimal)reader["PaidFees"];
                    isActive = (bool)reader["isActive"];
                    IssueReason = Convert.ToInt32(reader["IssueReason"]);
                    CreatedByUserID = (int)reader["CreatedByUserID"];

                    if (reader["Notes"] != DBNull.Value)
                    {
                        Notes = (string)reader["Notes"];
                    }
                    else
                    {
                        Notes = "";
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

        // Get License by licenseID
        public static bool GetLDLicenseInfoByID(int LicenseID, ref int DriverID, ref int ApplicationID, ref int LicenseClassID, ref DateTime IssueDate,
            ref DateTime ExpDate, ref string Notes, ref Decimal PaidFees, ref bool isActive, ref int IssueReason, ref int CreatedByUserID)
        {
            bool isFound = false;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var license = context.Licenses
                        .AsNoTracking()
                        .SingleOrDefault(l => l.LicenseID == LicenseID);

                    if (license != null)
                    {
                        DriverID = license.DriverID;
                        ApplicationID = license.ApplicationID;
                        LicenseClassID = license.LicenseClass;
                        IssueDate = license.IssueDate;
                        ExpDate = license.ExpirationDate;
                        Notes = license.Notes;
                        PaidFees = license.PaidFees;
                        isActive = license.IsActive;
                        IssueReason = license.IssueReason;
                        CreatedByUserID = license.CreatedByUserID;

                        isFound = true;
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
            }

            return isFound;
        }

        public static bool GetLDLicenseInfoByIDADO(int LicenseID, ref int DriverID, ref int ApplicationID, ref int LicenseClassID, ref DateTime IssueDate,
            ref DateTime ExpDate, ref string Notes, ref Decimal PaidFees, ref bool isActive, ref int IssueReason, ref int CreatedByUserID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = "SELECT * FROM Licenses WHERE LicenseID = @LicenseID";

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

                    DriverID = (int)reader["DriverID"];
                    ApplicationID = (int)reader["ApplicationID"];
                    LicenseClassID = (int)reader["LicenseClass"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpDate = (DateTime)reader["ExpirationDate"];
                    PaidFees = (decimal)reader["PaidFees"];
                    isActive = (bool)reader["isActive"];
                    IssueReason = Convert.ToInt32(reader["IssueReason"]);
                    CreatedByUserID = (int)reader["CreatedByUserID"];

                    if (reader["Notes"] != DBNull.Value)
                    {
                        Notes = (string)reader["Notes"];
                    }
                    else
                    {
                        Notes = "";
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

        // Add a new license
        public static int AddNewLicense(int ApplicationID, int DriverID, int LicenseClassID, DateTime IssueDate, DateTime ExpirationDate, string Notes,
            decimal PaidFees, bool isActive, int IssueReason, int CreatedByUserID)
        {
            int licenseId = -1;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var license = new License
                    {
                        ApplicationID = ApplicationID,
                        DriverID = DriverID,
                        LicenseClass = LicenseClassID,
                        IssueDate = IssueDate,
                        ExpirationDate = ExpirationDate,
                        Notes = Notes,
                        PaidFees = PaidFees,
                        IsActive = isActive,
                        IssueReason = (byte)IssueReason,
                        CreatedByUserID = CreatedByUserID
                    };


                    context.Add(license);
                    context.SaveChanges();

                    licenseId = license.LicenseID;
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
            }

            return licenseId;
        }

        public static int AddNewLicenseADO(int ApplicationID, int DriverID, int LicenseClassID, DateTime IssueDate, DateTime ExpirationDate, string Notes,
            decimal PaidFees, bool isActive, int IssueReason, int CreatedByUserID)
        {
            int LicenseID = -1;
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"INSERT INTO Licenses
                           (
                            ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, isActive, IssueReason, CreatedByUserID
                           )
                             VALUES
                            (
                            @ApplicationID, @DriverID, @LicenseClassID, @IssueDate, @ExpirationDate, @Notes, @PaidFees, @isActive, @IssueReason, @CreatedByUserID
                            )
                            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            command.Parameters.AddWithValue("@Notes", Notes);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@isActive", isActive);
            command.Parameters.AddWithValue("@IssueReason", IssueReason);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LicenseID = insertedID;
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
            }
            finally
            {
                connection.Close();
            }

            return LicenseID;

        }

        // Deactivate a licnese before issuing replacement or renewing
        public static bool DeactivateLDLicense(int LicenseID)
        {
            int rowsAffected = 0;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var license = context.Licenses
                        .Find(LicenseID);

                    license.IsActive = false;

                    rowsAffected = context.SaveChanges();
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
            }

            return (rowsAffected > 0);
        }
        public static bool DeactivateLDLicenseADO(int LicenseID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"Update Licenses SET IsActive = 0 WHERE LicenseID = @LicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);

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
                //Console.WriteLine("Error: " + ex.ToString());
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);

        }

        // Get full license history of a person

        public static DataTable GetLicenseHistory(int PersonID)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var licenses = context.Licenses
                        .Where(l => l.Driver.PersonID == PersonID)
                        .Select
                        ( l => new
                            {
                                l.LicenseID,
                                l.ApplicationID,
                                l.licenseClass.ClassName,
                                l.IssueDate,
                                l.ExpirationDate,
                                l.IsActive
                            }
                            
                        ).ToList();

                    if(licenses != null)
                    {
                        dt = Settings.ToDataTable(licenses);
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
            }

            return dt;
        }

        public static DataTable GetLicenseHistoryADO(int PersonID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"SELECT Licenses.LicenseID, Licenses.ApplicationID, LicenseClasses.ClassName, Licenses.IssueDate, Licenses.ExpirationDate, Licenses.IsActive
                             FROM     Drivers INNER JOIN
                                      Licenses ON Drivers.DriverID = Licenses.DriverID INNER JOIN
                                      LicenseClasses ON Licenses.LicenseClass = LicenseClasses.LicenseClassID INNER JOIN
                                      People ON Drivers.PersonID = People.PersonID
                             WHERE People.PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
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
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        // International Licenses

        // Get all international licenses
        public static DataTable GetAllInternationalLicenses()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var licenses = context.InternationalLicenses
                        .Select
                        (
                            il => new
                            {
                                ILicenseID = il.InternationalLicenseID,
                                il.ApplicationID,
                                il.DriverID,
                                il.ExpirationDate,
                                il.IsActive,
                                LocalLicenseID = il.IssuedUsingLocalLicenseID,
                                il.IssueDate,
                                il.CreatedByUserID
                            }

                        )
                        
                        .ToList();

                    if (licenses != null)
                        dt = Settings.ToDataTable(licenses);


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
            }

            return dt;
        }

        public static DataTable GetAllInternationalLicensesADO()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"SELECT * FROM InternationalLicenses";

            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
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
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        // Get Inernational License Info
        public static bool GetIDLicenseInfo(int LicenseID, ref int DriverID, ref int ApplicationID, ref int IssuedUsingLocalLicenseID, ref DateTime IssueDate,
           ref DateTime ExpDate, ref bool isActive, ref int CreatedByUserID)
        {
            bool isFound = false;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var internationlLicense = context.InternationalLicenses
                        .AsNoTracking()
                        .SingleOrDefault(il => il.InternationalLicenseID == LicenseID);

                    if(internationlLicense != null)
                    {
                        DriverID = internationlLicense.DriverID;
                        ApplicationID = internationlLicense.ApplicationID;
                        IssuedUsingLocalLicenseID = internationlLicense.IssuedUsingLocalLicenseID;
                        IssueDate = internationlLicense.IssueDate;
                        ExpDate = internationlLicense.ExpirationDate;
                        isActive = internationlLicense.IsActive;
                        CreatedByUserID = internationlLicense.CreatedByUserID;

                        isFound = true;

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
            }

            return isFound;
        }
        public static bool GetIDLicenseInfoADO(int LicenseID, ref int DriverID, ref int ApplicationID, ref int IssuedUsingLocalLicenseID, ref DateTime IssueDate,
           ref DateTime ExpDate, ref bool isActive, ref int CreatedByUserID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = "SELECT * FROM InternationalLicenses WHERE InternationalLicenseID = @LicenseID AND isActive = 1";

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

                    DriverID = (int)reader["DriverID"];
                    ApplicationID = (int)reader["ApplicationID"];
                    IssuedUsingLocalLicenseID = (int)reader["IssuedUsingLocalLicenseID"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpDate = (DateTime)reader["ExpirationDate"];
                    isActive = (bool)reader["isActive"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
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

        // Add a new International License
        public static int AddNewInernationalLicense(int ApplicationID, int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate,
            bool isActive, int CreatedByUserID)
        {
            int LicenseID = -1;
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"INSERT INTO InternationalLicenses
                           (
                            ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, isActive, CreatedByUserID
                           )
                             VALUES
                            (
                            @ApplicationID, @DriverID, @IssuedUsingLocalLicenseID, @IssueDate, @ExpirationDate,  @isActive, @CreatedByUserID
                            )
                            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            command.Parameters.AddWithValue("@isActive", isActive);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LicenseID = insertedID;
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
            }
            finally
            {
                connection.Close();
            }

            return LicenseID;

        }

        // Get International License History of a Person
        public static DataTable GetInterNationalLicenseHistory(int PersonID)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var licenses = context.InternationalLicenses
                        .Where(il => il.Driver.PersonID == PersonID)
                        .Select
                        (il => new
                            {
                               ILicenseID = il.InternationalLicenseID,
                               il.ApplicationID,
                               LocalLicenseID = il.IssuedUsingLocalLicenseID,
                               il.IssueDate,
                               il.ExpirationDate,
                               il.IsActive
                            }

                        ).ToList();

                    if (licenses != null)
                    {
                        dt = Settings.ToDataTable(licenses);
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
            }

            return dt;
        }

        public static DataTable GetInterNationalLicenseHistoryADO(int PersonID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"SELECT InternationalLicenses.InternationalLicenseID AS 'Int.License ID',
                                    InternationalLicenses.ApplicationID AS 'Application ID',
                                    InternationalLicenses.IssuedUsingLocalLicenseID AS 'L.License ID',
                                    InternationalLicenses.IssueDate AS 'Issued Date',
                                    InternationalLicenses.ExpirationDate AS 'Expiration Date',
                                    InternationalLicenses.IsActive AS 'Is Active' 
                             FROM   Drivers 
                                    INNER JOIN
                                    InternationalLicenses ON Drivers.DriverID = InternationalLicenses.DriverID 
                                    INNER JOIN
                                    People ON Drivers.PersonID = People.PersonID
				             WHERE  People.PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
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
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        // Check if International License Exist

        public static bool isInterLicenseExist(int LocalLicenseID)
        {
            bool isFound = false;

            try
            {
                using(var context = new AppDbContext(Settings.options))
                {
                    isFound = context.InternationalLicenses
                        .AsNoTracking()
                        .Where(il => il.IssuedUsingLocalLicenseID == LocalLicenseID)
                        .Any();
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
            }

            return isFound;
        }
        public static bool isInterLicenseExistADO(int LocalLicenseID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = "SELECT Found = 1 FROM InternationalLicenses WHERE IssuedUsingLocalLicenseID = @LocalLicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalLicenseID", LocalLicenseID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isFound = reader.HasRows;
                reader.Close();
            }
            catch (SqlException ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();

            }
            return isFound;
        }

        // Detained Liceses
        public static DataTable GetAllDetainedLicenses()

        {
            DataTable dt = new DataTable();

            try
            {
                using(var context = new AppDbContext(Settings.options))
                {
                    var detainedLicenses = context.DetainedLicenses
                        .Select(dl => new
                        {
                            dl.DetainID,
                            dl.LicenseID,
                            dl.DetainDate,
                            dl.IsReleased,
                            dl.FineFees,
                            dl.ReleaseDate,
                            dl.License.Driver.Person.NationalNo,

                            FullName = dl.License.Driver.Person.FirstName + " " + 
                            dl.License.Driver.Person.SecondName + " " + 
                            dl.License.Driver.Person.ThirdName + " " + 
                            dl.License.Driver.Person.ThirdName,

                            RelaseAppID = dl.ReleaseApplicationID
                        }).ToList();

                    if(detainedLicenses != null)
                    {
                        dt = Settings.ToDataTable(detainedLicenses);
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
            }

            return dt;
        }
        public static DataTable GetAllDetainedLicensesADO()

        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"SELECT DetainedLicenses.DetainID AS 'D.ID', DetainedLicenses.LicenseID AS 'L.ID', DetainedLicenses.DetainDate AS 'D.Date', 
                                    DetainedLicenses.IsReleased AS 'Is Released', DetainedLicenses.FineFees AS 'Fine Fees', DetainedLicenses.ReleaseDate
                                    AS 'Release Date', People.NationalNo AS 'N.No.',
                                     People.FirstName + People.SecondName + People.ThirdName + People.LastName AS 'Full Name', DetainedLicenses.ReleaseApplicationID as 'Release App.ID'

                             FROM    People INNER JOIN
                                     Drivers ON People.PersonID = Drivers.PersonID INNER JOIN
                                     Licenses ON Drivers.DriverID = Licenses.DriverID INNER JOIN
                                     DetainedLicenses ON Licenses.LicenseID = DetainedLicenses.LicenseID
                                     ORDER BY DetainedLicenses.DetainID";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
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
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        // Check if a certain license is detained or not

        public static bool isLicenseDetained(int LicenseID)
        {
            bool isFound = false;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    isFound = context.DetainedLicenses
                        .Where(dl => dl.LicenseID == LicenseID && dl.IsReleased == false)
                        .Any();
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
            }

            return isFound;
        }

        public static bool isLicenseDetainedADO(int LicenseID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"SELECT FOUND = 1 FROM DetainedLicenses WHERE LicenseID = @LicenseID AND IsReleased = 0";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);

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
                isFound = false;
            }
            finally
            {
                connection.Close();

            }
            return isFound;
        }

        // Detain a License
        public static int DetainALicense(int LicenseID, DateTime DetainDate, decimal FineFees, int CreatedByUserID, bool isReleased)
        {
            int DetainId = -1;

            try
            {
                using(var context = new AppDbContext(Settings.options))
                {
                    var detainLicense = new DetainedLicense
                    {
                        LicenseID = LicenseID,
                        DetainDate = DetainDate,
                        FineFees = FineFees,
                        IsReleased = isReleased,
                        CreatedByUserID = CreatedByUserID

                    };

                    context.Add(detainLicense);

                    context.SaveChanges();

                    DetainId = detainLicense.DetainID;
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
            }

            return DetainId;
        }
        public static int DetainALicenseADO(int LicenseID, DateTime DetainDate, decimal FineFees, int CreatedByUserID, bool isReleased)
        {
            int DetainID = -1;
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"INSERT INTO DetainedLicenses
                           (
                            LicenseID, DetainDate, FineFees, CreatedByUserID, isReleased
                           )
                             VALUES
                            (
                            @LicenseID, @DetainDate, @FineFees, @CreatedByUserID, @isReleased
                            )
                            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@DetainDate", DetainDate);
            command.Parameters.AddWithValue("@FineFees", FineFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@isReleased", isReleased);


            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    DetainID = insertedID;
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
            }
            finally
            {
                connection.Close();
            }

            return DetainID;

        }

        // Get a detained license info
        public static bool GetDetainedLicenseInfo(int LicenseID, ref int DetainID, ref DateTime DetainDate, ref decimal FineFees, ref int CreatedByUserID,
            ref bool isReleased, ref DateTime ReleaseDate, ref int ReleasedByUserID, ref int ReleaseApplicationID)
        {
            bool isFound = false;

            try
            {
                using(var contenxt = new AppDbContext(Settings.options))
                {
                    var detainedLicense = contenxt.DetainedLicenses
                        .SingleOrDefault(dl => dl.LicenseID == LicenseID && dl.IsReleased == false);

                    if(detainedLicense != null)
                    {
                        DetainID = detainedLicense.DetainID;
                        DetainDate = detainedLicense.DetainDate;
                        FineFees = detainedLicense.FineFees;
                        CreatedByUserID = detainedLicense.CreatedByUserID;
                        isReleased = detainedLicense.IsReleased;


                        if(detainedLicense.ReleaseDate != null)
                            ReleaseDate = (DateTime)detainedLicense.ReleaseDate;

                        if (detainedLicense.ReleasedByUserID != null)
                            ReleasedByUserID = (int)detainedLicense.ReleasedByUserID;

                        if (detainedLicense.ReleaseApplicationID != null)
                            ReleaseApplicationID = (int)detainedLicense.ReleaseApplicationID;

                        isFound = true;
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
            }

            return isFound;
        }
        public static bool GetDetainedLicenseInfoADO(int LicenseID, ref int DetainID, ref DateTime DetainDate, ref decimal FineFees, ref int CreatedByUserID,
            ref bool isReleased, ref DateTime ReleaseDate, ref int ReleasedByUserID, ref int ReleaseApplicationID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = "SELECT * FROM DetainedLicenses WHERE LicenseID = @LicenseID AND IsReleased = 0";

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

                    DetainID = (int)reader["DetainID"];
                    DetainDate = (DateTime)reader["DetainDate"];
                    FineFees = (decimal)reader["FineFees"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    isReleased = (bool)reader["IsReleased"];

                    if(reader["ReleaseDate"] != DBNull.Value)
                    {
                        ReleaseDate = (DateTime)reader["ReleaseDate"];
                    }

                    if (reader["ReleasedByUserID"] != DBNull.Value)
                    {
                        ReleasedByUserID = (int)reader["ReleasedByUserID"];
                    }

                    if (reader["ReleaseApplicationID"] != DBNull.Value)
                    {
                        ReleaseApplicationID = (int)reader["ReleaseApplicationID"];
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


        // Relase a detained license

        public static bool ReleaseLicense(int LicenseID, bool isReleased, DateTime ReleaseDate, int ReleasedByUserID, int ReleaseApplicationID)
        {
            int rowsAffected = 0;

            try
            {
                using (var contenxt = new AppDbContext(Settings.options))
                {
                    var license = contenxt.DetainedLicenses
                        .SingleOrDefault(dl => dl.LicenseID == LicenseID);

                    if(license != null)
                    {
                        license.IsReleased = isReleased;
                        license.ReleaseDate = ReleaseDate;
                        license.ReleasedByUserID = ReleasedByUserID;
                        license.ReleaseApplicationID = ReleaseApplicationID;
                    }

                    rowsAffected = contenxt.SaveChanges();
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
            }

            return (rowsAffected > 0);
        }
        public static bool ReleaseLicenseADO(int LicenseID, bool isReleased, DateTime ReleaseDate, int ReleasedByUserID, int ReleaseApplicationID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"Update DetainedLicenses
                            set 
                                IsReleased = @isReleased,
                                ReleaseDate = @ReleaseDate,
                                ReleasedByUserID = @ReleasedByUserID,
                                ReleaseApplicationID = @ReleaseApplicationID

                                Where LicenseID = @LicenseID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@isReleased", isReleased);
            command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
            command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
            command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);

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
                //Console.WriteLine("Error: " + ex.ToString());
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);

        }

    }
}

