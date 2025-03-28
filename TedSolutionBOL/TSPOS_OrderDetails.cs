using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TedSolutionBOL
{
    public class TSPOS_OrderDetails
    {
        public long OrderDetailID { get; set; }
        public DateTime OrderDetailDateTime { get; set; }
        public long OrderID { get; set; }
        public long OrderTypeID { get; set; }
        public long MenuCategoryID { get; set; }
        public long MenuItemID { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalPrice { get; set; }
        public long DiscountID { get; set; }
        public decimal DiscountAmount { get; set; }
        public long PromoID { get; set; }
        public decimal PromoAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public int IsVoided { get; set; }
        public int IsDeleted { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}
