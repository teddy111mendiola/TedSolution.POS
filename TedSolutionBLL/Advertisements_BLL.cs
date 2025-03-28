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
    public class Advertisements_BLL
    {
        Advertisements Advertisements;
        BOLHelper BOLHelper;

        public DataTable GetAdvertisementByID(TSPOS_Advertisements obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Advertisements = new Advertisements();
                dtReturn = Advertisements.GetAdvertisementByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Advertisements_BLL.GetAdvertisementByID");
            }
            return dtReturn;
        }

        public DataTable GetAllAdvertisements(TSPOS_Advertisements obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Advertisements = new Advertisements();
                dtReturn = Advertisements.GetAllAdvertisements(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Advertisements_BLL.GetAllAdvertisements");
            }
            return dtReturn;
        }

        public long InsertAdvertisements(TSPOS_Advertisements obj)
        {
            long ReturnValue = 0;
            try
            {
                Advertisements = new Advertisements();
                ReturnValue = Advertisements.InsertAdvertisements(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Advertisements_BLL.InsertAdvertisements");
            }
            return ReturnValue;
        }

        public long UpdateAdvertisements(TSPOS_Advertisements obj)
        {
            long ReturnValue = 0;
            try
            {
                Advertisements = new Advertisements();
                ReturnValue = Advertisements.UpdateAdvertisements(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Advertisements_BLL.UpdateAdvertisements");
            }
            return ReturnValue;
        }
    }
}
