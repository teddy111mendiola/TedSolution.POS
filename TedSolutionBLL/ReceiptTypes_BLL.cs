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
    public class ReceiptTypes_BLL
    {
        ReceiptTypes ReceiptTypes;
        BOLHelper BOLHelper;

        public DataTable GetReceiptTypeByID(TSPOS_ReceiptTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                ReceiptTypes = new ReceiptTypes();
                dtReturn = ReceiptTypes.GetReceiptTypeByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - ReceiptTypes_BLL.GetReceiptTypeByID");
            }
            return dtReturn;
        }
        public DataTable GetAllReceiptTypes(TSPOS_ReceiptTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                ReceiptTypes = new ReceiptTypes();
                dtReturn = ReceiptTypes.GetAllReceiptTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - ReceiptTypes_BLL.GetAllReceiptTypes");
            }
            return dtReturn;
        }

        public long InsertReceiptTypes(TSPOS_ReceiptTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                ReceiptTypes = new ReceiptTypes();
                ReturnValue = ReceiptTypes.InsertReceiptTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - ReceiptTypes_BLL.InsertReceiptTypes");
            }
            return ReturnValue;
        }

        public long UpdateReceiptTypes(TSPOS_ReceiptTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                ReceiptTypes = new ReceiptTypes();
                ReturnValue = ReceiptTypes.UpdateReceiptTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - ReceiptTypes_BLL.UpdateReceiptTypes");
            }
            return ReturnValue;
        }

    }
}
