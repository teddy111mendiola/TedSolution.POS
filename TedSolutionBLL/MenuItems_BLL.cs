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
    public class MenuItems_BLL
    {
        MenuItems MenuItems;
        BOLHelper BOLHelper;

        public DataTable GetMenuItemByMenuCategoryID(TSPOS_MenuItems obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                MenuItems = new MenuItems();
                dtReturn = MenuItems.GetMenuItemByMenuCategoryID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuItems_BLL.GetMenuItemByMenuCategoryID");
            }
            return dtReturn;
        }


        public DataTable GetMenuItemByID(TSPOS_MenuItems obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                MenuItems = new MenuItems();
                dtReturn = MenuItems.GetMenuItemByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuItems_BLL.GetMenuItemByID");
            }
            return dtReturn;
        }

        public DataTable GetAllMenuItems(TSPOS_MenuItems obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                MenuItems = new MenuItems();
                dtReturn = MenuItems.GetAllMenuItems(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuItems_BLL.GetAllMenuItems");
            }
            return dtReturn;
        }

        public long InsertMenuItems(TSPOS_MenuItems obj)
        {
            long ReturnValue = 0;
            try
            {
                MenuItems = new MenuItems();
                ReturnValue = MenuItems.InsertMenuItems(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuItems_BLL.InsertMenuItems");
            }
            return ReturnValue;
        }

        public long UpdateMenuItems(TSPOS_MenuItems obj)
        {
            long ReturnValue = 0;
            try
            {
                MenuItems = new MenuItems();
                ReturnValue = MenuItems.UpdateMenuItems(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuItems_BLL.UpdateMenuItems");
            }
            return ReturnValue;
        }
    }
}
