using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TedSolutionBOL
{
    public class TSPOS_Customers
    {
        public long CustomerID { get; set; }
        public string CustomerCode { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public long CustomerTypeID { get; set; }
        public DateTime Birthday { get; set; }
        public string Address { get; set; }
        public string ContactNumber { get; set; }
        public string Remarks { get; set; }
        public int IsActive { get; set; }
        public int IsDeleted { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}
