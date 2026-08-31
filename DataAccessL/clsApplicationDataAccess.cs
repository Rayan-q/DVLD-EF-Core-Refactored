using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using DataAccessLSettings;
using DataAccessL.Data;
using DataAccessL.Models;
using Microsoft.EntityFrameworkCore;

namespace ApplicationsDataAccessL
{
    public class clsApplicationDataAccess
    {

        public static DataTable GetAllApplications()
        {
            List<Application> applications = new List<Application>();

            using (var context = new AppDbContext(Settings.options))
            {
                applications = context.Applications.ToList();
            }

            return Settings.ToDataTable(applications);
        }

        public static bool GetApplicationInfoInfoByID(int ApplicationID, ref int ApplicantPersonID, ref DateTime ApplicationDate, ref int ApplicationTypeID,
            ref int ApplicationStatus, ref DateTime LastStatusDate, ref decimal PaidFees, ref int CreatedByUserID)
        {
            bool isFound = false;
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var application = context.Applications
                        .Where(ap => ap.ApplicationID == ApplicationID)
                        .Select(ap => new
                        {
                            ap.ApplicantPersonID,
                            ap.ApplicationDate,
                            ap.ApplicationTypeID,
                            ap.ApplicationStatus,
                            ap.LastStatusDate,
                            ap.PaidFees,
                            ap.CreatedByUserID
                        }).SingleOrDefault();

                    if(application == null)
                    {
                        return isFound;
                    }

                    ApplicantPersonID = application.ApplicantPersonID;
                    ApplicationDate = application.ApplicationDate;
                    ApplicationTypeID = application.ApplicationTypeID;
                    ApplicationStatus = application.ApplicationStatus;
                    LastStatusDate = application.LastStatusDate;
                    PaidFees = application.PaidFees;
                    CreatedByUserID = application.CreatedByUserID;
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

        public static async Task<int> AddNewApplication(int ApplicantPersonID, DateTime ApplicationDate, int ApplicationTypeID
            , int ApplicationStatus, DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID)
        {
            int ApplicationID = 0;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var application = new Application();

                    application.ApplicantPersonID = ApplicantPersonID;
                    application.ApplicationDate = ApplicationDate;
                    application.ApplicationTypeID = ApplicationTypeID;
                    application.ApplicationStatus = (byte)ApplicationStatus;
                    application.LastStatusDate = LastStatusDate;
                    application.PaidFees = PaidFees;
                    application.CreatedByUserID = CreatedByUserID;

                    context.Add(application);
                    await context.SaveChangesAsync();

                    ApplicationID = application.ApplicationID;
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

            return ApplicationID;
        }

        public static bool GetApplicatoinInfoByLDLApplicationID(int LDLApplicationID, ref int ApplicationID, ref int ApplicantID,
            ref DateTime ApplicationDate, ref int ApplicationTypeID, ref int ApplicationStatus,
            ref DateTime LastStatusDate, ref decimal PaidFees, ref int CreatedByUserID)
        {
            bool isFound = false;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var application = context.LocalDrivingLicenseApplications
                        .Where(ldl => ldl.LocalDrivingLicenseApplicationID == LDLApplicationID).AsNoTracking()
                        .Select(ldl => ldl.Application)
                        .Select(ap => new
                        {
                            ap.ApplicationID,
                            ap.ApplicantPersonID,
                            ap.ApplicationDate,
                            ap.ApplicationTypeID,
                            ap.ApplicationStatus,
                            ap.LastStatusDate,
                            ap.PaidFees,
                            ap.CreatedByUserID

                        })
                        .SingleOrDefault();

                    if (application == null)
                        return isFound;

                    ApplicationID = application.ApplicationID;
                    ApplicantID = application.ApplicantPersonID;
                    ApplicationDate = application.ApplicationDate;
                    ApplicationTypeID = application.ApplicationTypeID;
                    ApplicationStatus = application.ApplicationStatus;
                    LastStatusDate = application.LastStatusDate;
                    PaidFees = application.PaidFees;
                    CreatedByUserID = application.CreatedByUserID;
                    isFound = true;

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

        public static async Task<bool> UpdateApplication(int ApplicationID, int ApplicationStatus, DateTime LastStatusDate)
        {
            int affectedRows = 0;
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var Application = context.Applications.Find(ApplicationID);

                    if (Application == null)
                        return false;

                    Application.ApplicationStatus = (byte)ApplicationStatus;
                    Application.LastStatusDate = LastStatusDate;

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

        public static async Task<bool> CancelApplication(int ApplicationID)
        {
            int affectedRows = 0;
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var application = context.Applications.Find(ApplicationID);

                    application.ApplicationStatus = 2;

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
