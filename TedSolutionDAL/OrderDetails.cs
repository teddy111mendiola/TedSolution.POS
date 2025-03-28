using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class OrderDetails
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetOrderDetailByOrderID(TSPOS_OrderDetails obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [OrderDetailID] ";
                sql += ",[OrderDetailDateTime] ";
                sql += ",[OrderID] ";
                sql += ",[OrderTypeID] ";
                sql += ",[MenuCategoryID] ";
                sql += ",[MenuItemID] ";
                sql += ",[Quantity] ";
                sql += ",[Price] ";
                sql += ",[TotalPrice] ";
                sql += ",[DiscountID] ";
                sql += ",[DiscountAmount] ";
                sql += ",[PromoID] ";
                sql += ",[PromoAmount] ";
                sql += ",[TotalAmount] ";
                sql += ",[IsVoided] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_OrderDetails] ";
                sql += "WHERE IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND OrderID =" + obj.OrderID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderDetails.GetOrderDetailByID");
            }

            return dtReturn;
        }

        public DataTable GetOrderDetailByID(TSPOS_OrderDetails obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [OrderDetailID] ";
                sql += ",[OrderDetailDateTime] ";
                sql += ",[OrderID] ";
                sql += ",[OrderTypeID] ";
                sql += ",[MenuCategoryID] ";
                sql += ",[MenuItemID] ";
                sql += ",[Quantity] ";
                sql += ",[Price] ";
                sql += ",[TotalPrice] ";
                sql += ",[DiscountID] ";
                sql += ",[DiscountAmount] ";
                sql += ",[PromoID] ";
                sql += ",[PromoAmount] ";
                sql += ",[TotalAmount] ";
                sql += ",[IsVoided] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_OrderDetails] ";
                sql += "WHERE IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND OrderDetailID =" + obj.OrderDetailID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderDetails.GetOrderDetailByID");
            }

            return dtReturn;
        }

        public DataTable GetAllOrderDetails(TSPOS_OrderDetails obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [OrderDetailID] ";
                sql += ",[OrderDetailDateTime] ";
                sql += ",[OrderID] ";
                sql += ",[OrderTypeID] ";
                sql += ",[MenuCategoryID] ";
                sql += ",[MenuItemID] ";
                sql += ",[Quantity] ";
                sql += ",[Price] ";
                sql += ",[TotalPrice] ";
                sql += ",[DiscountID] ";
                sql += ",[DiscountAmount] ";
                sql += ",[PromoID] ";
                sql += ",[PromoAmount] ";
                sql += ",[TotalAmount] ";
                sql += ",[IsVoided] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_OrderDetails] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderDetails.GetAllOrderDetails");
            }

            return dtReturn;
        }

        public long InsertOrderDetails(TSPOS_OrderDetails obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@OrderDetailID", obj.OrderDetailID);
                dictio.Add("@OrderDetailDateTime", obj.OrderDetailDateTime);
                dictio.Add("@OrderID", obj.OrderID);
                dictio.Add("@OrderTypeID", obj.OrderTypeID);
                dictio.Add("@MenuCategoryID", obj.MenuCategoryID);
                dictio.Add("@MenuItemID", obj.MenuItemID);
                dictio.Add("@Quantity", obj.Quantity);
                dictio.Add("@Price", obj.Price);
                dictio.Add("@TotalPrice", obj.TotalPrice);
                dictio.Add("@DiscountID", obj.DiscountID);
                dictio.Add("@DiscountAmount", obj.DiscountAmount);
                dictio.Add("@PromoID", obj.PromoID);
                dictio.Add("@PromoAmount", obj.PromoAmount);
                dictio.Add("@TotalAmount", obj.TotalAmount);
                dictio.Add("@IsVoided", obj.IsVoided);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_OrderDetails]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderPayments.InsertOrderDetails");
            }
            return ReturnValue;
        }

        public long UpdateOrderDetails(TSPOS_OrderDetails obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@OrderDetailID", obj.OrderDetailID);
                dictio.Add("@OrderDetailDateTime", obj.OrderDetailDateTime);
                dictio.Add("@OrderID", obj.OrderID);
                dictio.Add("@OrderTypeID", obj.OrderTypeID);
                dictio.Add("@MenuCategoryID", obj.MenuCategoryID);
                dictio.Add("@MenuItemID", obj.MenuItemID);
                dictio.Add("@Quantity", obj.Quantity);
                dictio.Add("@Price", obj.Price);
                dictio.Add("@TotalPrice", obj.TotalPrice);
                dictio.Add("@DiscountID", obj.DiscountID);
                dictio.Add("@DiscountAmount", obj.DiscountAmount);
                dictio.Add("@PromoID", obj.PromoID);
                dictio.Add("@PromoAmount", obj.PromoAmount);
                dictio.Add("@TotalAmount", obj.TotalAmount);
                dictio.Add("@IsVoided", obj.IsVoided);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_OrderDetails]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderPayments.UpdateOrderDetails");
            }
            return ReturnValue;
        }

    }
}
