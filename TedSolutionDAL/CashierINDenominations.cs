using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class CashierINDenominations
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetCashierINDenominationByRegisterCashierID(TSPOS_CashierINDenominations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();
                sql = "SELECT tsrc.DateTimeCashierIN, ";
                sql += "SUM(tscid.TotalAmount) TotalAmount ";
                sql += "FROM [dbo].[TSPOS_CashierINDenominations] tscid ";
                sql += "inner join TSPOS_RegisterCashiers tsrc on tscid.RegisterCashierID = tsrc.RegisterCashierID ";
                sql += "WHERE tscid.IsActive =" + obj.IsActive + " ";
                sql += "AND tscid.IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND tscid.RegisterCashierID =" + obj.RegisterCashierID + " ";
                sql += "GROUP BY tsrc.DateTimeCashierIN ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - CashierINDenominations.GetCashierINDenominationByRegisterCashierID");
            }

            return dtReturn;
        }


        public DataTable GetCashierINDenominationByID(TSPOS_CashierINDenominations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();


                sql = "SELECT TOP 500 [CashierINDenominationID] ";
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
                sql += "FROM [dbo].[TSPOS_CashierINDenominations] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND CashierINDenominationID =" + obj.CashierINDenominationID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - CashierINDenominations.GetCashierINDenominationByID");
            }

            return dtReturn;
        }

        public DataTable GetAllCashierINDenominations(TSPOS_CashierINDenominations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();


                sql = "SELECT TOP 500 [CashierINDenominationID] ";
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
                sql += "FROM [dbo].[TSPOS_CashierINDenominations] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - CashierINDenominations.GetAllCashierINDenominations");
            }

            return dtReturn;
        }

        public long InsertCashierINDenominations(TSPOS_CashierINDenominations obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();


                dictio.Add("@CashierINDenominationID", obj.CashierINDenominationID);
                dictio.Add("@RegisterCashierID", obj.RegisterCashierID);
                dictio.Add("@CashDenominationID", obj.CashDenominationID);
                dictio.Add("@Quantity", obj.Quantity);
                dictio.Add("@TotalAmount", obj.TotalAmount);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_CashierINDenominations]", dictio);

            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - CashierINDenominations.InsertCashierINDenominations");
            }
            return ReturnValue;
        }

        public long UpdateCashierINDenominations(TSPOS_CashierINDenominations obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();


                dictio.Add("@CashierINDenominationID", obj.CashierINDenominationID);
                dictio.Add("@RegisterCashierID", obj.RegisterCashierID);
                dictio.Add("@CashDenominationID", obj.CashDenominationID);
                dictio.Add("@Quantity", obj.Quantity);
                dictio.Add("@TotalAmount", obj.TotalAmount);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_CashierINDenominations]", dictio);

            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - CashierINDenominations.UpdateCashierINDenominations");
            }
            return ReturnValue;
        }
    }
}
