using DataAccessL.Data;
using DataAccessL.Models;
using DataAccessLSettings;
using DriversDataAccessL;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestTypesDataAccess
{
    public class clsTestTypesAccessData
    {
        public static DataTable GetAllTestTypes()
        {
            DataTable dt = new DataTable();
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var testTypes = context.TestTypes
                        .AsNoTracking()
                        .ToList();

                    if(testTypes != null)
                    {
                        dt = Settings.ToDataTable(testTypes);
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

        public static DataTable GetAllTestTypesADO()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(DataAccessLSettings.Settings.ConnectionString);

            string query = @"SELECT * FROM TestTypes";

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

        public static bool UpdateTestType(int TestTypeID, string TestTypeTitle, string TestTypeDescription, decimal TestTypeFees)
        {
            int rowsAffected = 0;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var testType = context.TestTypes
                        .Find(TestTypeID);

                    if(testType != null)
                    {
                        testType.TestTypeTitle = TestTypeTitle;
                        testType.TestTypeDescription = TestTypeDescription;
                        testType.TestTypeFees = TestTypeFees;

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

        public static bool UpdateTestTypeADO(int TestTypeID, string TestTypeTitle, string TestTypeDescription, decimal TestTypeFees)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(DataAccessLSettings.Settings.ConnectionString);

            string query = @"Update TestTypes
                            set 
                                TestTypeTitle = @TestTypeTitle,
                                TestTypeDescription = @TestTypeDescription,
                                TestTypeFees = @TestTypeFees
                                Where TestTypeID = @TestTypeID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@TestTypeTitle", TestTypeTitle);
            command.Parameters.AddWithValue("@TestTypeDescription", TestTypeDescription);
            command.Parameters.AddWithValue("@TestTypeFees", TestTypeFees);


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

        public static bool GetTestTypeInfo(int TestTypeID, ref string TestTypeTitle, ref string TestTypeDescription, ref decimal TestFees)
        {
            bool isFound = false;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var testType = context.TestTypes
                        .AsNoTracking()
                        .SingleOrDefault(tt => tt.TestTypeID == TestTypeID);

                    if (testType != null)
                    {
                        TestTypeTitle = testType.TestTypeTitle;
                        TestTypeDescription = testType.TestTypeDescription;
                        TestFees = testType.TestTypeFees;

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

        public static bool GetTestTypeInfoADO(int TestTypeID, ref string TestTypeTitle, ref string TestTypeDescription, ref decimal TestFees)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataAccessLSettings.Settings.ConnectionString);

            string query = "SELECT * FROM TestTypes WHERE TestTypeID = @TestTypeID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@TestTypeTitle", TestTypeTitle);
            command.Parameters.AddWithValue("@TestTypeDescription", TestTypeDescription);
            command.Parameters.AddWithValue("@TestFees", TestFees);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // record was found
                    isFound = true;

                    TestTypeTitle = (string)reader["TestTypeTitle"];
                    TestTypeDescription = (string)reader["TestTypeDescription"];
                    TestFees = (decimal)reader["TestTypeFees"];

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
    }
}
