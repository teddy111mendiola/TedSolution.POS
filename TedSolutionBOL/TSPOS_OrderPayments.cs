using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TedSolutionBOL
{
    public class TSPOS_OrderPayments
    {
        public long OrderPaymentID { get; set; }
        public DateTime OrderPaymentDateTime { get; set; }
        public long OrderID { get; set; }
        public long PaymentTypeID { get; set; }
        public decimal PaymentAmount { get; set; }
        public string Remarks { get; set; }
        public int IsRefund { get; set; }
        public int IsDeleted { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}
