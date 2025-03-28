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
    public class OrderTypes_BLL
    {
        OrderTypes OrderTypes;
        BOLHelper BOLHelper;

        public DataTable GetOrderTypeByID(TSPOS_OrderTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                OrderTypes = new OrderTypes();
                dtReturn = OrderTypes.GetOrderTypeByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderTypes_BLL.GetOrderTypeByID");
            }
            return dtReturn;
        }

        public DataTable GetAllOrderTypes(TSPOS_OrderTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                OrderTypes = new OrderTypes();
                dtReturn = OrderTypes.GetAllOrderTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderTypes_BLL.GetAllOrderTypes");
            }
            return dtReturn;
        }

        public long InsertOrderTypes(TSPOS_OrderTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                OrderTypes = new OrderTypes();
                ReturnValue = OrderTypes.InsertOrderTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderTypes_BLL.InsertOrderTypes");
            }
            return ReturnValue;
        }

        public long UpdateOrderTypes(TSPOS_OrderTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                OrderTypes = new OrderTypes();
                ReturnValue = OrderTypes.UpdateOrderTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - OrderTypes_BLL.UpdateOrderTypes");
            }
            return ReturnValue;
        }
    }
}
