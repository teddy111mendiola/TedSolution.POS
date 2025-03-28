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
    public class ServiceChargeTypes_BLL
    {
        ServiceChargeTypes ServiceChargeTypes;
        BOLHelper BOLHelper;

        public DataTable GetServiceChargeTypeByID(TSPOS_ServiceChargeTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                ServiceChargeTypes = new ServiceChargeTypes();
                dtReturn = ServiceChargeTypes.GetServiceChargeTypeByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - ServiceChargeTypes_BLL.GetServiceChargeTypeByID");
            }
            return dtReturn;
        }

        public DataTable GetAllServiceChargeTypes(TSPOS_ServiceChargeTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                ServiceChargeTypes = new ServiceChargeTypes();
                dtReturn = ServiceChargeTypes.GetAllServiceChargeTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - ServiceChargeTypes_BLL.GetAllServiceChargeTypes");
            }
            return dtReturn;
        }

        public long InsertServiceChargeTypes(TSPOS_ServiceChargeTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                ServiceChargeTypes = new ServiceChargeTypes();
                ReturnValue = ServiceChargeTypes.InsertServiceChargeTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - ServiceChargeTypes_BLL.InsertServiceChargeTypes");
            }
            return ReturnValue;
        }

        public long UpdateServiceChargeTypes(TSPOS_ServiceChargeTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                ServiceChargeTypes = new ServiceChargeTypes();
                ReturnValue = ServiceChargeTypes.UpdateServiceChargeTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - ServiceChargeTypes_BLL.UpdateServiceChargeTypes");
            }
            return ReturnValue;
        }
    }
}
