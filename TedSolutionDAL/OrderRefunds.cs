using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class OrderRefunds
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetOrderRefundByID(TSPOS_OrderRefunds obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [OrderRefundID] ";
                sql += ",[OrderRefundDateTime] ";
                sql += ",[OrderID] ";
                sql += ",[TotalRefundAmount] ";
                sql += ",[Remarks] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_OrderRefunds] ";
                sql += "WHERE IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND OrderRefundID =" + obj.OrderRefundID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderRefunds.GetOrderRefundByID");
            }

            return dtReturn;
        }

        public DataTable GetAllOrderRefunds(TSPOS_OrderRefunds obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();
                sql = "SELECT TOP 500 [OrderRefundID] ";
                sql += ",[OrderRefundDateTime] ";
                sql += ",[OrderID] ";
                sql += ",[TotalRefundAmount] ";
                sql += ",[Remarks] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_OrderRefunds] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderRefunds.GetAllOrderRefunds");
            }

            return dtReturn;
        }

        public long InsertOrderRefunds(TSPOS_OrderRefunds obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@OrderRefundID", obj.OrderRefundID);
                dictio.Add("@OrderRefundDateTime", obj.OrderRefundDateTime);
                dictio.Add("@OrderID", obj.OrderID);
                dictio.Add("@TotalRefundAmount", obj.TotalRefundAmount);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_OrderRefunds]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderRefunds.InsertOrderRefunds");
            }
            return ReturnValue;
        }

        public long UpdateOrderRefunds(TSPOS_OrderRefunds obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@OrderRefundID", obj.OrderRefundID);
                dictio.Add("@OrderRefundDateTime", obj.OrderRefundDateTime);
                dictio.Add("@OrderID", obj.OrderID);
                dictio.Add("@TotalRefundAmount", obj.TotalRefundAmount);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_OrderRefunds]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderRefunds.UpdateOrderRefunds");
            }
            return ReturnValue;
        }

    }
}
