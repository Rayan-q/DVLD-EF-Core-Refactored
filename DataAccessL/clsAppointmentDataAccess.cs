using DataAccessL.Data;
using DataAccessL.Models;
using DataAccessLSettings;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Diagnostics;
using System.Net;
using System.Security.Policy;

namespace AppointmentsDataAccessL
{
    public class clsAppointmentDataAccess
    {
        public static async Task<DataTable> GetAllAppointmentsWithTypeAndApplicant(int LDLApplicationID, int AppTypeID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var appointments = await context.TestAppointments
                        .Where(app => app.LocalDrivingLicenseApplicationID == LDLApplicationID && app.TestTypeID == AppTypeID)
                        .Select(app => new
                        {
                            app.TestAppointmentID,
                            app.AppointmentDate,
                            app.PaidFees,
                            app.IsLocked
                        })
                        .ToListAsync();

                    if(appointments != null)
                    {
                        dt = Settings.ToDataTable(appointments);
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

        public static bool FindAppointmentByLDLAppID(int LDLApplicationID, ref int AppID, ref int AppTypeID, ref DateTime AppDate, ref decimal PaidFees, ref int CreatedByUserID, ref bool isLocked, ref int RetakeTestApplicationID)
        {
            bool isFound = false;
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var appointment = context.TestAppointments
                        .SingleOrDefault(app => app.LocalDrivingLicenseApplicationID == LDLApplicationID && app.IsLocked == false);

                    if(appointment  != null)
                    {
                        AppID = appointment.TestAppointmentID;
                        AppTypeID = appointment.TestTypeID;
                        AppDate = appointment.AppointmentDate;
                        PaidFees = appointment.PaidFees;
                        CreatedByUserID = appointment.CreatedByUserID;
                        isLocked = appointment.IsLocked;

                        if (appointment.RetakeTestApplicationID != null)
                            RetakeTestApplicationID = (int)appointment.RetakeTestApplicationID;
                        else
                            RetakeTestApplicationID = 0;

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

        public static async Task<bool> isActiveTestTypeExistInAppointment(int LDLapplicationID, int TestTypeID)
        {
            bool isFound = false;
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    isFound = await context.TestAppointments
                       .Where(ta => ta.LocalDrivingLicenseApplicationID == LDLapplicationID &&
                                    ta.TestTypeID == TestTypeID &&
                                    ta.IsLocked == false)
                       .AnyAsync();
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

        public static async Task<int> AddNewAppointment(int TestTypeID, int LDLApplicationID, DateTime AppDate,
           decimal PaidFees, int CreatedByUserID, bool isLocked, int RetakeTestApplicationID)
        {
            int appID = -1;
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var appointment = new TestAppointment()
                    {
                        TestTypeID = TestTypeID,
                        LocalDrivingLicenseApplicationID = LDLApplicationID,
                        AppointmentDate = AppDate,
                        PaidFees = PaidFees,
                        CreatedByUserID = CreatedByUserID,
                        IsLocked = isLocked,
                        RetakeTestApplicationID = RetakeTestApplicationID
                    };

                    context.Add(appointment);

                    await context.SaveChangesAsync();

                    appID = appointment.TestAppointmentID;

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
            return appID;
        }

        public static async Task<bool> UpdateAppointment(int AppID, DateTime AppDate, bool isLocked)
        {
            int affectedRows = 0;

            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var appointment = context.TestAppointments
                        .Find(AppID);

                    appointment.AppointmentDate = AppDate;
                    appointment.IsLocked = isLocked;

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

        public static async Task<int> GetNumberOfTrials(int LDLApplicationID, int TestTypeID)
        {
            int trials = 0;
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    trials = await context.TestAppointments
                        .Where(ta => ta.LocalDrivingLicenseApplicationID == LDLApplicationID &&
                                     ta.TestTypeID == TestTypeID &&
                                     ta.IsLocked == true)
                        .CountAsync();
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

            return trials;
        }

        // Tests
        public static async Task<bool> isTestPassed(int LDLApplicationID, int TestTypeID)
        {
            bool isPassed = false;
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                     isPassed = await context.Tests
                        .Where(t => t.TestResult == true)
                        .Select(t => t.TestAppointment)
                        .Where(ta => ta.TestTypeID == TestTypeID)
                        .Select(ta => ta.LocalDrivingLicenseApplication)
                        .Where(ldl => ldl.LocalDrivingLicenseApplicationID == LDLApplicationID)
                        .AnyAsync();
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
            return isPassed;
        }

        public static async Task<int> AddNewTest(int AppointmentID, bool TestResult, string Notes, int CreatedByUserID)
        {
            int testID = -1;
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var test = new Test()
                    {
                        TestAppointmentID = AppointmentID,
                        TestResult = TestResult,
                        Notes = Notes,
                        CreatedByUserID = CreatedByUserID
                    };

                    context.Add(test);

                    context.SaveChanges();// Must stay Synchronous to avoid writtenTest to race it to save

                    testID = test.TestID;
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

            return testID;
        }

        // Written Tests
        public static int? AddNewWrittenTest(int TestID, int Score)
        {
            int? writtenTestID = null;
            try
            {
                using (var context = new AppDbContext(Settings.options))
                {
                    var writtenTest = new WrittenTest
                    {
                        TestID = TestID,
                        Score = (short)Score
                    };

                    context.Add(writtenTest);

                    context.SaveChanges();

                    writtenTestID = writtenTest.TestScoreID;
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

            return writtenTestID;
        }

    }
}
