using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class MenuItems
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetMenuItemByMenuCategoryID(TSPOS_MenuItems obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [MenuItemID] ";
                sql += ",[MenuCategoryID] ";
                sql += ",[MenuItemCode] ";
                sql += ",[Description] ";
                sql += ",[Price] ";
                sql += ",[IsTopLevel] ";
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
                sql += "FROM [dbo].[TSPOS_MenuItems] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND MenuCategoryID =" + obj.MenuCategoryID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - MenuItems.GetMenuItemByMenuCategoryID");
            }

            return dtReturn;
        }

        public DataTable GetMenuItemByID(TSPOS_MenuItems obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [MenuItemID] ";
                sql += ",[MenuCategoryID] ";
                sql += ",[MenuItemCode] ";
                sql += ",[Description] ";
                sql += ",[Price] ";
                sql += ",[IsTopLevel] ";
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
                sql += "FROM [dbo].[TSPOS_MenuItems] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND MenuItemID =" + obj.MenuItemID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - MenuItems.GetMenuItemByID");
            }

            return dtReturn;
        }

        public DataTable GetAllMenuItems(TSPOS_MenuItems obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [MenuItemID] ";
                sql += ",[MenuCategoryID] ";
                sql += ",[MenuItemCode] ";
                sql += ",[Description] ";
                sql += ",[Price] ";
                sql += ",[IsTopLevel] ";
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
                sql += "FROM [dbo].[TSPOS_MenuItems] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - MenuItems.GetAllMenuItems");
            }

            return dtReturn;
        }

        public long InsertMenuItems(TSPOS_MenuItems obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@MenuItemID", obj.MenuItemID);
                dictio.Add("@MenuCategoryID", obj.MenuCategoryID);
                dictio.Add("@MenuItemCode", obj.MenuItemCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@Price", obj.Price);
                dictio.Add("@IsTopLevel", obj.IsTopLevel);
                dictio.Add("@XLocation", obj.XLocation);
                dictio.Add("@YLocation", obj.YLocation);
                dictio.Add("@SystemFontColor", obj.SystemFontColor);
                dictio.Add("@ImageSource", obj.ImageSource);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_MenuItems]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - MenuItems.InsertMenuItems");
            }
            return ReturnValue;
        }

        public long UpdateMenuItems(TSPOS_MenuItems obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@MenuItemID", obj.MenuItemID);
                dictio.Add("@MenuCategoryID", obj.MenuCategoryID);
                dictio.Add("@MenuItemCode", obj.MenuItemCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@Price", obj.Price);
                dictio.Add("@IsTopLevel", obj.IsTopLevel);
                dictio.Add("@XLocation", obj.XLocation);
                dictio.Add("@YLocation", obj.YLocation);
                dictio.Add("@SystemFontColor", obj.SystemFontColor);
                dictio.Add("@ImageSource", obj.ImageSource);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_MenuItems]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - MenuItems.UpdateMenuItems");
            }
            return ReturnValue;
        }

    }
}
