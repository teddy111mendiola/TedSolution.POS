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
    public class OrderPayments_BLL
    {
        OrderPayments OrderPayments;
        BOLHelper BOLHelper;

        public DataTable GetOrderPaymentByID(TSPOS_OrderPayments obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                OrderPayments = new OrderPayments();
                dtReturn = OrderPayments.GetOrderPaymentByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderPayments_BLL.GetOrderPaymentByID");
            }
            return dtReturn;
        }

        public DataTable GetAllOrderPayments(TSPOS_OrderPayments obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                OrderPayments = new OrderPayments();
                dtReturn = OrderPayments.GetAllOrderPayments(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderPayments_BLL.GetAllOrderPayments");
            }
            return dtReturn;
        }

        public long InsertOrderPayments(TSPOS_OrderPayments obj)
        {
            long ReturnValue = 0;
            try
            {
                OrderPayments = new OrderPayments();
                ReturnValue = OrderPayments.InsertOrderPayments(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderPayments_BLL.InsertOrderPayments");
            }
            return ReturnValue;
        }

        public long UpdateOrderPayments(TSPOS_OrderPayments obj)
        {
            long ReturnValue = 0;
            try
            {
                OrderPayments = new OrderPayments();
                ReturnValue = OrderPayments.UpdateOrderPayments(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderPayments_BLL.UpdateOrderPayments");
            }
            return ReturnValue;
        }
    }
}
