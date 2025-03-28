using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class Orders
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;


        public DataTable GetTotalSalesByDateRangeStationID(TSPOS_Orders obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();


                sql = "SELECT ISNULL(sum(tso.TotalTaxAmount),0) TotalTaxAmount ";
                sql += ",ISNULL(SUM(tso.TotalOrderAmount),0) TotalGrossAmount ";
                sql += ",ISNULL(SUM(tso.TotalDiscountAmount),0) TotalDiscountAmount ";
                sql += ",ISNULL(SUM(tso.TotalPromoAmount),0) TotalPromoAmount ";
                sql += ",ISNULL(SUM(tso.TotalNetAmount),0) TotalNetAmount ";
                sql += ",ISNULL(SUM(tso.AmountTender),0) TotalAmountTender ";
                sql += ",COUNT(*) TransactionCount ";
                sql += "FROM TSPOS_Orders tso ";
                sql += "WHERE tso.OrderDateTime between  '" + String.Format("{0:u}", obj.OrderDateTime) + "' and GETDATE() ";
                sql += "AND tso.IsRefund = 0 ";
                sql += "AND tso.IsVoided = 0 ";
                sql += "AND tso.StoreStationID = " + obj.StoreStationID + " ";

                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Orders.GetTotalSalesByDateRangeStationID");
            }

            return dtReturn;
        }

        public DataTable GetOrderAllPendingOrderByStationID(TSPOS_Orders obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [to].[OrderID] AS OrderNo ";
                sql += ",[OrderDateTime] AS [OrderDate] ";
                sql += ",tos.OrderStatusCode AS [OrderStatus] ";
                sql += ",ISNULL(tt.TableSetCode,'') AS TableSet ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[TotalOrderAmount]) AS [TotalOrderAmount] ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[TotalQuantity]) AS [TotalQuantity] ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[TotalTaxAmount]) AS [TotalTaxAmount] ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[TotalDiscountAmount]) AS [TotalDiscountAmount] ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[TotalPromoAmount]) AS [TotalPromoAmount] ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[TotalNetAmount]) AS [TotalNetAmount] ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[AmountTender]) AS [AmountTender] ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[Change]) AS [Change] ";
                sql += ",IIF([to].[IsVoided] = 1,'YES','No') AS [IsVoided] ";
                sql += ",IIF([to].[IsRefund] = 1,'YES','No') AS [IsRefund] ";
                sql += ",tu.UserCode [CreatedBy] ";
                sql += "FROM [dbo].[TSPOS_Orders] [to] ";
                sql += "INNER JOIN TSPOS_OrderStatus tos on [to].OrderStatusID = tos.OrderStatusID ";
                sql += "INNER JOIN TSPOS_Users tu on [to].CreatedBy = tu.UserID ";
                sql += "LEFT JOIN TSPOS_TableSets tt on [to].TableSetID = tt.TableSetID ";
                sql += "WHERE [to].IsDeleted = 0 ";
                sql += "AND [to].IsVoided = 0 ";
                sql += "AND [to].IsRefund = 0 ";
                sql += "AND [to].OrderStatusID = 1 ";
                sql += "AND [to].StoreStationID = " + obj.StoreStationID + " ";
                sql += "ORDER BY [to].OrderID DESC ";

                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Orders.GetOrderAllPendingOrderByStationID");
            }

            return dtReturn;
        }

        public DataTable GetOrderByIDStatus(TSPOS_Orders obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [to].[OrderID] AS OrderNo ";
                sql += ",[OrderDateTime] AS [OrderDate] ";
                sql += ",tos.OrderStatusCode AS [OrderStatus] ";
                sql += ",ISNULL(tt.TableSetCode,'') AS TableSet ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[TotalOrderAmount]) AS [TotalOrderAmount] ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[TotalQuantity]) AS [TotalQuantity] ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[TotalTaxAmount]) AS [TotalTaxAmount] ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[TotalDiscountAmount]) AS [TotalDiscountAmount] ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[TotalPromoAmount]) AS [TotalPromoAmount] ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[TotalNetAmount]) AS [TotalNetAmount] ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[AmountTender]) AS [AmountTender] ";
                sql += ",CONVERT(DECIMAL(18,2),[to].[Change]) AS [Change] ";
                sql += ",IIF([to].[IsVoided] = 1,'YES','No') AS [IsVoided] ";
                sql += ",IIF([to].[IsRefund] = 1,'YES','No') AS [IsRefund] ";
                sql += ",tu.UserCode [CreatedBy] ";
                sql += "FROM [dbo].[TSPOS_Orders] [to] ";
                sql += "INNER JOIN TSPOS_OrderStatus tos on [to].OrderStatusID = tos.OrderStatusID ";
                sql += "INNER JOIN TSPOS_Users tu on [to].CreatedBy = tu.UserID ";
                sql += "LEFT JOIN TSPOS_TableSets tt on [to].TableSetID = tt.TableSetID ";
                sql += "WHERE [to].IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND [to].OrderStatusID =" + obj.OrderStatusID + " ";
                sql += "AND [to].OrderID LIKE '%" + obj.OrderID + "%' ";
                sql += "ORDER BY [to].OrderID DESC ";

                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Orders.GetOrderByIDStatus");
            }

            return dtReturn;
        }

        public DataTable GetOrderByID(TSPOS_Orders obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();


                sql = "SELECT TOP 500 [OrderID] ";
                sql += ",[OrderDateTime] ";
                sql += ",[StoreStationID] ";
                sql += ",[TableSetID] ";
                sql += ",[CustomerID] ";
                sql += ",[OrderStatusID] ";
                sql += ",[TotalQuantity] ";
                sql += ",[TotalTaxAmount] ";
                sql += ",[TotalOrderAmount] ";
                sql += ",[TotalDiscountAmount] ";
                sql += ",[TotalPromoAmount] ";
                sql += ",[TotalNetAmount] ";
                sql += ",[AmountTender] ";
                sql += ",[Change] ";
                sql += ",[IsVoided] ";
                sql += ",[IsRefund] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_Orders] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Orders.GetOrderByID");
            }

            return dtReturn;
        }

        public DataTable GetAllOrders(TSPOS_Orders obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();


                sql = "SELECT TOP 500 [OrderID] ";
                sql += ",[OrderDateTime] ";
                sql += ",[StoreStationID] ";
                sql += ",[TableSetID] ";
                sql += ",[CustomerID] ";
                sql += ",[OrderStatusID] ";
                sql += ",[TotalQuantity] ";
                sql += ",[TotalTaxAmount] ";
                sql += ",[TotalOrderAmount] ";
                sql += ",[TotalDiscountAmount] ";
                sql += ",[TotalPromoAmount] ";
                sql += ",[TotalNetAmount] ";
                sql += ",[AmountTender] ";
                sql += ",[Change] ";
                sql += ",[IsVoided] ";
                sql += ",[IsRefund] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_Orders] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Orders.GetAllOrders");
            }

            return dtReturn;
        }

        public long InsertOrders(TSPOS_Orders obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@OrderID", obj.OrderID);
                dictio.Add("@OrderDateTime", obj.OrderDateTime);
                dictio.Add("@StoreStationID", obj.StoreStationID);
                dictio.Add("@TableSetID", obj.TableSetID);
                dictio.Add("@CustomerID", obj.CustomerID);
                dictio.Add("@OrderStatusID", obj.OrderStatusID);
                dictio.Add("@TotalQuantity", obj.TotalQuantity);
                dictio.Add("@TotalTaxAmount", obj.TotalTaxAmount);
                dictio.Add("@TotalOrderAmount", obj.TotalOrderAmount);
                dictio.Add("@TotalDiscountAmount", obj.TotalDiscountAmount);
                dictio.Add("@TotalPromoAmount", obj.TotalPromoAmount);
                dictio.Add("@TotalNetAmount", obj.TotalNetAmount);
                dictio.Add("@AmountTender", obj.AmountTender);
                dictio.Add("@Change", obj.Change);
                dictio.Add("@IsVoided", obj.IsVoided);
                dictio.Add("@IsRefund", obj.IsRefund);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_Orders]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Orders.InsertOrders");
            }
            return ReturnValue;
        }

        public long UpdateOrders(TSPOS_Orders obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@OrderID", obj.OrderID);
                dictio.Add("@OrderDateTime", obj.OrderDateTime);
                dictio.Add("@StoreStationID", obj.StoreStationID);
                dictio.Add("@TableSetID", obj.TableSetID);
                dictio.Add("@CustomerID", obj.CustomerID);
                dictio.Add("@OrderStatusID", obj.OrderStatusID);
                dictio.Add("@TotalQuantity", obj.TotalQuantity);
                dictio.Add("@TotalTaxAmount", obj.TotalTaxAmount);
                dictio.Add("@TotalOrderAmount", obj.TotalOrderAmount);
                dictio.Add("@TotalDiscountAmount", obj.TotalDiscountAmount);
                dictio.Add("@TotalPromoAmount", obj.TotalPromoAmount);
                dictio.Add("@TotalNetAmount", obj.TotalNetAmount);
                dictio.Add("@AmountTender", obj.AmountTender);
                dictio.Add("@Change", obj.Change);
                dictio.Add("@IsVoided", obj.IsVoided);
                dictio.Add("@IsRefund", obj.IsRefund);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_Orders]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Orders.UpdateOrders");
            }
            return ReturnValue;
        }

    }
}
