using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TedSolutionBOL
{
    public class TSPOS_Orders
    {
        public long OrderID { get; set; }
        public DateTime OrderDateTime { get; set; }
        public long StoreStationID { get; set; }
        public long TableSetID { get; set; }
        public long CustomerID { get; set; }
        public long OrderStatusID { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalTaxAmount { get; set; }
        public decimal TotalOrderAmount { get; set; }
        public decimal TotalDiscountAmount { get; set; }
        public decimal TotalPromoAmount { get; set; }
        public decimal TotalNetAmount { get; set; }
        public decimal AmountTender { get; set; }
        public decimal Change { get; set; }
        public int IsVoided { get; set; }
        public int IsRefund { get; set; }
        public int IsDeleted { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}
