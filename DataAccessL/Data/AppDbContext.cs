using DataAccessL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessL.Data
{
    public class AppDbContext : DbContext
    {
        // Consturctor recieves options form initiation
        // and passes them to base DbContext
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        { 
        }

        // DbSet Properties
        // Each DbSet<T> repreasents a table in the database
        public virtual DbSet<Application> Applications { get; set; }
        public virtual DbSet<ApplicationType> ApplicationTypes { get; set; }
        public virtual DbSet<Country> Countries { get; set; }
        public virtual DbSet<DetainedLicense> DetainedLicenses { get; set; }
        public virtual DbSet<Driver> Drivers { get; set; }
        public virtual DbSet<InternationalLicense> InternationalLicenses { get; set; }
        public virtual DbSet<License> Licenses { get; set; }
        public virtual DbSet<LicenseClass> LicenseClasses { get; set; }
        public virtual DbSet<LocalDrivingLicenseApplication> LocalDrivingLicenseApplications { get; set; }
        public virtual DbSet<Person> People { get; set; }
        public virtual DbSet<Test> Tests { get; set; }
        public virtual DbSet<TestAppointment> TestAppointments { get; set; }
        public virtual DbSet<TestType> TestTypes { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<WrittenTest> WrittenTests { get; set; }


        // Configure
        // - Keys
        // - Relationships
        // - Indexes
        // - Column Types
        // - Default Values
        // - Max lengths

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Application>(entity =>
            {
                entity.Property(a => a.ApplicationDate)
                .HasColumnType("datetime");

                entity.Property(a => a.ApplicationStatus)
                .HasDefaultValue(1);

                entity.Property(a => a.LastStatusDate)
                .HasColumnType("datetime");

                entity.Property(a => a.PaidFees)
                .HasColumnType("smallmoney");

                // Configure Relationships

                entity.HasOne(a => a.Person)
                .WithOne()
                .HasForeignKey<Application>(a => a.ApplicantPersonID);

                entity.HasOne(a => a.ApplicationType)
                .WithOne()
                .HasForeignKey<Application>(a => a.ApplicationTypeID);

                entity.HasOne(a => a.CreatedByUser)
                .WithOne()
                .HasForeignKey<Application>(a => a.CreatedByUserID);


            });

            modelBuilder.Entity<ApplicationType>(entity =>
            {
                entity.Property(t => t.ApplicationTypeTitle)
                .HasMaxLength(150);

                entity.Property(t => t.ApplicationFees)
                .HasDefaultValue(0)
                .HasColumnType("smallmoney");
            });

            modelBuilder.Entity<Country>(entity =>
            {
                entity.Property(c => c.CountryName)
                .HasMaxLength(50);
            });

            modelBuilder.Entity<DetainedLicense>(entity =>
            {
                entity.HasKey(d => d.DetainID);

                entity.Property(d => d.DetainDate)
                .HasColumnType("smalldatetime");

                entity.Property(d => d.FineFees)
                .HasColumnType("smallmoney");

                entity.Property(d => d.IsReleased)
                .HasDefaultValue(0);

                entity.Property(d => d.ReleaseDate)
                .HasColumnType("smalldatetime");

                // Relationships

                entity.HasOne(d => d.ReleaseApplication)
                .WithOne()
                .HasForeignKey<DetainedLicense>(d => d.ReleaseApplicationID);

                entity.HasOne(d => d.License)
                .WithOne()
                .HasForeignKey<DetainedLicense>(d => d.LicenseID);

                entity.HasOne(d => d.CreatedByUser)
                .WithOne()
                .HasForeignKey<DetainedLicense>(d => d.CreatedByUserID);
            });

            modelBuilder.Entity<Driver>(entity =>
            {
                entity.Property(d => d.CreatedDate)
                .HasColumnType("smalldatetime");

                // Relationships
                entity.HasOne(d => d.Person)
                .WithOne()
                .HasForeignKey<Driver>(d => d.PersonID);

                entity.HasOne(d => d.CreatedByUser)
                .WithOne()
                .HasForeignKey<Driver>(d => d.CreatedByUserID);

                entity.HasMany(d => d.Licenses)
                .WithOne(l => l.Driver)
                .HasForeignKey(l => l.DriverID);

                entity.HasMany(d => d.InternatoinalLicenses)
                .WithOne(l => l.Driver)
                .HasForeignKey(l => l.DriverID);
            });

            modelBuilder.Entity<InternationalLicense>(entity =>
            {
                entity.Property(i => i.IssueDate)
                .HasColumnType("smalldatetime");

                entity.Property(i => i.ExpirationDate)
                .HasColumnType("smalldatetime");

                // Relationships
                entity.HasOne(i => i.Application)
                .WithOne()
                .HasForeignKey<InternationalLicense>(i => i.ApplicationID);

                entity.HasOne(i => i.LocalLicense)
                .WithOne(l => l.InternatoinalLicense)
                .HasForeignKey<InternationalLicense>(i => i.IssuedUsingLocalLicenseID);

                entity.HasOne(i => i.CreatedByUser)
                .WithOne()
                .HasForeignKey<InternationalLicense>(i => i.CreatedByUserID);

            });

            modelBuilder.Entity<License>(entity =>
            {
                entity.Property(l => l.IssueDate)
                .HasColumnType("datetime");

                entity.Property(l => l.ExpirationDate)
                .HasColumnType("datetime");

                entity.Property(l => l.Notes)
                .HasMaxLength(500);

                entity.Property(l => l.PaidFees)
                .HasColumnType("smallmoney");

                entity.Property(l => l.IsActive)
                .HasDefaultValue(1);

                entity.Property(l => l.IssueReason)
                .HasDefaultValue(1);

                // Relatoinships
                entity.HasOne(l => l.Application)
                .WithOne()
                .HasForeignKey<License>(l => l.ApplicationID);


                entity.HasOne(l => l.licenseClass)
                .WithOne()
                .HasForeignKey<License>(l => l.LicenseClass);

                entity.HasOne(l => l.CreatedByUser)
                .WithOne()
                .HasForeignKey<License>(l => l.CreatedByUserID);

            });

            modelBuilder.Entity<LicenseClass>(entity =>
            {
                entity.Property(c => c.ClassName)
                .HasMaxLength(50);

                entity.Property(c => c.ClassDescription)
                .HasMaxLength(500);

                entity.Property(c => c.ClassFees)
                .HasColumnType("smallmoney");

                entity.Property(c => c.MinimumAllowedAge)
                .HasDefaultValue(18);

                entity.Property(c => c.DefaultValidityLength)
                .HasDefaultValue(1);

                entity.Property(c => c.ClassFees)
                .HasDefaultValue(0);

                // Relationships: only one with license model (already specified there)

            });

            modelBuilder.Entity<LocalDrivingLicenseApplication>(entity =>
            {
                entity.HasMany(la => la.TestAppointments)
                .WithOne(ta => ta.LocalDrivingLicenseApplication)
                .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(la => la.Application)
                .WithOne()
                .HasForeignKey<LocalDrivingLicenseApplication>(la => la.ApplicationID)
                .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(la => la.LicenseClass)
                .WithOne()
                .HasForeignKey<LocalDrivingLicenseApplication>(la => la.LicenseClassID)
                .OnDelete(DeleteBehavior.Cascade);

            });

            modelBuilder.Entity<Person>(entity =>
            {
                entity.Property(p => p.NationalNo)
                .HasMaxLength(20);

                entity.Property(p => p.FirstName)
               .HasMaxLength(20);

                entity.Property(p => p.SecondName)
               .HasMaxLength(20);

                entity.Property(p => p.ThirdName)
               .HasMaxLength(20);

                entity.Property(p => p.LastName)
               .HasMaxLength(20);

                entity.Property(p => p.DateOfBirth)
               .HasColumnType("datetime");

                entity.Property(p => p.Address)
               .HasMaxLength(500);

                entity.Property(p => p.Phone)
               .HasMaxLength(20);

                entity.Property(p => p.Email)
               .HasMaxLength(50);

                entity.Property(p => p.ImagePath)
               .HasMaxLength(250);

                entity.Property(p => p.Gendor)
                .HasDefaultValue(0);

                // Relationships

                entity.HasOne(p => p.Country)
                .WithOne()
                .HasForeignKey<Person>(p => p.NationalityCountryID);
            });

            modelBuilder.Entity<TestAppointment>(entity =>
            {
                entity.Property(ta => ta.AppointmentDate)
                .HasColumnType("smalldatetime");

                entity.Property(ta => ta.PaidFees)
                .HasColumnType("smallmoney");

                entity.Property(ta => ta.IsLocked)
                .HasDefaultValue(0);

                //// Relationships

                //entity.HasOne(ta => ta.LocalDrivingLicenseApplication)
                //.WithMany(ldl => ldl.TestAppointments)
                //.HasForeignKey(ta => ta.LocalDrivingLicenseApplicationID);

                entity.HasOne(ta => ta.TestType)
                .WithOne()
                .HasForeignKey<TestAppointment>(ta => ta.TestTypeID);

                entity.HasOne(ta => ta.CreatedByUser)
                .WithOne()
                .HasForeignKey<TestAppointment>(ta => ta.CreatedByUserID);

            });

            modelBuilder.Entity<Test>(entity =>
            {
                entity.Property(t => t.Notes)
                .HasMaxLength(500);

                // Relationships

                entity.HasOne(t => t.TestAppointment)
                .WithOne(ta => ta.Test)
                .HasForeignKey<Test>(t => t.TestAppointmentID);

                entity.HasOne(t => t.CreatedByUser)
                .WithOne()
                .HasForeignKey<Test>(t => t.CreatedByUserID);
            });

            modelBuilder.Entity<TestType>(entity =>
            {
                entity.Property(tt => tt.TestTypeTitle)
                .HasMaxLength(100);

                entity.Property(tt => tt.TestTypeDescription)
                .HasMaxLength(500);

                // Has no foreign relationships
            });

            modelBuilder.Entity<WrittenTest>(entity =>
            {
                // Configure Primary key because class name does not match key name
                entity.HasKey(wt => wt.TestScoreID);
                // Relationships
                entity.HasOne(wt => wt.Test)
                .WithOne()
                .HasForeignKey<WrittenTest>(wt => wt.TestID);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.UserName)
                .HasMaxLength(20);

                entity.Property(u => u.Password)
                .HasMaxLength(100);

                // Relationships
                entity.HasOne(u => u.Person)
                .WithOne(p => p.User)
                .HasForeignKey<User>(u => u.PersonID);

            });

        }
    }
}
 