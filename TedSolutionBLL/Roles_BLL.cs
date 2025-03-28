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
    public class Roles_BLL
    {
        Roles Roles;
        BOLHelper BOLHelper;

        public DataTable GetRoleByID(TSPOS_Roles obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Roles = new Roles();
                dtReturn = Roles.GetRoleByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Roles_BLL.GetRoleByID");
            }
            return dtReturn;
        }

        public DataTable GetAllRoles(TSPOS_Roles obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Roles = new Roles();
                dtReturn = Roles.GetAllRoles(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Roles_BLL.GetAllRoles");
            }
            return dtReturn;
        }

        public long InsertRoles(TSPOS_Roles obj)
        {
            long ReturnValue = 0;
            try
            {
                Roles = new Roles();
                ReturnValue = Roles.InsertRoles(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Roles_BLL.InsertRoles");
            }
            return ReturnValue;
        }

        public long UpdateRoles(TSPOS_Roles obj)
        {
            long ReturnValue = 0;
            try
            {
                Roles = new Roles();
                ReturnValue = Roles.UpdateRoles(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Roles_BLL.UpdateRoles");
            }
            return ReturnValue;
        }
    }
}
