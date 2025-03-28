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
    public class OrderVoids_BLL
    {
        OrderVoids OrderVoids;
        BOLHelper BOLHelper;

        public DataTable GetOrderVoidByID(TSPOS_OrderVoids obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                OrderVoids = new OrderVoids();
                dtReturn = OrderVoids.GetOrderVoidByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderVoids_BLL.GetOrderVoidByID");
            }
            return dtReturn;
        }

        public DataTable GetAllOrderVoids(TSPOS_OrderVoids obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                OrderVoids = new OrderVoids();
                dtReturn = OrderVoids.GetAllOrderVoids(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderVoids_BLL.GetAllOrderVoids");
            }
            return dtReturn;
        }

        public long InsertOrderVoids(TSPOS_OrderVoids obj)
        {
            long ReturnValue = 0;
            try
            {
                OrderVoids = new OrderVoids();
                ReturnValue = OrderVoids.InsertOrderVoids(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderVoids_BLL.InsertOrderVoids");
            }
            return ReturnValue;
        }

        public long UpdateOrderVoids(TSPOS_OrderVoids obj)
        {
            long ReturnValue = 0;
            try
            {
                OrderVoids = new OrderVoids();
                ReturnValue = OrderVoids.UpdateOrderVoids(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderVoids_BLL.UpdateOrderVoids");
            }
            return ReturnValue;
        }
    }
}
