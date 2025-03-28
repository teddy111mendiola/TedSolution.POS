using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class UserRoles
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetUserRolesByID(TSPOS_UserRoles obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();
                sql = "SELECT TOP 500 [UserRoleID] ";
                sql += ",[UserID] ";
                sql += ",[RoleID] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_UserRoles] ";
                sql += "WHERE IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND IsActive =" + obj.IsActive + " ";
                sql += "AND UserRoleID =" + obj.UserRoleID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - UserRoles.GetUserRolesByID");
            }

            return dtReturn;
        }

        public DataTable GetAllUserRoles(TSPOS_UserRoles obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();
                sql = "SELECT TOP 500 [UserRoleID] ";
                sql += ",[UserID] ";
                sql += ",[RoleID] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_UserRoles] ";
                sql += "WHERE IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND IsActive =" + obj.IsActive + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - UserRoles.GetAllUserRoles");
            }

            return dtReturn;
        }

        public long InsertUserRoles(TSPOS_UserRoles obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();
                dictio.Add("@UserRoleID", obj.UserRoleID);
                dictio.Add("@UserID", obj.UserID);
                dictio.Add("@RoleID", obj.RoleID);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_UserRoles]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - UserRoles.InsertUserRoles");
            }
            return ReturnValue;
        }

        public long UpdateUserRoles(TSPOS_UserRoles obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();
                dictio.Add("@UserRoleID", obj.UserRoleID);
                dictio.Add("@UserID", obj.UserID);
                dictio.Add("@RoleID", obj.RoleID);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_UserRoles]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - UserRoles.UpdateUserRoles");
            }
            return ReturnValue;
        }
    }
}
