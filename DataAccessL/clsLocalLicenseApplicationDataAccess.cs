using DataAccessL.Data;
using DataAccessL.Models;
using DataAccessLSettings;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Diagnostics;

namespace LDLApplicationsDataAccessL
{
    public class clsLocalLicenseApplicationDataAccess
    {
        // Local Driving License Applications
        public static DataTable GetAllLDLApplications()
        {
            DataTable dt = new DataTable();
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var ldlApplications = context.LocalDrivingLicenseApplications
                        .Select(ldl => new
                        {
                            L_D_L_Application_ID = ldl.LocalDrivingLicenseApplicationID,
                            License_Class = ldl.LicenseClass.ClassName,
                            National_No = ldl.Application.Person.NationalNo,

                            Full_Name = ldl.Application.Person.FirstName + " " +
                                        ldl.Application.Person.SecondName + " " +
                                        ldl.Application.Person.ThirdName + " " +
                                        ldl.Application.Person.LastName,

                            Applicatoin_Date = ldl.Application.ApplicationDate,

                            Passed_Tests = ldl.TestAppointments.Count(ta => 
                                            ta.Test.TestResult != null && 
                                            ta.Test.TestResult == true),

                            Status = ldl.Application.ApplicationStatus == 1 ? "New" :
                                     ldl.Application.ApplicationStatus == 2 ? "Cancelled" :
                                     ldl.Application.ApplicationStatus == 3 ? "Complete" : "Unknown"
                        })
                        .ToList();

                    if (ldlApplications != null)
                    {
                        dt = Settings.ToDataTable(ldlApplications);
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

        public static DataTable GetAllLDLApplicationsADO()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"SELECT 
                                    LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID AS 'L.D.L.ApplicationID',
                                    LicenseClasses.ClassName, People.NationalNo, People.FirstName + ' ' + 
                                    People.SecondName + ' ' + People.ThirdName + ' ' + People.LastName AS 'Full Name', 
                                    Applications.ApplicationDate, 
                                    COUNT(CASE WHEN Tests.TestResult = 1 THEN 1 ELSE NULL END) AS 'Passed Tests',
                                    CASE
                                        WHEN Applications.ApplicationStatus = 1 THEN 'New'
                                        WHEN Applications.ApplicationStatus = 2 THEN 'Cancelled'
                                        WHEN Applications.ApplicationStatus = 3 THEN 'Completed'
                                    END AS 'Status'
                                FROM 
                                    LocalDrivingLicenseApplications 
                                     JOIN LicenseClasses 
                                        ON LocalDrivingLicenseApplications.LicenseClassID = LicenseClasses.LicenseClassID 
                                     JOIN Applications 
                                        ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID 
                                     JOIN People 
                                        ON Applications.ApplicantPersonID = People.PersonID 
                                     JOIN TestAppointments 
                                        ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID 
                                     JOIN Tests 
                                        ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                                GROUP BY 
                                    LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID,
                                    LicenseClasses.ClassName, 
                                    People.NationalNo, 
                                    People.FirstName, 
                                    People.SecondName,
                                    People.ThirdName, 
                                    People.LastName, 
                                    Applications.ApplicationDate, 
                                    Applications.ApplicationStatus;
                                    ";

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

        public static bool GetApplicationInfoByID(int LDLApplicationID, ref int ApplicationID, ref int PersonID, ref DateTime ApplicationDate, ref int LicenseClassID, ref int PassedTests)
        {
            bool isFound = false;
            try
            {
                using(var context= new AppDbContext(Settings.options))
                {
                    var LDLApplication = context.LocalDrivingLicenseApplications
                        .Where(ldl => ldl.LocalDrivingLicenseApplicationID == LDLApplicationID)
                        .Select(ldl => new
                        {
                            ldl.ApplicationID,
                            ldl.Application.ApplicantPersonID,
                            ldl.Application.ApplicationDate,
                            ldl.LicenseClassID,
                            Passed_Tests = ldl.TestAppointments.Count(ta => ta.Test.TestResult == true)
                        }).SingleOrDefault();

                    if(LDLApplication != null)
                    {
                        ApplicationID = LDLApplication.ApplicationID;
                        PersonID = LDLApplication.ApplicantPersonID;
                        ApplicationDate = LDLApplication.ApplicationDate;
                        LicenseClassID = LDLApplication.LicenseClassID;
                        PassedTests = LDLApplication.Passed_Tests;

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
                Console.WriteLine("Error" + ex.Message.ToString());
            }

            return isFound;
        }

        public static bool GetApplicationInfoByIDADO(int LDLApplicationID, ref int ApplicationID, ref int PersonID, ref DateTime ApplicationDate, ref int LicenseClassID, ref int PassedTests)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"SELECT 
                                    LocalDrivingLicenseApplications.ApplicationID, People.PersonID,
                                    Applications.ApplicationDate, LocalDrivingLicenseApplications.LicenseClassID, 
                                    COUNT(CASE WHEN Tests.TestResult = 1 THEN 1 ELSE NULL END) as 'PassedTests'

                             FROM     Applications 
                             INNER JOIN LocalDrivingLicenseApplications 
                                    ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID 
                             INNER JOIN People 
                                    ON Applications.ApplicantPersonID = People.PersonID 
                             Left JOIN TestAppointments 
                                    ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID 
                             Left JOIN Tests 
                                    ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID 
                             INNER JOIN LicenseClasses 
                                    ON LocalDrivingLicenseApplications.LicenseClassID = LicenseClasses.LicenseClassID

				             WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LDLApplication
				             GROUP BY LocalDrivingLicenseApplications.ApplicationID, People.PersonID, Applications.ApplicationDate, LocalDrivingLicenseApplications.LicenseClassID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LDLApplication", LDLApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // record was found
                    isFound = true;

                    PersonID = (int)reader["PersonID"];
                    ApplicationID = (int)reader["ApplicationID"];
                    ApplicationDate = (DateTime)reader["ApplicationDate"];
                    LicenseClassID = (int)reader["LicenseClassID"];
                    PassedTests = (int)reader["PassedTests"];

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

        public static int AddNewLDLApplication(int ApplicationID, int LicenseClassID)
        {
            int LDLApplicationID = -1;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var newLDLApplication = new LocalDrivingLicenseApplication
                    {
                        ApplicationID = ApplicationID,
                        LicenseClassID = LicenseClassID
                    };

                    context.Add(newLDLApplication);

                    context.SaveChanges();

                    LDLApplicationID = newLDLApplication.LocalDrivingLicenseApplicationID;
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

            return LDLApplicationID;
        }
        public static int AddNewLDLApplicationADO(int ApplicationID, int LicenseClassID)
        {
            int LDLApplicationID = -1;
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"INSERT INTO LocalDrivingLicenseApplications
                           (
                            ApplicationID, LicenseClassID
                           )
                             VALUES
                            (
                            @ApplicationID, @LicenseClassID
                            )
                            SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LDLApplicationID = insertedID;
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

            return LDLApplicationID;

        }

        public static bool UpdateLDLApplication(int LDLApplicationID, int LicenseClassID)
        {
            int rowsAffected = 0;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var LDLApplication = context.LocalDrivingLicenseApplications
                        .Find(LDLApplicationID);

                    if(LDLApplication != null)
                    {
                        LDLApplication.LicenseClassID = LicenseClassID;

                        rowsAffected = context.SaveChanges();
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

            return (rowsAffected > 0);
        }

        public static bool UpdateLDLApplicationADO(int LDLApplicationID, int LicenseClassID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"UPDATE LocalDrivingLicenseApplications
                             SET LicenseClassID = @LicenseClassID
                             WHERE LocalDrivingLicenseApplicationID = @LDLApplicationID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LDLApplicationID", LDLApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);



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

        public static bool DeleteApplication(int ApplicationID, int LDLApplicationID)
        {
            int rowsAffected = 0;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var LDLApplication = context.LocalDrivingLicenseApplications
                        .Find(LDLApplicationID);

                    if(LDLApplication != null)
                    {
                        context.Remove(LDLApplication);


                        // Had to configure on delete behavior in ef core relatioships configurations
                        // as well as the relationship constrains in the DB
                        rowsAffected = context.SaveChanges();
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

            return (rowsAffected > 0);
        }
        public static bool DeleteApplicationADO(int ApplicationID, int LDLApplicationID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(Settings.ConnectionString);


            // The query is long because I did not know on delete cascade existed :-)
            string query = @"
                             DELETE Tests
                             FROM Tests
                             INNER JOIN TestAppointments 
                             ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                             INNER JOIN LocalDrivingLicenseApplications 
                             ON TestAppointments.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
                             WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LDLApplicationID;

                             DELETE TestAppointments
                             FROM TestAppointments
                             INNER JOIN LocalDrivingLicenseApplications ON TestAppointments.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
                             WHERE LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LDLApplicationID;

                             DELETE FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @LDLApplicationID
                             DELETE FROM Applications WHERE ApplicationID = @ApplicationID
                             ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LDLApplicationID", LDLApplicationID);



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
            return (rowsAffected > 1);
        }

        // License classes

        // Get all License Classes
        public static DataTable GetAllLicenseClasses()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var licenseClasses = context.LicenseClasses
                        .AsNoTracking()
                        .ToList();

                    if(licenseClasses != null)
                    {
                        dt = Settings.ToDataTable(licenseClasses);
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
        public static DataTable GetAllLicenseClassesADO()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"SELECT * FROM LicenseClasses";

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

        // Get license class info by class name
        public static bool GetClassInfoByName(string ClassName, ref int LicenseClassID, ref string ClassDescription,
            ref int MinimumAllowedAge, ref int DefaultValidityLength, ref decimal ClassFees)
        {
            bool isFound = false;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var licenseClass = context.LicenseClasses
                        .SingleOrDefault(lc => lc.ClassName == ClassName);

                    if(licenseClass != null)
                    {
                        LicenseClassID = licenseClass.LicenseClassID;
                        ClassDescription = licenseClass.ClassDescription;
                        MinimumAllowedAge = licenseClass.MinimumAllowedAge;
                        DefaultValidityLength = licenseClass.DefaultValidityLength;
                        ClassFees = licenseClass.ClassFees;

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
                Console.WriteLine("Error" + ex.Message.ToString());
            }

            return isFound;
        }

        public static bool GetClassInfoByNameADO(string ClassName, ref int LicenseClassID, ref string ClassDescription,
            ref int MinimumAllowedAge, ref int DefaultValidityLength, ref decimal ClassFees)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = "SELECT * FROM LicenseClasses WHERE ClassName = @ClassName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ClassName", ClassName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // record was found
                    isFound = true;

                    LicenseClassID = (int)reader["LicenseClassID"];
                    ClassDescription = (string)reader["ClassDescription"];
                    MinimumAllowedAge = Convert.ToInt32(reader["MinimumAllowedAge"]);
                    DefaultValidityLength = Convert.ToInt32(reader["DefaultValidityLength"]);
                    ClassFees = (decimal)reader["ClassFees"];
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


        // Get license class info by class ID
        public static bool GetClassInfoByID(int LicenseClassID, ref string ClassName, ref string ClassDescription,
    ref int MinimumAllowedAge, ref int DefaultValidityLength, ref decimal ClassFees)
        {
            bool isFound = false;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var licenseClass = context.LicenseClasses
                        .SingleOrDefault(lc => lc.LicenseClassID == LicenseClassID);

                    if (licenseClass != null)
                    {
                        ClassName = licenseClass.ClassName;
                        ClassDescription = licenseClass.ClassDescription;
                        MinimumAllowedAge = licenseClass.MinimumAllowedAge;
                        DefaultValidityLength = licenseClass.DefaultValidityLength;
                        ClassFees = licenseClass.ClassFees;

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
                Console.WriteLine("Error" + ex.Message.ToString());
            }

            return isFound;
        }

        public static bool GetClassInfoByIDADO(int LicenseClassID, ref string ClassName, ref string ClassDescription,
    ref int MinimumAllowedAge, ref int DefaultValidityLength, ref decimal ClassFees)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = "SELECT * FROM LicenseClasses WHERE LicenseClassID = @LicenseClassID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // record was found
                    isFound = true;

                    ClassName = (string)reader["ClassName"];
                    ClassDescription = (string)reader["ClassDescription"];
                    MinimumAllowedAge = Convert.ToInt32(reader["MinimumAllowedAge"]);
                    DefaultValidityLength = Convert.ToInt32(reader["DefaultValidityLength"]);
                    ClassFees = (decimal)reader["ClassFees"];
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


        // Check if license class exist

        public static bool isLicenseClassExist(int LicenseClassID, int ApplicantID)
        {
            bool isFound = false;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    isFound = context.LocalDrivingLicenseApplications
                        .Where(ldl => ldl.Application.ApplicantPersonID == ApplicantID &&
                                      ldl.LicenseClassID == LicenseClassID && 
                                      ldl.Application.ApplicationStatus == 1 ||
                                      ldl.Application.ApplicationStatus == 3)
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
                Console.WriteLine("Error" + ex.Message.ToString());
            }

            return isFound;
        }
        public static bool isLicenseClassExistADO(int LicenseClassID, int ApplicantID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(Settings.ConnectionString);

            string query = @"SELECT  FOUND = 1
                             FROM Applications INNER JOIN LocalDrivingLicenseApplications 
                             ON Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                             WHERE ApplicantPersonID = @ApplicantID 
                             AND LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID
                             AND (Applications.ApplicationStatus = 1 OR Applications.ApplicationStatus = 3)";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            command.Parameters.AddWithValue("@ApplicantID", ApplicantID);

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

    }
}
