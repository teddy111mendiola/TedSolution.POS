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
    public class MenuItemTopLevels_BLL
    {
        MenuItemTopLevels MenuItemTopLevels;
        BOLHelper BOLHelper;


        public DataTable GetMenuItemTopLevelByID(TSPOS_MenuItemTopLevels obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                MenuItemTopLevels = new MenuItemTopLevels();
                dtReturn = MenuItemTopLevels.GetMenuItemTopLevelByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuItemTopLevels_BLL.GetMenuItemTopLevelByID");
            }
            return dtReturn;
        }

        public DataTable GetAllMenuItemTops(TSPOS_MenuItemTopLevels obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                MenuItemTopLevels = new MenuItemTopLevels();
                dtReturn = MenuItemTopLevels.GetAllMenuItemTops(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuItemTopLevels_BLL.GetAllMenuItemTops");
            }
            return dtReturn;
        }

        public long InsertMenuItemTopLevels(TSPOS_MenuItemTopLevels obj)
        {
            long ReturnValue = 0;
            try
            {
                MenuItemTopLevels = new MenuItemTopLevels();
                ReturnValue = MenuItemTopLevels.InsertMenuItemTopLevels(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuItemTopLevels_BLL.InsertMenuItemTopLevels");
            }
            return ReturnValue;
        }

        public long UpdateMenuItemTopLevels(TSPOS_MenuItemTopLevels obj)
        {
            long ReturnValue = 0;
            try
            {
                MenuItemTopLevels = new MenuItemTopLevels();
                ReturnValue = MenuItemTopLevels.UpdateMenuItemTopLevels(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuItemTopLevels_BLL.UpdateMenuItemTopLevels");
            }
            return ReturnValue;
        }
    }
}
