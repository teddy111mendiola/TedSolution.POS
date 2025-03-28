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
    public class TaxTypes_BLL
    {
        TaxTypes taxTypes;
        BOLHelper BOLHelper;

        public DataTable GetTaxTypeByID(TSPOS_TaxTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                taxTypes = new TaxTypes();
                dtReturn = taxTypes.GetTaxTypeByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - TaxTypes_BLL.GetTaxTypeByID");
            }

            return dtReturn;
        }

        public DataTable GetAllTaxTypes(TSPOS_TaxTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                taxTypes = new TaxTypes();
                dtReturn = taxTypes.GetAllTaxTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - TaxTypes_BLL.GetAllTaxTypes");
            }

            return dtReturn;
        }

        public long InsertTaxTypes(TSPOS_TaxTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                taxTypes = new TaxTypes();
                ReturnValue = taxTypes.InsertTaxTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - TaxTypes_BLL.InsertTaxTypes");
            }
            return ReturnValue;
        }

        public long UpdateTaxTypes(TSPOS_TaxTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                taxTypes = new TaxTypes();
                ReturnValue = taxTypes.UpdateTaxTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - TaxTypes_BLL.UpdateTaxTypes");
            }
            return ReturnValue;
        }
    }
}
