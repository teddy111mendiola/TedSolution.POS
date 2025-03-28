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
    public class Promos_BLL
    {
        Promos Promos;
        BOLHelper BOLHelper;

        public DataTable GetPromoByID(TSPOS_Promos obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Promos = new Promos();
                dtReturn = Promos.GetPromoByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Promos_BLL.GetPromoByID");
            }
            return dtReturn;
        }

        public DataTable GetAllPromos(TSPOS_Promos obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Promos = new Promos();
                dtReturn = Promos.GetAllPromos(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Promos_BLL.GetAllPromos");
            }
            return dtReturn;
        }

        public long InsertPromos(TSPOS_Promos obj)
        {
            long ReturnValue = 0;
            try
            {
                Promos = new Promos();
                ReturnValue = Promos.InsertPromos(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Promos_BLL.InsertPromos");
            }
            return ReturnValue;
        }

        public long UpdatePromos(TSPOS_Promos obj)
        {
            long ReturnValue = 0;
            try
            {
                Promos = new Promos();
                ReturnValue = Promos.UpdatePromos(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Promos_BLL.UpdatePromos");
            }
            return ReturnValue;
        }
    }
}
