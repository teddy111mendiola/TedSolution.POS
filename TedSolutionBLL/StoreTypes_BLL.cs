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
    public class StoreTypes_BLL
    {
        StoreTypes StoreTypes;
        BOLHelper BOLHelper;

        public DataTable GetStoreTypeByID(TSPOS_StoreTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                StoreTypes = new StoreTypes();
                dtReturn = StoreTypes.GetStoreTypeByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - StoreTypes_BLL.GetStoreTypeByID");
            }

            return dtReturn;
        }

        public DataTable GetAllStoreTypes(TSPOS_StoreTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                StoreTypes = new StoreTypes();
                dtReturn = StoreTypes.GetAllStoreTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - StoreTypes_BLL.GetAllStoreTypes");
            }
            return dtReturn;
        }

        public long InsertStoreTypes(TSPOS_StoreTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                StoreTypes = new StoreTypes();
                ReturnValue = StoreTypes.InsertStoreTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - StoreTypes_BLL.InsertStoreTypes");
            }
            return ReturnValue;
        }

        public long UpdateStoreTypes(TSPOS_StoreTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                StoreTypes = new StoreTypes();
                ReturnValue = StoreTypes.UpdateStoreTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - StoreTypes_BLL.UpdateStoreTypes");
            }
            return ReturnValue;
        }
    }
}
