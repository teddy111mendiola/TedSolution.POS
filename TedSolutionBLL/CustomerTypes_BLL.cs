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
    public class CustomerTypes_BLL
    {
        CustomerTypes CustomerTypes;
        BOLHelper BOLHelper;

        public DataTable GetCustomerTypeByID(TSPOS_CustomerTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                CustomerTypes = new CustomerTypes();
                dtReturn = CustomerTypes.GetCustomerTypeByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CustomerTypes_BLL.GetCustomerTypeByID");
            }
            return dtReturn;
        }

        public DataTable GetAllCustomerTypes(TSPOS_CustomerTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                CustomerTypes = new CustomerTypes();
                dtReturn = CustomerTypes.GetAllCustomerTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CustomerTypes_BLL.GetAllCustomerTypes");
            }
            return dtReturn;
        }

        public long InsertCustomerTypes(TSPOS_CustomerTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                CustomerTypes = new CustomerTypes();
                ReturnValue = CustomerTypes.InsertCustomerTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CustomerTypes_BLL.InsertCustomerTypes");
            }
            return ReturnValue;
        }

        public long UpdateCustomerTypes(TSPOS_CustomerTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                CustomerTypes = new CustomerTypes();
                ReturnValue = CustomerTypes.UpdateCustomerTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - CustomerTypes_BLL.UpdateCustomerTypes");
            }
            return ReturnValue;
        }
    }
}
