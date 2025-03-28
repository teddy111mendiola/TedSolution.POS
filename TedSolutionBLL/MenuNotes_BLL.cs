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
    public class MenuNotes_BLL
    {
        MenuNotes MenuNotes;
        BOLHelper BOLHelper;

        public DataTable GetMenuNotesByID(TSPOS_MenuNotes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                MenuNotes = new MenuNotes();
                dtReturn = MenuNotes.GetMenuNotesByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuNotes_BLL.GetMenuNotesByID");
            }
            return dtReturn;
        }

        public DataTable GetAllMenuNotes(TSPOS_MenuNotes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                MenuNotes = new MenuNotes();
                dtReturn = MenuNotes.GetAllMenuNotes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuNotes_BLL.GetAllMenuNotes");
            }
            return dtReturn;
        }

        public long InsertMenuNotes(TSPOS_MenuNotes obj)
        {
            long ReturnValue = 0;
            try
            {
                MenuNotes = new MenuNotes();
                ReturnValue = MenuNotes.InsertMenuNotes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuNotes_BLL.InsertMenuNotes");
            }
            return ReturnValue;
        }

        public long UpdateMenuNotes(TSPOS_MenuNotes obj)
        {
            long ReturnValue = 0;
            try
            {
                MenuNotes = new MenuNotes();
                ReturnValue = MenuNotes.UpdateMenuNotes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - MenuNotes_BLL.UpdateMenuNotes");
            }
            return ReturnValue;
        }
    }
}
