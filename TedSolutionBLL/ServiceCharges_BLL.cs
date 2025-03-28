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
    public class ServiceCharges_BLL
    {
        ServiceCharges ServiceCharges;
        BOLHelper BOLHelper;

        public DataTable GetServiceChargeByID(TSPOS_ServiceCharges obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                ServiceCharges = new ServiceCharges();
                dtReturn = ServiceCharges.GetServiceChargeByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - ServiceCharges_BLL.GetServiceChargeByID");
            }
            return dtReturn;
        }

        public DataTable GetAllServiceCharges(TSPOS_ServiceCharges obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                ServiceCharges = new ServiceCharges();
                dtReturn = ServiceCharges.GetAllServiceCharges(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - ServiceCharges_BLL.GetAllServiceCharges");
            }
            return dtReturn;
        }

        public long InsertServiceCharges(TSPOS_ServiceCharges obj)
        {
            long ReturnValue = 0;
            try
            {
                ServiceCharges = new ServiceCharges();
                ReturnValue = ServiceCharges.InsertServiceCharges(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - ServiceCharges_BLL.InsertServiceCharges");
            }
            return ReturnValue;
        }

        public long UpdateServiceCharges(TSPOS_ServiceCharges obj)
        {
            long ReturnValue = 0;
            try
            {
                ServiceCharges = new ServiceCharges();
                ReturnValue = ServiceCharges.UpdateServiceCharges(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - ServiceCharges_BLL.UpdateServiceCharges");
            }
            return ReturnValue;
        }
    }
}
