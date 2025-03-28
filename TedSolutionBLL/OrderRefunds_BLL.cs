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
    public class OrderRefunds_BLL
    {
        OrderRefunds OrderRefunds;
        BOLHelper BOLHelper;

        public DataTable GetOrderRefundByID(TSPOS_OrderRefunds obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                OrderRefunds = new OrderRefunds();
                dtReturn = OrderRefunds.GetOrderRefundByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderRefunds_BLL.GetOrderRefundByID");
            }
            return dtReturn;
        }

        public DataTable GetAllOrderRefunds(TSPOS_OrderRefunds obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                OrderRefunds = new OrderRefunds();
                dtReturn = OrderRefunds.GetAllOrderRefunds(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderRefunds_BLL.GetAllOrderRefunds");
            }
            return dtReturn;
        }

        public long InsertOrderRefunds(TSPOS_OrderRefunds obj)
        {
            long ReturnValue = 0;
            try
            {
                OrderRefunds = new OrderRefunds();
                ReturnValue = OrderRefunds.InsertOrderRefunds(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderRefunds_BLL.InsertOrderRefunds");
            }
            return ReturnValue;
        }

        public long UpdateOrderRefunds(TSPOS_OrderRefunds obj)
        {
            long ReturnValue = 0;
            try
            {
                OrderRefunds = new OrderRefunds();
                ReturnValue = OrderRefunds.UpdateOrderRefunds(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderRefunds_BLL.UpdateOrderRefunds");
            }
            return ReturnValue;
        }
    }
}
