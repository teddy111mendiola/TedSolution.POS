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
    public class Banks_BLL
    {
        Banks Banks;
        BOLHelper BOLHelper;

        public DataTable GetBankByID(TSPOS_Banks obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Banks = new Banks();
                dtReturn = Banks.GetBankByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Banks_BLL.GetBankByID");
            }
            return dtReturn;
        }

        public DataTable GetAllBanks(TSPOS_Banks obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Banks = new Banks();
                dtReturn = Banks.GetAllBanks(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Banks_BLL.GetAllBanks");
            }
            return dtReturn;
        }

        public long InsertBanks(TSPOS_Banks obj)
        {
            long ReturnValue = 0;
            try
            {
                Banks = new Banks();
                ReturnValue = Banks.InsertBanks(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Banks_BLL.InsertBanks");
            }
            return ReturnValue;
        }

        public long UpdateBanks(TSPOS_Banks obj)
        {
            long ReturnValue = 0;
            try
            {
                Banks = new Banks();
                ReturnValue = Banks.UpdateBanks(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Banks_BLL.UpdateBanks");
            }
            return ReturnValue;
        }
    }
}
