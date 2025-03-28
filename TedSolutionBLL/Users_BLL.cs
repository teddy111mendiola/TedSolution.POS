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
    public class Users_BLL
    {
        Users users;
        BOLHelper BOLHelper;

        public DataTable GetUserWithDuplicateCodes(TSPOS_Users obj)
        {
            DataTable ReturnValue = new DataTable();
            try
            {
                users = new Users();
                ReturnValue = users.GetUserWithDuplicateCodes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Users_BLL.GetUserWithDuplicateCodes");
            }

            return ReturnValue;
        }

        public DataTable GetUsersByAccessSwipeCode(TSPOS_Users obj)
        {
            DataTable ReturnValue = new DataTable();
            try
            {
                users = new Users();
                ReturnValue = users.GetUsersByAccessSwipeCode(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Users_BLL.GetUsersByAccessSwipeCode");
            }

            return ReturnValue;
        }
        
        public DataTable GetUsersByID(TSPOS_Users obj)
        {
            DataTable ReturnValue = new DataTable();
            try
            {
                users = new Users();
                ReturnValue = users.GetUsersByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Users_BLL.GetUserRolesByID");
            }

            return ReturnValue;
        }

        public DataTable GetAllUsers(TSPOS_Users obj)
        {
            DataTable ReturnValue = new DataTable();
            try
            {
                users = new Users();
                ReturnValue = users.GetAllUsers(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Users_BLL.GetUserRolesByID");
            }
            return ReturnValue;
        }

        public long InsertUsers(TSPOS_Users obj)
        {
            long ReturnValue = 0;
            try
            {
                users = new Users();
                ReturnValue = users.InsertUsers(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Users_BLL.InsertUsers");
            }
            return ReturnValue;
        }

        public long UpdateUsers(TSPOS_Users obj)
        {
            long ReturnValue = 0;
            try
            {
                users = new Users();
                ReturnValue = users.UpdateUsers(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Users_BLL.UpdateUsers");
            }
            return ReturnValue;
        }
    }
}
