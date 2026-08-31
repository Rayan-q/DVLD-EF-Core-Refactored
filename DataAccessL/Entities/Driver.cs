using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessL.Models
{
    public class Driver
    {
        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation properties
        public Person Person { get; set; } = null!;
        public User CreatedByUser { get; set; } = null!;
        public ICollection<License> Licenses { get; set; }
        = new List<License>();
        public ICollection<InternationalLicense> InternatoinalLicenses { get; set; }
        = new List<InternationalLicense>();
    }
}
