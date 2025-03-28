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
    public class Taxes_BLL
    {
        Taxes taxes;
        BOLHelper BOLHelper;

        public DataTable GetTaxTypeByID(TSPOS_Taxes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                taxes = new Taxes();
                dtReturn = taxes.GetTaxesByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Taxes_BLL.GetTaxesByID");
            }

            return dtReturn;
        }

        public DataTable GetAllTaxes(TSPOS_Taxes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                taxes = new Taxes();
                dtReturn = taxes.GetAllTaxes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Taxes_BLL.GetAllTaxes");
            }


            return dtReturn;
        }

        public long InsertTaxes(TSPOS_Taxes obj)
        {
            long ReturnValue = 0;
            try
            {
                taxes = new Taxes();
                ReturnValue = taxes.InsertTaxes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Taxes_BLL.InsertTaxes");
            }
            return ReturnValue;
        }

        public long UpdateTaxes(TSPOS_Taxes obj)
        {
            long ReturnValue = 0;
            try
            {
                taxes = new Taxes();
                ReturnValue = taxes.UpdateTaxes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Taxes_BLL.UpdateTaxes");
            }
            return ReturnValue;
        }
    }
}
