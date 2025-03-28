using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TedSolutionBOL
{
    public class TSPOS_OrderVoids
    {
        public long OrderVoidID { get; set; }
        public DateTime OrderVoidDateTime { get; set; }
        public long OrderDetailID { get; set; }
        public Decimal TotalVoidAmount { get; set; }
        public string Remarks { get; set; }
        public int IsDeleted { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}
