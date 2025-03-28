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
    public class RegisterCashiers_BLL
    {
        RegisterCashiers RegisterCashiers;
        BOLHelper BOLHelper;

        public DataTable GetRegisterCashierByUserIDAndStoreStation(TSPOS_RegisterCashiers obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                RegisterCashiers = new RegisterCashiers();
                dtReturn = RegisterCashiers.GetRegisterCashierByUserIDAndStoreStation(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - RegisterCashiers_BLL.GetRegisterCashierByUserIDAndStoreStation");
            }
            return dtReturn;
        }

        public DataTable GetRegisterCashierByID(TSPOS_RegisterCashiers obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                RegisterCashiers = new RegisterCashiers();
                dtReturn = RegisterCashiers.GetRegisterCashierByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - RegisterCashiers_BLL.GetRegisterCashierByID");
            }
            return dtReturn;
        }

        public DataTable GetAllRegisterCashiers(TSPOS_RegisterCashiers obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                RegisterCashiers = new RegisterCashiers();
                dtReturn = RegisterCashiers.GetAllRegisterCashiers(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - RegisterCashiers_BLL.GetAllRegisterCashiers");
            }
            return dtReturn;
        }

        public long InsertRegisterCashiers(TSPOS_RegisterCashiers obj)
        {
            long ReturnValue = 0;
            try
            {
                RegisterCashiers = new RegisterCashiers();
                ReturnValue = RegisterCashiers.InsertRegisterCashiers(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - RegisterCashiers_BLL.InsertRegisterCashiers");
            }
            return ReturnValue;
        }

        public long UpdateRegisterCashiers(TSPOS_RegisterCashiers obj)
        {
            long ReturnValue = 0;
            try
            {
                RegisterCashiers = new RegisterCashiers();
                ReturnValue = RegisterCashiers.UpdateRegisterCashiers(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - RegisterCashiers_BLL.UpdateRegisterCashiers");
            }
            return ReturnValue;
        }
    }
}
