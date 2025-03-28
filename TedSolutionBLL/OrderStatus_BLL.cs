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
    public class OrderStatus_BLL
    {
        OrderStatus OrderStatus;
        BOLHelper BOLHelper;

        public DataTable GetOrderStatusByID(TSPOS_OrderStatus obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                OrderStatus = new OrderStatus();
                dtReturn = OrderStatus.GetOrderStatusByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderStatus_BLL.GetOrderStatusByID");
            }
            return dtReturn;
        }

        public DataTable GetAllOrderStatus(TSPOS_OrderStatus obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                OrderStatus = new OrderStatus();
                dtReturn = OrderStatus.GetAllOrderStatus(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderStatus_BLL.GetAllOrderStatus");
            }
            return dtReturn;
        }

        public long InsertOrderStatus(TSPOS_OrderStatus obj)
        {
            long ReturnValue = 0;
            try
            {
                OrderStatus = new OrderStatus();
                ReturnValue = OrderStatus.InsertOrderStatus(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderStatus_BLL.InsertOrderStatus");
            }
            return ReturnValue;
        }

        public long UpdateOrderStatus(TSPOS_OrderStatus obj)
        {
            long ReturnValue = 0;
            try
            {
                OrderStatus = new OrderStatus();
                ReturnValue = OrderStatus.UpdateOrderStatus(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderStatus_BLL.UpdateOrderStatus");
            }
            return ReturnValue;
        }
    }
}
