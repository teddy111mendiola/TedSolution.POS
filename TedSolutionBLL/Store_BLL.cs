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
    public class Store_BLL
    {
        Store Store;
        BOLHelper BOLHelper;

        public DataTable GetStoreByID(TSPOS_Store obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Store = new Store();
                dtReturn = Store.GetStoreByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Store_BLL.GetStoreByID");
            }

            return dtReturn;
        }

        public DataTable GetAllStore(TSPOS_Store obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Store = new Store();
                dtReturn = Store.GetAllStore(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Store_BLL.GetAllStore");
            }
            return dtReturn;
        }

        public long InsertStore(TSPOS_Store obj)
        {
            long ReturnValue = 0;
            try
            {
                Store = new Store();
                ReturnValue = Store.InsertStore(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Store_BLL.InsertStore");
            }
            return ReturnValue;
        }

        public long UpdateStore(TSPOS_Store obj)
        {
            long ReturnValue = 0;
            try
            {
                Store = new Store();
                ReturnValue = Store.UpdateStore(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Store_BLL.UpdateStore");
            }
            return ReturnValue;
        }
    }
}
