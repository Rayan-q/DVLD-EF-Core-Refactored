using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessL.Models
{
    public class License
    {
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicenseClass {  get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string? Notes { get; set; }
        public decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public byte IssueReason { get; set; } 
        public int CreatedByUserID { get; set;}
        

        // Navigation properties
        public Application Application { get; set; } = null!;
        public Driver Driver { get; set; } = null!; 
        public User CreatedByUser { get; set; } = null!;
        public LicenseClass licenseClass { get; set; } = null!;

        public InternationalLicense? InternatoinalLicense { get; set; }

    }
}
