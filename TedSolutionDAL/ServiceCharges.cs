using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class ServiceCharges
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetServiceChargeByID(TSPOS_ServiceCharges obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [ServiceChargeID] ";
                sql += ",[ServiceChargeCode] ";
                sql += ",[Description] ";
                sql += ",[ServiceChargeTypeID] ";
                sql += ",[Rate] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_ServiceCharges] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND ServiceChargeID =" + obj.ServiceChargeID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - ServiceCharges.GetServiceChargeByID");
            }

            return dtReturn;
        }

        public DataTable GetAllServiceCharges(TSPOS_ServiceCharges obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [ServiceChargeID] ";
                sql += ",[ServiceChargeCode] ";
                sql += ",[Description] ";
                sql += ",[ServiceChargeTypeID] ";
                sql += ",[Rate] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_ServiceCharges] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - ServiceCharges.GetAllServiceCharges");
            }

            return dtReturn;
        }

        public long InsertServiceCharges(TSPOS_ServiceCharges obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@ServiceChargeID", obj.ServiceChargeID);
                dictio.Add("@ServiceChargeCode", obj.ServiceChargeCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@ServiceChargeTypeID", obj.ServiceChargeTypeID);
                dictio.Add("@Rate", obj.Rate);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_ServiceCharges]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - ServiceCharges.InsertServiceCharges");
            }
            return ReturnValue;
        }

        public long UpdateServiceCharges(TSPOS_ServiceCharges obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@ServiceChargeID", obj.ServiceChargeID);
                dictio.Add("@ServiceChargeCode", obj.ServiceChargeCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@ServiceChargeTypeID", obj.ServiceChargeTypeID);
                dictio.Add("@Rate", obj.Rate);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_ServiceCharges]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - ServiceCharges.UpdateServiceCharges");
            }
            return ReturnValue;
        }
    }
}
