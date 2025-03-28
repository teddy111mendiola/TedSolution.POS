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
    public class UserStatus_BLL
    {
        UserStatus userStatus;
        BOLHelper BOLHelper;
        public DataTable GetUserStatusByID(TSPOS_UserStatus obj)
        {
            DataTable ReturnValue = new DataTable();
            try
            {
                userStatus = new UserStatus();
                ReturnValue = userStatus.GetUserStatusByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - UserStatus_BLL.GetUserStatusByID");
            }
            return ReturnValue;
        }

        public DataTable GetAllUserStatus(TSPOS_UserStatus obj)
        {
            DataTable ReturnValue = new DataTable();
            try
            {
                userStatus = new UserStatus();
                ReturnValue = userStatus.getAllUserStatus(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - UserStatus_BLL.GetAllUserStatus");
            }
            return ReturnValue;
        }

        public long InsertUserStatus(TSPOS_UserStatus obj)
        {
            long ReturnValue = 0;
            try
            {
                userStatus = new UserStatus();
                ReturnValue = userStatus.InsertUserStatus(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - UserStatus_BLL.InsertUserStatus");
            }

            return ReturnValue;
        }

        public long UpdateUserStatus(TSPOS_UserStatus obj)
        {
            long ReturnValue = 0;
            try
            {
                userStatus = new UserStatus();
                ReturnValue = userStatus.UpdateUserStatus(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - UserStatus_BLL.UpdateUserStatus");
            }
            return ReturnValue;
        }
    }
}
