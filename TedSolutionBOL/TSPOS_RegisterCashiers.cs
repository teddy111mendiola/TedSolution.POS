using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TedSolutionBOL
{
    public class TSPOS_RegisterCashiers
    {
        public long RegisterCashierID { get; set; }
        public DateTime DateTimeCashierIN { get; set; }
        public DateTime DateTimeCashierOUT { get; set; }
        public long UserID { get; set; }
        public long StoreStationID { get; set; }
        public decimal InitialCash { get; set; }
        public decimal TransactionCount { get; set; }
        public decimal TotalGrossAmount { get; set; }
        public decimal TotalTaxAmount { get; set; }
        public decimal TotalDiscountAmount { get; set; }
        public decimal TotalVoidAmount { get; set; }
        public decimal TotalRefundAmount { get; set; }
        public decimal TotalPromoAmount { get; set; }
        public decimal TotalNetAmount { get; set; }
        public decimal ActualCashAmount { get; set; }
        public decimal ShortAmount { get; set; }
        public decimal OverAmount { get; set; }
        public string Remarks { get; set; }
        public int RegisterCashierStatusID { get; set; }
        public int IsDeleted { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
    }
}
