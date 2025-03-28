using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class TableSets
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetTableSetByID(TSPOS_TableSets obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [TableSetID] ";
                sql += ",[TableSetCode] ";
                sql += ",[Description] ";
                sql += ",[TableSetTypeID] ";
                sql += ",[XLocation] ";
                sql += ",[YLocation] ";
                sql += ",[SystemFontColor] ";
                sql += ",[ImageSource] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_TableSets] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND TableSetID =" + obj.TableSetID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - TableSets.GetTableSetByID");
            }

            return dtReturn;
        }

        public DataTable GetAllTableSets(TSPOS_TableSets obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [TableSetID] ";
                sql += ",[TableSetCode] ";
                sql += ",[Description] ";
                sql += ",[TableSetTypeID] ";
                sql += ",[XLocation] ";
                sql += ",[YLocation] ";
                sql += ",[SystemFontColor] ";
                sql += ",[ImageSource] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_TableSets] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - TableSets.GetAllTableSets");
            }

            return dtReturn;
        }

        public long InsertTableSetTypes(TSPOS_TableSets obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@TableSetID", obj.TableSetID);
                dictio.Add("@TableSetCode", obj.TableSetCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@TableSetTypeID", obj.TableSetTypeID);
                dictio.Add("@XLocation", obj.XLocation);
                dictio.Add("@YLocation", obj.YLocation);
                dictio.Add("@SystemFontColor", obj.SystemFontColor);
                dictio.Add("@ImageSource", obj.ImageSource);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_TableSets]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - TableSetTypes.InsertTableSetTypes");
            }
            return ReturnValue;
        }

        public long UpdateTableSetTypes(TSPOS_TableSets obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@TableSetID", obj.TableSetID);
                dictio.Add("@TableSetCode", obj.TableSetCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@TableSetTypeID", obj.TableSetTypeID);
                dictio.Add("@XLocation", obj.XLocation);
                dictio.Add("@YLocation", obj.YLocation);
                dictio.Add("@SystemFontColor", obj.SystemFontColor);
                dictio.Add("@ImageSource", obj.ImageSource);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_TableSets]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - TableSetTypes.UpdateTableSetTypes");
            }
            return ReturnValue;
        }

    }
}
