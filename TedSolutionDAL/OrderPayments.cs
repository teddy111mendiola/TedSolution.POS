using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class OrderPayments
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetOrderPaymentByID(TSPOS_OrderPayments obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [OrderPaymentID] ";
                sql += ",[OrderPaymentDateTime] ";
                sql += ",[OrderID] ";
                sql += ",[PaymentTypeID] ";
                sql += ",[PaymentAmount] ";
                sql += ",[Remarks] ";
                sql += ",[IsRefund] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_OrderPayments] ";
                sql += "WHERE IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND OrderPaymentID =" + obj.OrderPaymentID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderPayments.GetOrderPaymentByID");
            }

            return dtReturn;
        }

        public DataTable GetAllOrderPayments(TSPOS_OrderPayments obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [OrderPaymentID] ";
                sql += ",[OrderPaymentDateTime] ";
                sql += ",[OrderID] ";
                sql += ",[PaymentTypeID] ";
                sql += ",[PaymentAmount] ";
                sql += ",[Remarks] ";
                sql += ",[IsRefund] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_OrderPayments] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderPayments.GetAllOrderPayments");
            }

            return dtReturn;
        }

        public long InsertOrderPayments(TSPOS_OrderPayments obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@OrderPaymentID", obj.OrderPaymentID);
                dictio.Add("@OrderPaymentDateTime", obj.OrderPaymentDateTime);
                dictio.Add("@OrderID", obj.OrderID);
                dictio.Add("@PaymentTypeID", obj.PaymentTypeID);
                dictio.Add("@PaymentAmount", obj.PaymentAmount);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsRefund", obj.IsRefund);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_OrderPayments]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderPayments.InsertOrderPayments");
            }
            return ReturnValue;
        }

        public long UpdateOrderPayments(TSPOS_OrderPayments obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@OrderPaymentID", obj.OrderPaymentID);
                dictio.Add("@OrderPaymentDateTime", obj.OrderPaymentDateTime);
                dictio.Add("@OrderID", obj.OrderID);
                dictio.Add("@PaymentTypeID", obj.PaymentTypeID);
                dictio.Add("@PaymentAmount", obj.PaymentAmount);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsRefund", obj.IsRefund);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_OrderPayments]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderPayments.UpdateOrderPayments");
            }
            return ReturnValue;
        }

    }
}
