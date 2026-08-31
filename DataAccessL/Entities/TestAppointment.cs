using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessL.Models
{
    public class TestAppointment
    {
        public int TestAppointmentID { get; set; }
        public int TestTypeID { get; set; }
        public int LocalDrivingLicenseApplicationID { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsLocked { get; set; }
        public int? RetakeTestApplicationID { get; set; }

        // Navigation properties
        public User CreatedByUser { get; set; } = null!;
        public LocalDrivingLicenseApplication LocalDrivingLicenseApplication { get; set; } = null!;
        public Test? Test { get; set; }
        public TestType TestType { get; set; } = null!;

    }
}
