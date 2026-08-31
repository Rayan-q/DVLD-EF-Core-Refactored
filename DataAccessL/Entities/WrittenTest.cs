using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessL.Models
{
    public class WrittenTest
    {
        public int TestScoreID { get; set; }
        public int TestID { get; set; }
        public short Score { get; set; }

        // Navigation properties
        public Test Test { get; set; } = null!;
    }
}
