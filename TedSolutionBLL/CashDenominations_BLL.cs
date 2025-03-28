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
    public class CashDenominations_BLL
    {
        CashDenominations CashDenominations;
        BOLHelper BOLHelper;

        public DataTable GetCashDenominationByID(TSPOS_CashDenominations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                CashDenominations = new CashDenominations();
                dtReturn = CashDenominations.GetCashDenominationByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashDenominations_BLL.GetCashDenominationByID");
            }
            return dtReturn;
        }

        public DataTable GetAllCashDenominations(TSPOS_CashDenominations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                CashDenominations = new CashDenominations();
                dtReturn = CashDenominations.GetAllCashDenominations(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashDenominations_BLL.GetAllCashDenominations");
            }
            return dtReturn;
        }

        public long InsertCashDenominations(TSPOS_CashDenominations obj)
        {
            long ReturnValue = 0;
            try
            {
                CashDenominations = new CashDenominations();
                ReturnValue = CashDenominations.InsertCashDenominations(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashDenominations_BLL.InsertCashDenominations");
            }
            return ReturnValue;
        }

        public long UpdateCashDenominations(TSPOS_CashDenominations obj)
        {
            long ReturnValue = 0;
            try
            {
                CashDenominations = new CashDenominations();
                ReturnValue = CashDenominations.UpdateCashDenominations(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashDenominations_BLL.UpdateCashDenominations");
            }
            return ReturnValue;
        }
    }
}
