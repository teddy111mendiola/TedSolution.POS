using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class CashierOUTDenominations
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetCashierOUTDenominationByID(TSPOS_CashierOUTDenominations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [CashierOUTDenominationID] ";
                sql += ",[RegisterCashierID] ";
                sql += ",[CashDenominationID] ";
                sql += ",[Quantity] ";
                sql += ",[TotalAmount] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_CashierOUTDenominations] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND CashierOUTDenominationID =" + obj.CashierOUTDenominationID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - CashierOUTDenominations.GetCashierOUTDenominationByID");
            }

            return dtReturn;
        }

        public DataTable GetAllCashierOUTDenominations(TSPOS_CashierOUTDenominations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [CashierOUTDenominationID] ";
                sql += ",[RegisterCashierID] ";
                sql += ",[CashDenominationID] ";
                sql += ",[Quantity] ";
                sql += ",[TotalAmount] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_CashierOUTDenominations] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - CashierOUTDenominations.GetAllCashierOUTDenominations");
            }

            return dtReturn;
        }

        public long InsertCashierOUTDenominations(TSPOS_CashierOUTDenominations obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@CashierOUTDenominationID", obj.CashierOUTDenominationID);
                dictio.Add("@RegisterCashierID", obj.RegisterCashierID);
                dictio.Add("@CashDenominationID", obj.CashDenominationID);
                dictio.Add("@Quantity", obj.Quantity);
                dictio.Add("@TotalAmount", obj.TotalAmount);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_CashierOUTDenominations]", dictio);

            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - CashierOUTDenominations.InsertCashierOUTDenominations");
            }
            return ReturnValue;
        }

        public long UpdateCashierOUTDenominations(TSPOS_CashierOUTDenominations obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@CashierOUTDenominationID", obj.CashierOUTDenominationID);
                dictio.Add("@RegisterCashierID", obj.RegisterCashierID);
                dictio.Add("@CashDenominationID", obj.CashDenominationID);
                dictio.Add("@Quantity", obj.Quantity);
                dictio.Add("@TotalAmount", obj.TotalAmount);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_CashierOUTDenominations]", dictio);

            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - CashierOUTDenominations.UpdateCashierOUTDenominations");
            }
            return ReturnValue;
        }
    }
}
