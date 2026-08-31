using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using DataAccessLSettings;
using DataAccessL.Data;
using Microsoft.EntityFrameworkCore;

namespace CountriesDataAccess
{
    public class clsCountriesDataAccess
    {
        public static DataTable GetAllCountries()
        {
            DataTable dt = new DataTable();

            try
            {
               using (var context = new AppDbContext(Settings.options))
                {
                    var countries = context.Countries
                        .AsNoTracking()
                        .ToList();

                    if(countries != null)
                    {
                       dt = Settings.ToDataTable(countries);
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

        public static bool GetCountryByID(int CountryID, ref string CountryName)
        {
            bool isFound = false;
            try
            {
                using(var context = new AppDbContext(Settings.options))
                {
                    var country = context.Countries
                        .AsNoTracking()
                        .SingleOrDefault(c => c.CountryID == CountryID);

                    if(country != null)
                    {
                        CountryName = country.CountryName;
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

        public static bool GetCountryByName(string CountryName, ref int CountryID)
        {
            bool isFound = false;
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var country = context.Countries
                        .AsNoTracking()
                        .SingleOrDefault(c => c.CountryName == CountryName);

                    if (country != null)
                    {
                        CountryID = country.CountryID;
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
        public static bool GetCountryByNameADO(string CountryName, ref int CountryID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(DataAccessLSettings.Settings.ConnectionString);

            string query = "SELECT * FROM Countries WHERE CountryName = @CountryName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // record was found
                    isFound = true;

                    CountryID = (int)reader["CountryID"];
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
