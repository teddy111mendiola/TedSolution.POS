using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionDAL;
using TedSolutionBOL;
using System.Data;
namespace TedSolutionBLL
{
    public class Receipts_BLL
    {
        Receipts Receipts;
        BOLHelper BOLHelper;

        public DataTable GetReceiptByID(TSPOS_Receipts obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Receipts = new Receipts();
                dtReturn = Receipts.GetReceiptByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Receipts_BLL.GetReceiptByID");
            }
            return dtReturn;
        }
        public DataTable GetAllReceipts(TSPOS_Receipts obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Receipts = new Receipts();
                dtReturn = Receipts.GetAllReceipts(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Receipts_BLL.GetAllReceipts");
            }
            return dtReturn;
        }

        public long InsertReceipts(TSPOS_Receipts obj)
        {
            long ReturnValue = 0;
            try
            {
                Receipts = new Receipts();
                ReturnValue = Receipts.InsertReceipts(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Receipts_BLL.InsertReceipts");
            }
            return ReturnValue;
        }

        public long UpdateReceipts(TSPOS_Receipts obj)
        {
            long ReturnValue = 0;
            try
            {
                Receipts = new Receipts();
                ReturnValue = Receipts.UpdateReceipts(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Receipts_BLL.UpdateReceipts");
            }
            return ReturnValue;
        }
    }
}
