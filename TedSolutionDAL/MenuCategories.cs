using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class MenuCategories
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetMenuCategoriesByDescription(TSPOS_MenuCategories obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [MenuCategoryID] ";
                sql += ",[MenuCategoryCode] ";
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
                sql += "FROM [dbo].[TSPOS_MenuCategories] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND Description ='" + obj.Description + "' ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - MenuCategories.GetMenuCategoriesByDescription");
            }

            return dtReturn;
        }

        public DataTable GetMenuCategoriesByID(TSPOS_MenuCategories obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [MenuCategoryID] ";
                sql += ",[MenuCategoryCode] ";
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
                sql += "FROM [dbo].[TSPOS_MenuCategories] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - MenuCategories.GetMenuCategoriesByID");
            }

            return dtReturn;
        }

        public DataTable GetAllMenuCategories(TSPOS_MenuCategories obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [MenuCategoryID] ";
                sql += ",[MenuCategoryCode] ";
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
                sql += "FROM [dbo].[TSPOS_MenuCategories] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - MenuCategories.GetAllMenuCategories");
            }

            return dtReturn;
        }

        public long InsertMenuCategories(TSPOS_MenuCategories obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@MenuCategoryID", obj.MenuCategoryID);
                dictio.Add("@MenuCategoryCode", obj.MenuCategoryCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@XLocation", obj.XLocation);
                dictio.Add("@YLocation", obj.YLocation);
                dictio.Add("@SystemFontColor", obj.SystemFontColor);
                dictio.Add("@ImageSource", obj.ImageSource);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_MenuCategories]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - MenuCategories.InsertMenuCategories");
            }
            return ReturnValue;
        }

        public long UpdateMenuCategories(TSPOS_MenuCategories obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@MenuCategoryID", obj.MenuCategoryID);
                dictio.Add("@MenuCategoryCode", obj.MenuCategoryCode);
                dictio.Add("@Description", obj.Description);
                dictio.Add("@XLocation", obj.XLocation);
                dictio.Add("@YLocation", obj.YLocation);
                dictio.Add("@SystemFontColor", obj.SystemFontColor);
                dictio.Add("@ImageSource", obj.ImageSource);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_MenuCategories]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - MenuCategories.UpdateMenuCategories");
            }
            return ReturnValue;
        }
    }
}
