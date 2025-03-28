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
    public class MenuCategories_BLL
    {
        MenuCategories MenuCategories;
        BOLHelper BOLHelper;

        public DataTable GetMenuCategoriesByDescription(TSPOS_MenuCategories obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                MenuCategories = new MenuCategories();
                dtReturn = MenuCategories.GetMenuCategoriesByDescription(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuCategories_BLL.GetMenuCategoriesByDescription");
            }

            return dtReturn;
        }

        public DataTable GetMenuCategoriesByID(TSPOS_MenuCategories obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                MenuCategories = new MenuCategories();
                dtReturn = MenuCategories.GetMenuCategoriesByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuCategories_BLL.GetMenuCategoriesByID");
            }
            return dtReturn;
        }

        public DataTable GetAllMenuCategories(TSPOS_MenuCategories obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                MenuCategories = new MenuCategories();
                dtReturn = MenuCategories.GetAllMenuCategories(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuCategories_BLL.GetAllMenuCategories");
            }
            return dtReturn;
        }

        public long InsertMenuCategories(TSPOS_MenuCategories obj)
        {
            long ReturnValue = 0;
            try
            {
                MenuCategories = new MenuCategories();
                ReturnValue = MenuCategories.InsertMenuCategories(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuCategories_BLL.InsertMenuCategories");
            }
            return ReturnValue;
        }

        public long UpdateMenuCategories(TSPOS_MenuCategories obj)
        {
            long ReturnValue = 0;
            try
            {
                MenuCategories = new MenuCategories();
                ReturnValue = MenuCategories.UpdateMenuCategories(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuCategories_BLL.UpdateMenuCategories");
            }
            return ReturnValue;
        }
    }
}
