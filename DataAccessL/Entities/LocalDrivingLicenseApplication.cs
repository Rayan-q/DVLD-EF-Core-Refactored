using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessL.Models
{
    public class LocalDrivingLicenseApplication
    {
        public int LocalDrivingLicenseApplicationID { get; set; }
        public int ApplicationID { get; set; }
        public int LicenseClassID { get; set; }

        // Navigation properties
        public Application Application { get; set; } = null!;
        public LicenseClass LicenseClass { get; set; } = null!;
        public ICollection<TestAppointment>? TestAppointments { get; set; }
        = new List<TestAppointment>();

    }
}
