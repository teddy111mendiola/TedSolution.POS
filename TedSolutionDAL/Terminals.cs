using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class Terminals
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetTerminalByTerminalCode(TSPOS_Terminals obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 tst.[TerminalID] ";
                sql += ",tst.[TerminalCode] ";
                sql += ",tst.[Description] ";
                sql += ",tst.[Remarks] ";
                sql += ",tst.[IsActive] ";
                sql += ",tst.[IsDeleted] ";
                sql += ",tst.[CreatedBy] ";
                sql += ",tst.[CreatedOn] ";
                sql += ",tst.[ModifiedBy] ";
                sql += ",tst.[ModifiedOn] ";
                sql += ",tst.[TerminalCode] + ' - ' + tst.[Description] AS DisplayCode ";
                sql += ",tss.StoreStationID ";
                sql += ",tss.StoreStationCode ";
                sql += "FROM [dbo].[TSPOS_Terminals] tst ";
                sql += "INNER JOIN [dbo].[TSPOS_StoreStations] tss ON tst.TerminalID = tss.TerminalID ";
                sql += "WHERE tst.IsActive =" + obj.IsActive + " ";
                sql += "AND tst.IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND tst.TerminalCode ='" + obj.TerminalCode + "' ";

                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Terminals.GetTerminalByTerminalCode");
            }

            return dtReturn;
        }

        public DataTable GetTerminalByID(TSPOS_Terminals obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [TerminalID] ";
                sql += ",[TerminalCode] ";
                sql += ",[Description] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += ",[TerminalCode] + ' - ' + [Description] AS DisplayCode ";
                sql += "FROM [dbo].[TSPOS_Terminals] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND TerminalID =" + obj.TerminalID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Terminals.GetTerminalByID");
            }

            return dtReturn;
        }

        public DataTable GetAllTerminals(TSPOS_Terminals obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();


                sql = "SELECT TOP 500 [TerminalID] ";
                sql += ",[TerminalCode] ";
                sql += ",[Description] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += ",[TerminalCode] + ' - ' + [Description] AS DisplayCode ";
                sql += "FROM [dbo].[TSPOS_Terminals] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Terminals.GetAllTerminals");
            }

            return dtReturn;
        }

        public long InsertTerminals(TSPOS_Terminals obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@TerminalID", obj.TerminalID);
                dictio.Add("@TerminalCode", obj.TerminalCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_Terminals]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Terminals.InsertTerminals");
            }
            return ReturnValue;
        }

        public long UpdateTerminals(TSPOS_Terminals obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@TerminalID", obj.TerminalID);
                dictio.Add("@TerminalCode", obj.TerminalCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_Terminals]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Terminals.UpdateTerminals");
            }
            return ReturnValue;
        }
    }
}
