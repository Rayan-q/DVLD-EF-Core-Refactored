using DataAccessL.Data;
using DataAccessLSettings;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Diagnostics;

namespace ApplicationTypesDataAccessL
{
    public class clsApplicationTypeDataAccess
    {
        public static async Task<DataTable> GetAllApplicationTypes()
        {
            DataTable dt = new DataTable();

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var applicationTypes = await context.ApplicationTypes
                        .AsNoTracking()
                        .ToListAsync();

                    if(applicationTypes != null)
                    {
                        dt = Settings.ToDataTable(applicationTypes);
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

        public static async Task<bool> UpdateApplicationType(int ApplicationTypeID, string ApplicationTypeTitle, decimal ApplicationFees)
        {
            int affectedRows = 0;
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var applicationType = context.ApplicationTypes.Find(ApplicationTypeID);

                    if(applicationType != null)
                    {
                        applicationType.ApplicationTypeTitle = ApplicationTypeTitle;
                        applicationType.ApplicationFees = ApplicationFees;

                        affectedRows = await context.SaveChangesAsync();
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

            return (affectedRows > 0);
        }

        public static bool GetApplicationTypeInfo(int ApplicationTypeID, ref string ApplicationTypeTitle, ref decimal ApplicationFees)
        {
            bool isFound = false;
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var applicationType = context.ApplicationTypes
                        .AsNoTracking()
                        .SingleOrDefault(at => at.ApplicationTypeID == ApplicationTypeID);

                    if (applicationType != null)
                    {
                        ApplicationTypeTitle = applicationType.ApplicationTypeTitle;
                        ApplicationFees = applicationType.ApplicationFees;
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

    }
}
