using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class Users
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetUserWithDuplicateCodes(TSPOS_Users obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [UserID] ";
                sql += ",[UserCode] ";
                sql += ",[LastName] ";
                sql += ",[FirstName] ";
                sql += ",[MiddleName] ";
                sql += ",[UserStatusID] ";
                sql += ",[DepartmentID] ";
                sql += ",[PositionID] ";
                sql += ",[AccessCode] ";
                sql += ",[SwipeCode] ";
                sql += ",[Birthday] ";
                sql += ",[Address] ";
                sql += ",[DateHired] ";
                sql += ",[ContactNumber] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_Users] ";
                sql += "WHERE UserID != " + obj.UserID + " ";
                sql += "AND (AccessCode ='" + obj.AccessCode + "' ";
                if (!string.IsNullOrEmpty(obj.SwipeCode))
                {
                    sql += "OR SwipeCode ='" + obj.SwipeCode + "' ";
                }
                sql += "OR UserCode = '" + obj.UserCode + "') ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Users.GetUserWithDuplicateCodes");
            }

            return dtReturn;
        }

        public DataTable GetUsersByAccessSwipeCode(TSPOS_Users obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [UserID] ";
                sql += ",[UserCode] ";
                sql += ",[LastName] ";
                sql += ",[FirstName] ";
                sql += ",[MiddleName] ";
                sql += ",[UserStatusID] ";
                sql += ",[DepartmentID] ";
                sql += ",[PositionID] ";
                sql += ",[AccessCode] ";
                sql += ",[SwipeCode] ";
                sql += ",[Birthday] ";
                sql += ",[Address] ";
                sql += ",[DateHired] ";
                sql += ",[ContactNumber] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_Users] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.UserID + " ";
                sql += "AND (AccessCode ='" + obj.AccessCode + "' ";
                sql += "OR SwipeCode ='" + obj.SwipeCode + "') ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Users.GetUsersByID");
            }

            return dtReturn;
        }

        public DataTable GetUsersByID(TSPOS_Users obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [UserID] ";
                sql += ",[UserCode] ";
                sql += ",[LastName] ";
                sql += ",[FirstName] ";
                sql += ",[MiddleName] ";
                sql += ",[UserStatusID] ";
                sql += ",[DepartmentID] ";
                sql += ",[PositionID] ";
                sql += ",[AccessCode] ";
                sql += ",[SwipeCode] ";
                sql += ",[Birthday] ";
                sql += ",[Address] ";
                sql += ",[DateHired] ";
                sql += ",[ContactNumber] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_Users] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.UserID + " ";
                sql += "AND UserID =" + obj.UserID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Users.GetUsersByID");
            }

            return dtReturn;
        }

        public DataTable GetAllUsers(TSPOS_Users obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [UserID] ";
                sql += ",[UserCode] ";
                sql += ",[LastName] ";
                sql += ",[FirstName] ";
                sql += ",[MiddleName] ";
                sql += ",[UserStatusID] ";
                sql += ",[DepartmentID] ";
                sql += ",[PositionID] ";
                sql += ",[AccessCode] ";
                sql += ",[SwipeCode] ";
                sql += ",[Birthday] ";
                sql += ",[Address] ";
                sql += ",[DateHired] ";
                sql += ",[ContactNumber] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_Users] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.UserID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Users.GetAllUsers");
            }

            return dtReturn;
        }

        public long InsertUsers(TSPOS_Users obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();
                dictio.Add("@UserID", obj.UserID);
                dictio.Add("@UserCode", obj.UserCode);
                dictio.Add("@LastName", obj.LastName);
                dictio.Add("@FirstName", obj.FirstName);
                dictio.Add("@MiddleName", obj.MiddleName);
                dictio.Add("@UserStatusID", obj.UserStatusID);
                dictio.Add("@DepartmentID", obj.DepartmentID);
                dictio.Add("@PositionID", obj.PositionID);
                dictio.Add("@AccessCode", obj.AccessCode);
                dictio.Add("@SwipeCode", obj.SwipeCode);
                dictio.Add("@Birthday", obj.Birthday);
                dictio.Add("@Address", obj.Address);
                dictio.Add("@DateHired", obj.DateHired);
                dictio.Add("@ContactNumber", obj.ContactNumber);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_Users]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Users.InsertUsers");
            }
            return ReturnValue;
        }

        public long UpdateUsers(TSPOS_Users obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();
                dictio.Add("@UserID", obj.UserID);
                dictio.Add("@UserCode", obj.UserCode);
                dictio.Add("@LastName", obj.LastName);
                dictio.Add("@FirstName", obj.FirstName);
                dictio.Add("@MiddleName", obj.MiddleName);
                dictio.Add("@UserStatusID", obj.UserStatusID);
                dictio.Add("@DepartmentID", obj.DepartmentID);
                dictio.Add("@PositionID", obj.PositionID);
                dictio.Add("@AccessCode", obj.AccessCode);
                dictio.Add("@SwipeCode", obj.SwipeCode);
                dictio.Add("@Birthday", obj.Birthday);
                dictio.Add("@Address", obj.Address);
                dictio.Add("@DateHired", obj.DateHired);
                dictio.Add("@ContactNumber", obj.ContactNumber);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_Users]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Users.UpdateUsers");
            }
            return ReturnValue;
        }


    }
}
