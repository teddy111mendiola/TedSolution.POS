using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class Advertisements
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetAdvertisementByID(TSPOS_Advertisements obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                 sql = "SELECT TOP 500 [AdvertisementID] ";
                 sql += ",[AdvertisementCode] ";
                 sql += ",[Description] ";
                 sql += ",[DateFrom] ";
                 sql += ",[DateTo] ";
                 sql += ",[Remarks] ";
                 sql += ",[IsActive] ";
                 sql += ",[IsDeleted] ";
                 sql += ",[CreatedBy] ";
                 sql += ",[CreatedOn] ";
                 sql += ",[ModifiedBy] ";
                 sql += ",[ModifiedOn] ";
                 sql += "FROM [dbo].[TSPOS_Advertisements] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND AdvertisementID =" + obj.AdvertisementID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Advertisements.GetAdvertisementByID");
            }

            return dtReturn;
        }

        public DataTable GetAllAdvertisements(TSPOS_Advertisements obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [AdvertisementID] ";
                sql += ",[AdvertisementCode] ";
                sql += ",[Description] ";
                sql += ",[DateFrom] ";
                sql += ",[DateTo] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_Advertisements] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Advertisements.GetAllAdvertisements");
            }

            return dtReturn;
        }

        public long InsertAdvertisements(TSPOS_Advertisements obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@AdvertisementID", obj.AdvertisementID);
                dictio.Add("@AdvertisementCode", obj.AdvertisementCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@DateFrom", obj.DateFrom);
                dictio.Add("@DateTo", obj.DateTo);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_Advertisements]", dictio);

            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Advertisements.InsertAdvertisements");
            }
            return ReturnValue;
        }

        public long UpdateAdvertisements(TSPOS_Advertisements obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@AdvertisementID", obj.AdvertisementID);
                dictio.Add("@AdvertisementCode", obj.AdvertisementCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@DateFrom", obj.DateFrom);
                dictio.Add("@DateTo", obj.DateTo);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_Advertisements]", dictio);

            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Advertisements.UpdateAdvertisements");
            }
            return ReturnValue;
        }

    }
}
