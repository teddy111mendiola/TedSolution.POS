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
    public class CashierOUTDenominations_BLL
    {
        CashierOUTDenominations CashierOUTDenominations;
        BOLHelper BOLHelper;

        public DataTable GetCashierOUTDenominationByID(TSPOS_CashierOUTDenominations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                CashierOUTDenominations = new CashierOUTDenominations();
                dtReturn = CashierOUTDenominations.GetCashierOUTDenominationByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashierOUTDenominations_BLL.GetCashierOUTDenominationByID");
            }
            return dtReturn;
        }

        public DataTable GetAllCashierOUTDenominations(TSPOS_CashierOUTDenominations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                CashierOUTDenominations = new CashierOUTDenominations();
                dtReturn = CashierOUTDenominations.GetAllCashierOUTDenominations(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashierOUTDenominations_BLL.GetAllCashierOUTDenominations");
            }
            return dtReturn;
        }

        public long InsertCashierOUTDenominations(TSPOS_CashierOUTDenominations obj)
        {
            long ReturnValue = 0;
            try
            {
                CashierOUTDenominations = new CashierOUTDenominations();
                ReturnValue = CashierOUTDenominations.InsertCashierOUTDenominations(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashierOUTDenominations_BLL.InsertCashierOUTDenominations");
            }
            return ReturnValue;
        }

        public long UpdateCashierOUTDenominations(TSPOS_CashierOUTDenominations obj)
        {
            long ReturnValue = 0;
            try
            {
                CashierOUTDenominations = new CashierOUTDenominations();
                ReturnValue = CashierOUTDenominations.UpdateCashierOUTDenominations(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashierOUTDenominations_BLL.UpdateCashierOUTDenominations");
            }
            return ReturnValue;
        }
    }
}
