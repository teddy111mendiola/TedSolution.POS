using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class MenuItemTopLevels
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetMenuItemTopLevelByID(TSPOS_MenuItemTopLevels obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [MenuItemTopLevelID] ";
                sql += ",[MenuItemID] ";
                sql += ",[MenuItemTopLevelCode] ";
                sql += ",[Description] ";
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
                sql += "FROM [dbo].[TSPOS_MenuItemTopLevels] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND MenuItemTopLevelID =" + obj.MenuItemTopLevelID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - MenuItemTopLevels.GetMenuItemTopLevelByID");
            }

            return dtReturn;
        }

        public DataTable GetAllMenuItemTops(TSPOS_MenuItemTopLevels obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [MenuItemTopLevelID] ";
                sql += ",[MenuItemID] ";
                sql += ",[MenuItemTopLevelCode] ";
                sql += ",[Description] ";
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
                sql += "FROM [dbo].[TSPOS_MenuItemTopLevels] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - MenuItemTopLevels.GetAllMenuItemTops");
            }

            return dtReturn;
        }

        public long InsertMenuItemTopLevels(TSPOS_MenuItemTopLevels obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@MenuItemTopLevelID", obj.MenuItemTopLevelID);
                dictio.Add("@MenuItemID", obj.MenuItemID);
                dictio.Add("@MenuItemTopLevelCode", obj.MenuItemTopLevelCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@XLocation", obj.XLocation);
                dictio.Add("@YLocation", obj.YLocation);
                dictio.Add("@SystemFontColor", obj.SystemFontColor);
                dictio.Add("@ImageSource", obj.ImageSource);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_MenuItemTopLevels]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - MenuItemTopLevels.InsertMenuItemTopLevels");
            }
            return ReturnValue;
        }

        public long UpdateMenuItemTopLevels(TSPOS_MenuItemTopLevels obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@MenuItemTopLevelID", obj.MenuItemTopLevelID);
                dictio.Add("@MenuItemID", obj.MenuItemID);
                dictio.Add("@MenuItemTopLevelCode", obj.MenuItemTopLevelCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@XLocation", obj.XLocation);
                dictio.Add("@YLocation", obj.YLocation);
                dictio.Add("@SystemFontColor", obj.SystemFontColor);
                dictio.Add("@ImageSource", obj.ImageSource);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_MenuItemTopLevels]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - MenuItemTopLevels.UpdateMenuItemTopLevels");
            }
            return ReturnValue;
        }
    }
}
