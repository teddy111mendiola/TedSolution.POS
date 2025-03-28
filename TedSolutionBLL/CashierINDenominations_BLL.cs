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
    public class CashierINDenominations_BLL
    {
        CashierINDenominations CashierINDenominations;
        BOLHelper BOLHelper;

        public DataTable GetCashierINDenominationByRegisterCashierID(TSPOS_CashierINDenominations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                CashierINDenominations = new CashierINDenominations();
                dtReturn = CashierINDenominations.GetCashierINDenominationByRegisterCashierID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashierINDenominations_BLL.GetCashierINDenominationByRegisterCashierID");
            }
            return dtReturn;
        }

        public DataTable GetCashierINDenominationByID(TSPOS_CashierINDenominations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                CashierINDenominations = new CashierINDenominations();
                dtReturn = CashierINDenominations.GetCashierINDenominationByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashierINDenominations_BLL.GetCashierINDenominationByID");
            }
            return dtReturn;
        }

        public DataTable GetAllCashierINDenominations(TSPOS_CashierINDenominations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                CashierINDenominations = new CashierINDenominations();
                dtReturn = CashierINDenominations.GetAllCashierINDenominations(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashierINDenominations_BLL.GetAllCashierINDenominations");
            }
            return dtReturn;
        }

        public long InsertCashierINDenominations(TSPOS_CashierINDenominations obj)
        {
            long ReturnValue = 0;
            try
            {
                CashierINDenominations = new CashierINDenominations();
                ReturnValue = CashierINDenominations.InsertCashierINDenominations(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashierINDenominations_BLL.InsertCashierINDenominations");
            }
            return ReturnValue;
        }

        public long UpdateCashierINDenominations(TSPOS_CashierINDenominations obj)
        {
            long ReturnValue = 0;
            try
            {
                CashierINDenominations = new CashierINDenominations();
                ReturnValue = CashierINDenominations.UpdateCashierINDenominations(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashierINDenominations_BLL.UpdateCashierINDenominations");
            }
            return ReturnValue;
        }
    }
}
