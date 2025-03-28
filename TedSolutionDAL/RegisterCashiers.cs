using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class RegisterCashiers
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetRegisterCashierByUserIDAndStoreStation(TSPOS_RegisterCashiers obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "select tsrc.[RegisterCashierID] ";
                sql += ",tsrc.[DateTimeCashierIN] ";
                sql += ",tsrc.[DateTimeCashierOUT] ";
                sql += ",tsrc.[UserID] ";
                sql += ",tsrc.[StoreStationID] ";
                sql += ",tsrc.[InitialCash] ";
                sql += ",tsrc.[TransactionCount] ";
                sql += ",tsrc.[TotalGrossAmount] ";
                sql += ",tsrc.[TotalTaxAmount] ";
                sql += ",tsrc.[TotalDiscountAmount] ";
                sql += ",tsrc.[TotalVoidAmount] ";
                sql += ",tsrc.[TotalRefundAmount] ";
                sql += ",tsrc.[TotalPromoAmount] ";
                sql += ",tsrc.[TotalNetAmount] ";
                sql += ",tsrc.[ActualCashAmount] ";
                sql += ",tsrc.[ShortAmount] ";
                sql += ",tsrc.[OverAmount] ";
                sql += ",tsrc.[Remarks] ";
                sql += ",tsrc.[RegisterCashierStatusID] ";
                sql += ",tsrc.[IsDeleted] ";
                sql += ",tsrc.[CreatedBy] ";
                sql += ",tsrc.[CreatedOn] ";
                sql += ",tsrc.[ModifiedBy] ";
                sql += ",tsrc.[ModifiedOn] ";
                sql += ",tsu.[UserCode]  ";
                sql += ",tsu.[LastName] + ' ' + tsu.[FirstName] + ' ' + tsu.[MiddleName] AS UserFullName  ";
                sql += "from TSPOS_RegisterCashiers tsrc  ";
                sql += "INNER JOIN TSPOS_StoreStations tss on tsrc.StoreStationID = tss.StoreStationID  ";
                sql += "INNER JOIN TSPOS_Users tsu on tsrc.UserID = tsu.UserID ";
                sql += "WHERE tsrc.IsDeleted = 0 ";
                sql += "AND tss.StoreStationID = " + obj.StoreStationID + " ";
                sql += "AND tsrc.DateTimeCashierOUT ='1901-01-01 00:00:00.0000000' ";
                sql += "AND tsrc.RegisterCashierStatusID =1 ";

                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - RegisterCashiers.GetRegisterCashierByUserIDAndStoreStation");
            }

            return dtReturn;
        }


        public DataTable GetRegisterCashierByID(TSPOS_RegisterCashiers obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [RegisterCashierID] ";
                sql += ",[DateTimeCashierIN] ";
                sql += ",[DateTimeCashierOUT] ";
                sql += ",[UserID] ";
                sql += ",[StoreStationID] ";
                sql += ",[InitialCash] ";
                sql += ",[TransactionCount] ";
                sql += ",[TotalGrossAmount] ";
                sql += ",[TotalTaxAmount] ";
                sql += ",[TotalDiscountAmount] ";
                sql += ",[TotalVoidAmount] ";
                sql += ",[TotalRefundAmount] ";
                sql += ",[TotalPromoAmount] ";
                sql += ",[TotalNetAmount] ";
                sql += ",[ActualCashAmount] ";
                sql += ",[ShortAmount] ";
                sql += ",[OverAmount] ";
                sql += ",[Remarks] ";
                sql += ",[RegisterCashierStatusID] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_RegisterCashiers] ";
                sql += "WHERE IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND RegisterCashierID =" + obj.RegisterCashierID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - RegisterCashiers.GetRegisterCashierByID");
            }

            return dtReturn;
        }

        public DataTable GetAllRegisterCashiers(TSPOS_RegisterCashiers obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [RegisterCashierID] ";
                sql += ",[DateTimeCashierIN] ";
                sql += ",[DateTimeCashierOUT] ";
                sql += ",[UserID] ";
                sql += ",[StoreStationID] ";
                sql += ",[InitialCash] ";
                sql += ",[TransactionCount] ";
                sql += ",[TotalGrossAmount] ";
                sql += ",[TotalTaxAmount] ";
                sql += ",[TotalDiscountAmount] ";
                sql += ",[TotalVoidAmount] ";
                sql += ",[TotalRefundAmount] ";
                sql += ",[TotalPromoAmount] ";
                sql += ",[TotalNetAmount] ";
                sql += ",[ActualCashAmount] ";
                sql += ",[ShortAmount] ";
                sql += ",[OverAmount] ";
                sql += ",[Remarks] ";
                sql += ",[RegisterCashierStatusID] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_RegisterCashiers] ";
                sql += "WHERE IsDeleted =" + obj.IsDeleted + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - RegisterCashiers.GetAllRegisterCashiers");
            }

            return dtReturn;
        }

        public long InsertRegisterCashiers(TSPOS_RegisterCashiers obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();
                dictio.Add("@RegisterCashierID", obj.RegisterCashierID);
                dictio.Add("@DateTimeCashierIN", obj.DateTimeCashierIN);
                dictio.Add("@DateTimeCashierOUT", obj.DateTimeCashierOUT);
                dictio.Add("@UserID", obj.UserID);
                dictio.Add("@StoreStationID", obj.StoreStationID);
                dictio.Add("@InitialCash", obj.InitialCash);
                dictio.Add("@TransactionCount", obj.TransactionCount);
                dictio.Add("@TotalGrossAmount", obj.TotalGrossAmount);
                dictio.Add("@TotalTaxAmount", obj.TotalTaxAmount);
                dictio.Add("@TotalDiscountAmount", obj.TotalDiscountAmount);
                dictio.Add("@TotalVoidAmount", obj.TotalVoidAmount);
                dictio.Add("@TotalRefundAmount", obj.TotalRefundAmount);
                dictio.Add("@TotalPromoAmount", obj.TotalPromoAmount);
                dictio.Add("@TotalNetAmount", obj.TotalNetAmount);
                dictio.Add("@ActualCashAmount", obj.ActualCashAmount);
                dictio.Add("@ShortAmount", obj.ShortAmount);
                dictio.Add("@OverAmount", obj.OverAmount);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@RegisterCashierStatusID", obj.RegisterCashierStatusID);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_RegisterCashiers]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - RegisterCashiers.InsertRegisterCashiers");
            }
            return ReturnValue;
        }

        public long UpdateRegisterCashiers(TSPOS_RegisterCashiers obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();
                dictio.Add("@RegisterCashierID", obj.RegisterCashierID);
                dictio.Add("@DateTimeCashierIN", obj.DateTimeCashierIN);
                dictio.Add("@DateTimeCashierOUT", obj.DateTimeCashierOUT);
                dictio.Add("@UserID", obj.UserID);
                dictio.Add("@StoreStationID", obj.StoreStationID);
                dictio.Add("@InitialCash", obj.InitialCash);
                dictio.Add("@TransactionCount", obj.TransactionCount);
                dictio.Add("@TotalGrossAmount", obj.TotalGrossAmount);
                dictio.Add("@TotalTaxAmount", obj.TotalTaxAmount);
                dictio.Add("@TotalDiscountAmount", obj.TotalDiscountAmount);
                dictio.Add("@TotalVoidAmount", obj.TotalVoidAmount);
                dictio.Add("@TotalRefundAmount", obj.TotalRefundAmount);
                dictio.Add("@TotalPromoAmount", obj.TotalPromoAmount);
                dictio.Add("@TotalNetAmount", obj.TotalNetAmount);
                dictio.Add("@ActualCashAmount", obj.ActualCashAmount);
                dictio.Add("@ShortAmount", obj.ShortAmount);
                dictio.Add("@OverAmount", obj.OverAmount);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@RegisterCashierStatusID", obj.RegisterCashierStatusID);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_RegisterCashiers]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - RegisterCashiers.UpdateRegisterCashiers");
            }
            return ReturnValue;
        }

    }
}
