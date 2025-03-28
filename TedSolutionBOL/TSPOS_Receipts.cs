using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TedSolutionBOL
{
    public class TSPOS_Receipts
    {
        public long ReceiptID { get; set; }
        public string ReceiptCode { get; set; }
        public string ReceiptLogo { get; set; }
        public string ReceiptFontType { get; set; }
        public string ReceiptHeader { get; set; }
        public string ReceiptHeaderFontSize { get; set; }
        public string ReceiptBodyFontSize { get; set; }
        public string ReceiptFooter { get; set; }
        public string ReceiptFooterFontSize { get; set; }
        public long ReceiptTypeID { get; set; }
        public long PromoID { get; set; }
        public long AdvertisementID { get; set; }
        public string Remarks { get; set; }
        public int IsActive { get; set; }
        public int IsDeleted { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}
