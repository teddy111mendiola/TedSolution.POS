using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class StoreTypes
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetStoreTypeByID(TSPOS_StoreTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [StoreTypeID] ";
                sql += ",[StoreTypeCode] ";
                sql += ",[Description] ";
                sql += ",[StartTime] ";
                sql += ",[EndTime] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_StoreTypes] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND StoreTypeID =" + obj.StoreTypeID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - StoreTypes.GetStoreTypeByID");
            }

            return dtReturn;
        }

        public DataTable GetAllStoreTypes(TSPOS_StoreTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [StoreTypeID] ";
                sql += ",[StoreTypeCode] ";
                sql += ",[Description] ";
                sql += ",[StartTime] ";
                sql += ",[EndTime] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_StoreTypes] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - StoreTypes.GetAllStoreTypes");
            }

            return dtReturn;
        }

        public long InsertStoreTypes(TSPOS_StoreTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();


                dictio.Add("@StoreTypeID", obj.StoreTypeID);
                dictio.Add("@StoreTypeCode", obj.StoreTypeCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@StartTime", obj.StartTime);
                dictio.Add("@EndTime", obj.EndTime);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_StoreTypes]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - StoreTypes.InsertStoreTypes");
            }
            return ReturnValue;
        }

        public long UpdateStoreTypes(TSPOS_StoreTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();


                dictio.Add("@StoreTypeID", obj.StoreTypeID);
                dictio.Add("@StoreTypeCode", obj.StoreTypeCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@StartTime", obj.StartTime);
                dictio.Add("@EndTime", obj.EndTime);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_StoreTypes]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - StoreTypes.UpdateStoreTypes");
            }
            return ReturnValue;
        }
    }
}
