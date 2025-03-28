using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionDAL;
using TedSolutionBOL;
using System.Data;
namespace TedSolutionBLL
{
    public class Orders_BLL
    {
        Orders Orders;
        BOLHelper BOLHelper;

        public DataTable GetTotalSalesByDateRangeStationID(TSPOS_Orders obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Orders = new Orders();
                dtReturn = Orders.GetTotalSalesByDateRangeStationID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Orders_BLL.GetTotalSalesByDateRangeStationID");
            }
            return dtReturn;
        }
        public DataTable GetOrderAllPendingOrderByStationID(TSPOS_Orders obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Orders = new Orders();
                dtReturn = Orders.GetOrderAllPendingOrderByStationID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Orders_BLL.GetOrderAllPendingOrderByStationID");
            }
            return dtReturn;
        }

        public DataTable GetOrderByIDStatus(TSPOS_Orders obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Orders = new Orders();
                dtReturn = Orders.GetOrderByIDStatus(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Orders_BLL.GetOrderByIDStatus");
            }
            return dtReturn;
        }

        public DataTable GetOrderByID(TSPOS_Orders obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Orders = new Orders();
                dtReturn = Orders.GetOrderByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Orders_BLL.GetOrderByID");
            }
            return dtReturn;
        }

        public DataTable GetAllOrders(TSPOS_Orders obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Orders = new Orders();
                dtReturn = Orders.GetAllOrders(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Orders_BLL.GetAllOrders");
            }
            return dtReturn;
        }

        public long InsertOrders(TSPOS_Orders obj)
        {
            long ReturnValue = 0;
            try
            {
                Orders = new Orders();
                ReturnValue = Orders.InsertOrders(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Orders_BLL.InsertOrders");
            }
            return ReturnValue;
        }

        public long UpdateOrders(TSPOS_Orders obj)
        {
            long ReturnValue = 0;
            try
            {
                Orders = new Orders();
                ReturnValue = Orders.UpdateOrders(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Orders_BLL.UpdateOrders");
            }
            return ReturnValue;
        }
    }
}
