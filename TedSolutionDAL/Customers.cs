using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class Customers
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetCustomerByID(TSPOS_Customers obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [CustomerID] ";
                sql += ",[CustomerCode] ";
                sql += ",[LastName] ";
                sql += ",[FirstName] ";
                sql += ",[MiddleName] ";
                sql += ",[CustomerTypeID] ";
                sql += ",[Birthday] ";
                sql += ",[Address] ";
                sql += ",[ContactNumber] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_Customers] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND CustomerID =" + obj.CustomerID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Customers.GetCustomerByID");
            }

            return dtReturn;
        }

        public DataTable GetAllCustomers(TSPOS_Customers obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [CustomerID] ";
                sql += ",[CustomerCode] ";
                sql += ",[LastName] ";
                sql += ",[FirstName] ";
                sql += ",[MiddleName] ";
                sql += ",[CustomerTypeID] ";
                sql += ",[Birthday] ";
                sql += ",[Address] ";
                sql += ",[ContactNumber] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_Customers] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Customers.GetAllCustomers");
            }

            return dtReturn;
        }

        public long InsertCustomers(TSPOS_Customers obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@CustomerID", obj.CustomerID);
                dictio.Add("@CustomerCode", obj.CustomerCode);
                dictio.Add("@LastName", obj.LastName);
                dictio.Add("@FirstName", obj.FirstName);
                dictio.Add("@MiddleName", obj.MiddleName);
                dictio.Add("@CustomerTypeID", obj.CustomerTypeID);
                dictio.Add("@Birthday", obj.Birthday);
                dictio.Add("@Address", obj.Address);
                dictio.Add("@ContactNumber", obj.ContactNumber);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_Customers]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Customers.InsertCustomers");
            }
            return ReturnValue;
        }

        public long UpdateCustomers(TSPOS_Customers obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@CustomerID", obj.CustomerID);
                dictio.Add("@CustomerCode", obj.CustomerCode);
                dictio.Add("@LastName", obj.LastName);
                dictio.Add("@FirstName", obj.FirstName);
                dictio.Add("@MiddleName", obj.MiddleName);
                dictio.Add("@CustomerTypeID", obj.CustomerTypeID);
                dictio.Add("@Birthday", obj.Birthday);
                dictio.Add("@Address", obj.Address);
                dictio.Add("@ContactNumber", obj.ContactNumber);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_Customers]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Customers.UpdateCustomers");
            }
            return ReturnValue;
        }
    }
}
