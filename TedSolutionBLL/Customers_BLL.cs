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
    public class Customers_BLL
    {
        Customers Customers;
        BOLHelper BOLHelper;

        public DataTable GetCustomerByID(TSPOS_Customers obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Customers = new Customers();
                dtReturn = Customers.GetCustomerByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Customers_BLL.GetCustomerByID");
            }
            return dtReturn;
        }

        public DataTable GetAllCustomers(TSPOS_Customers obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Customers = new Customers();
                dtReturn = Customers.GetAllCustomers(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Customers_BLL.GetAllCustomers");
            }
            return dtReturn;
        }

        public long InsertCustomers(TSPOS_Customers obj)
        {
            long ReturnValue = 0;
            try
            {
                Customers = new Customers();
                ReturnValue = Customers.InsertCustomers(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Customers_BLL.InsertCustomers");
            }
            return ReturnValue;
        }

        public long UpdateCustomers(TSPOS_Customers obj)
        {
            long ReturnValue = 0;
            try
            {
                Customers = new Customers();
                ReturnValue = Customers.UpdateCustomers(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Customers_BLL.UpdateCustomers");
            }
            return ReturnValue;
        }
    }
}
