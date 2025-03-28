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
    public class OrderDetails_BLL
    {
        OrderDetails OrderDetails;
        BOLHelper BOLHelper;

        public DataTable GetOrderDetailByOrderID(TSPOS_OrderDetails obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                OrderDetails = new OrderDetails();
                dtReturn = OrderDetails.GetOrderDetailByOrderID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderDetails_BLL.GetOrderDetailByOrderID");
            }
            return dtReturn;
        }

        public DataTable GetOrderDetailByID(TSPOS_OrderDetails obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                OrderDetails = new OrderDetails();
                dtReturn = OrderDetails.GetOrderDetailByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderDetails_BLL.GetOrderDetailByID");
            }
            return dtReturn;
        }

        public DataTable GetAllOrderDetails(TSPOS_OrderDetails obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                OrderDetails = new OrderDetails();
                dtReturn = OrderDetails.GetAllOrderDetails(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderDetails_BLL.GetAllOrderDetails");
            }
            return dtReturn;
        }

        public long InsertOrderDetails(TSPOS_OrderDetails obj)
        {
            long ReturnValue = 0;
            try
            {
                OrderDetails = new OrderDetails();
                ReturnValue = OrderDetails.InsertOrderDetails(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderDetails_BLL.InsertOrderDetails");
            }
            return ReturnValue;
        }

        public long UpdateOrderDetails(TSPOS_OrderDetails obj)
        {
            long ReturnValue = 0;
            try
            {
                OrderDetails = new OrderDetails();
                ReturnValue = OrderDetails.UpdateOrderDetails(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderDetails_BLL.UpdateOrderDetails");
            }
            return ReturnValue;
        }

    }
}
