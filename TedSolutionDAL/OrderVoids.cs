using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class OrderVoids
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetOrderVoidByID(TSPOS_OrderVoids obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [OrderVoidID] ";
                sql += ",[OrderVoidDateTime] ";
                sql += ",[OrderDetailID] ";
                sql += ",[TotalVoidAmount] ";
                sql += ",[Remarks] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_OrderVoids] ";
                sql += "WHERE IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND OrderVoidID =" + obj.OrderVoidID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderVoids.GetOrderVoidByID");
            }

            return dtReturn;
        }

        public DataTable GetAllOrderVoids(TSPOS_OrderVoids obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();


                sql = "SELECT TOP 500 [OrderVoidID] ";
                sql += ",[OrderVoidDateTime] ";
                sql += ",[OrderDetailID] ";
                sql += ",[TotalVoidAmount] ";
                sql += ",[Remarks] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_OrderVoids] ";
                sql += "WHERE IsDeleted =" + obj.IsDeleted + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderVoids.GetAllOrderVoids");
            }

            return dtReturn;
        }

        public long InsertOrderVoids(TSPOS_OrderVoids obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@OrderVoidID", obj.OrderVoidID);
                dictio.Add("@OrderVoidDateTime", obj.OrderVoidDateTime);
                dictio.Add("@OrderDetailID", obj.OrderDetailID);
                dictio.Add("@TotalVoidAmount", obj.TotalVoidAmount);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_OrderVoids]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderVoids.InsertOrderVoids");
            }
            return ReturnValue;
        }

        public long UpdateOrderVoids(TSPOS_OrderVoids obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@OrderVoidID", obj.OrderVoidID);
                dictio.Add("@OrderVoidDateTime", obj.OrderVoidDateTime);
                dictio.Add("@OrderDetailID", obj.OrderDetailID);
                dictio.Add("@TotalVoidAmount", obj.TotalVoidAmount);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_OrderVoids]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - OrderVoids.UpdateOrderVoids");
            }
            return ReturnValue;
        }
    }
}
