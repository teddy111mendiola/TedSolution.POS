using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TedSolutionBOL
{
    public class TSPOS_ServiceCharges
    {
        public long ServiceChargeID { get; set; }
        public string ServiceChargeCode { get; set; }
        public string Description { get; set; }
        public long ServiceChargeTypeID { get; set; }
        public Decimal Rate { get; set; }
        public string Remarks { get; set; }
        public int IsActive { get; set; }
        public int IsDeleted { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}
