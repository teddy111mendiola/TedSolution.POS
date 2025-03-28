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
    public class TableSetTypes_BLL
    {
        TableSetTypes TableSetTypes;
        BOLHelper BOLHelper;

        public DataTable GetTableSetTypeByID(TSPOS_TableSetTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                TableSetTypes = new TableSetTypes();
                dtReturn = TableSetTypes.GetTableSetTypeByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - TableSetTypes_BLL.GetTableSetTypeByID");
            }

            return dtReturn;
        }

        public DataTable GetAllTableSetTypes(TSPOS_TableSetTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                TableSetTypes = new TableSetTypes();
                dtReturn = TableSetTypes.GetAllTableSetTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - TableSetTypes_BLL.GetAllTableSetTypes");
            }


            return dtReturn;
        }

        public long InsertTableSetTypes(TSPOS_TableSetTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                TableSetTypes = new TableSetTypes();
                ReturnValue = TableSetTypes.InsertTableSetTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - TableSetTypes_BLL.InsertTableSetTypes");
            }
            return ReturnValue;
        }

        public long UpdateTableSetTypes(TSPOS_TableSetTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                TableSetTypes = new TableSetTypes();
                ReturnValue = TableSetTypes.UpdateTableSetTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - TableSetTypes_BLL.UpdateTableSetTypes");
            }
            return ReturnValue;
        }

    }
}
