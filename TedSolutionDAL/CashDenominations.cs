using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class CashDenominations
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetCashDenominationByID(TSPOS_CashDenominations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [CashDenominationID] ";
                sql += ",[CashDenominationCode] ";
                sql += ",[Description] ";
                sql += ",[CashDenominationTypeID] ";
                sql += ",[Amount] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_CashDenominations] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND CashDenominationID =" + obj.CashDenominationID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - CashDenominations.GetCashDenominationByID");
            }

            return dtReturn;
        }

        public DataTable GetAllCashDenominations(TSPOS_CashDenominations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [CashDenominationID] ";
                sql += ",[CashDenominationCode] ";
                sql += ",[Description] ";
                sql += ",[CashDenominationTypeID] ";
                sql += ",[Amount] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_CashDenominations] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - CashDenominations.GetAllCashDenominations");
            }

            return dtReturn;
        }

        public long InsertCashDenominations(TSPOS_CashDenominations obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@CashDenominationID", obj.CashDenominationID);
                dictio.Add("@CashDenominationCode", obj.CashDenominationCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@CashDenominationTypeID", obj.CashDenominationTypeID);
                dictio.Add("@Amount", obj.Amount);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_CashDenominations]", dictio);

            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - CashDenominations.InsertCashDenominations");
            }
            return ReturnValue;
        }

        public long UpdateCashDenominations(TSPOS_CashDenominations obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@CashDenominationID", obj.CashDenominationID);
                dictio.Add("@CashDenominationCode", obj.CashDenominationCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@CashDenominationTypeID", obj.CashDenominationTypeID);
                dictio.Add("@Amount", obj.Amount);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_CashDenominations]", dictio);

            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - CashDenominations.UpdateCashDenominations");
            }
            return ReturnValue;
        }
    }
}
