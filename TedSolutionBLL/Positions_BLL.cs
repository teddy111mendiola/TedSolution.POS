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
    public class Positions_BLL
    {
        Positions Positions;
        BOLHelper BOLHelper;

        public DataTable GetPositionByID(TSPOS_Positions obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Positions = new Positions();
                dtReturn = Positions.GetPositionByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Positions_BLL.GetPositionByID");
            }
            return dtReturn;
        }

        public DataTable GetAllPositions(TSPOS_Positions obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Positions = new Positions();
                dtReturn = Positions.GetAllPositions(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Positions_BLL.GetAllPositions");
            }
            return dtReturn;
        }

        public long InsertPositions(TSPOS_Positions obj)
        {
            long ReturnValue = 0;
            try
            {
                Positions = new Positions();
                ReturnValue = Positions.InsertPositions(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Positions_BLL.InsertPositions");
            }
            return ReturnValue;
        }

        public long UpdatePositions(TSPOS_Positions obj)
        {
            long ReturnValue = 0;
            try
            {
                Positions = new Positions();
                ReturnValue = Positions.UpdatePositions(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Positions_BLL.UpdatePositions");
            }
            return ReturnValue;
        }

    }
}
