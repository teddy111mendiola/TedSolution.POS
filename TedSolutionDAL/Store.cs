using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class Store
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetStoreByID(TSPOS_Store obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [StoreID] ";
                sql += ",[StoreCode] ";
                sql += ",[StoreName] ";
                sql += ",[Address] ";
                sql += ",[ContactNumber] ";
                sql += ",[TaxNumber] ";
                sql += ",[StoreTypeID] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_Store] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND StoreID =" + obj.StoreID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Store.GetStoreByID");
            }

            return dtReturn;
        }

        public DataTable GetAllStore(TSPOS_Store obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [StoreID] ";
                sql += ",[StoreCode] ";
                sql += ",[StoreName] ";
                sql += ",[Address] ";
                sql += ",[ContactNumber] ";
                sql += ",[TaxNumber] ";
                sql += ",[StoreTypeID] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_Store] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Store.GetAllStore");
            }

            return dtReturn;
        }

        public long InsertStore(TSPOS_Store obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@StoreID", obj.StoreID);
                dictio.Add("@StoreCode", obj.StoreCode);
                dictio.Add("@StoreName", obj.StoreName);
                dictio.Add("@Address", obj.Address);
                dictio.Add("@ContactNumber", obj.ContactNumber);
                dictio.Add("@TaxNumber", obj.TaxNumber);
                dictio.Add("@StoreTypeID", obj.StoreTypeID);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_Store]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Store.InsertStore");
            }
            return ReturnValue;
        }

        public long UpdateStore(TSPOS_Store obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@StoreID", obj.StoreID);
                dictio.Add("@StoreCode", obj.StoreCode);
                dictio.Add("@StoreName", obj.StoreName);
                dictio.Add("@Address", obj.Address);
                dictio.Add("@ContactNumber", obj.ContactNumber);
                dictio.Add("@TaxNumber", obj.TaxNumber);
                dictio.Add("@StoreTypeID", obj.StoreTypeID);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_Store]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Store.UpdateStore");
            }
            return ReturnValue;
        }
    }
}
