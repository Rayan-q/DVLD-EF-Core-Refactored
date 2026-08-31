using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessL.Models
{
    public class DetainedLicense
    {
        public int DetainID { get; set;  }
        public int LicenseID { get; set; }
        public DateTime DetainDate { get; set; }
        public decimal FineFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsReleased { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int? ReleasedByUserID { get; set; }
        public int? ReleaseApplicationID { get; set; }

        // Navigation properties
        public License License { get; set; } = null!;
        public User CreatedByUser { get; set; } = null!;
        public User? ReleasedByUser { get; set; }
        public Application? ReleaseApplication { get; set; }
       

    }
}
