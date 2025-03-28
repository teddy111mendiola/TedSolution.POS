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
    public class StoreStations_BLL
    {
        StoreStations StoreStations;
        BOLHelper BOLHelper;

        public DataTable GetStoreStationByID(TSPOS_StoreStations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                StoreStations = new StoreStations();
                dtReturn = StoreStations.GetStoreStationByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - StoreStations_BLL.GetStoreStationByID");
            }
            return dtReturn;
        }

        public DataTable GetAllStoreStation(TSPOS_StoreStations obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                StoreStations = new StoreStations();
                dtReturn = StoreStations.GetAllStoreStation(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - StoreStations_BLL.GetAllStoreStation");
            }
            return dtReturn;
        }

        public long InsertStoreStations(TSPOS_StoreStations obj)
        {
            long ReturnValue = 0;
            try
            {
                StoreStations = new StoreStations();
                ReturnValue = StoreStations.InsertStoreStations(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - StoreStations_BLL.InsertStoreStations");
            }
            return ReturnValue;
        }

        public long UpdateStoreStations(TSPOS_StoreStations obj)
        {
            long ReturnValue = 0;
            try
            {
                StoreStations = new StoreStations();
                ReturnValue = StoreStations.UpdateStoreStations(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - StoreStations_BLL.UpdateStoreStations");
            }
            return ReturnValue;
        }
    }
}
