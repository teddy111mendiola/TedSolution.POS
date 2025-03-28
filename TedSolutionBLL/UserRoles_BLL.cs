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
    public class UserRoles_BLL
    {
        UserRoles userRoles;
        BOLHelper BOLHelper;

        public DataTable GetUserRolesByID(TSPOS_UserRoles obj)
        {
            DataTable ReturnValue = new DataTable();
            try
            {
                userRoles = new UserRoles();
                ReturnValue = userRoles.GetUserRolesByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - UserRoles_BLL.GetUserStatusByID");
            }
            return ReturnValue;
        }

        public DataTable GetAllUserRoles(TSPOS_UserRoles obj)
        {
            DataTable ReturnValue = new DataTable();
            try
            {
                userRoles = new UserRoles();
                ReturnValue = userRoles.GetAllUserRoles(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - UserRoles_BLL.GetUserStatusByID");
            }
            return ReturnValue;
        }

        public long InsertUserRoles(TSPOS_UserRoles obj)
        {
            long ReturnValue = 0;
            try
            {
                userRoles = new UserRoles();
                ReturnValue = userRoles.InsertUserRoles(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - UserRoles_BLL.InsertUserRoles");
            }
            return ReturnValue;
        }

        public long UpdateUserRoles(TSPOS_UserRoles obj)
        {
            long ReturnValue = 0;
            try
            {
                userRoles = new UserRoles();
                ReturnValue = userRoles.UpdateUserRoles(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - UserRoles_BLL.UpdateUserRoles");
            }
            return ReturnValue;
        }
    }
}
