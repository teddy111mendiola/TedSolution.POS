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
    public class TableSets_BLL
    {
        TableSets TableSets;
        BOLHelper BOLHelper;

        public DataTable GetTableSetByID(TSPOS_TableSets obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                TableSets = new TableSets();
                dtReturn = TableSets.GetTableSetByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - TableSets_BLL.GetTableSetByID");
            }

            return dtReturn;
        }

        public DataTable GetAllTableSets(TSPOS_TableSets obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                TableSets = new TableSets();
                dtReturn = TableSets.GetAllTableSets(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - TableSets_BLL.GetAllTableSets");
            }

            return dtReturn;
        }

        public long InsertTableSetTypes(TSPOS_TableSets obj)
        {
            long ReturnValue = 0;
            try
            {
                TableSets = new TableSets();
                ReturnValue = TableSets.InsertTableSetTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - TableSets_BLL.InsertTableSetTypes");
            }
            return ReturnValue;
        }

        public long UpdateTableSetTypes(TSPOS_TableSets obj)
        {
            long ReturnValue = 0;
            try
            {
                TableSets = new TableSets();
                ReturnValue = TableSets.UpdateTableSetTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - TableSets_BLL.UpdateTableSetTypes");
            }
            return ReturnValue;
        }
    }
}
