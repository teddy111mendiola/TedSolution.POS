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
    public class CashDenominationTypes_BLL
    {
        CashDenominationTypes CashDenominationTypes;
        BOLHelper BOLHelper;

        public DataTable GetCashDenominationTypeByID(TSPOS_CashDenominationTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                CashDenominationTypes = new CashDenominationTypes();
                dtReturn = CashDenominationTypes.GetCashDenominationTypeByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashDenominationTypes_BLL.GetCashDenominationTypeByID");
            }
            return dtReturn;
        }

        public DataTable GetAllCashDenominationTypes(TSPOS_CashDenominationTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                CashDenominationTypes = new CashDenominationTypes();
                dtReturn = CashDenominationTypes.GetAllCashDenominationTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashDenominationTypes_BLL.GetAllCashDenominationTypes");
            }
            return dtReturn;
        }

        public long InsertCashDenominationTypes(TSPOS_CashDenominationTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                CashDenominationTypes = new CashDenominationTypes();
                ReturnValue = CashDenominationTypes.InsertCashDenominationTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashDenominationTypes_BLL.InsertCashDenominationTypes");
            }
            return ReturnValue;
        }

        public long UpdateCashDenominationTypes(TSPOS_CashDenominationTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                CashDenominationTypes = new CashDenominationTypes();
                ReturnValue = CashDenominationTypes.UpdateCashDenominationTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CashDenominationTypes_BLL.UpdateCashDenominationTypes");
            }
            return ReturnValue;
        }
    }
}
