using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TedSolutionBOL;
namespace TedSolutionDAL
{
    public class Receipts
    {
        DataAccessLayerHelper DALHelper;
        Dictionary<string, object> dictio;
        SQLManager sqlManager;
        DataTable dtResult;
        string sql;
        string returnValue;

        public DataTable GetReceiptByID(TSPOS_Receipts obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [ReceiptID] ";
                sql += ",[ReceiptCode] ";
                sql += ",[ReceiptLogo] ";
                sql += ",[ReceiptFontType] ";
                sql += ",[ReceiptHeader] ";
                sql += ",[ReceiptHeaderFontSize] ";
                sql += ",[ReceiptBodyFontSize] ";
                sql += ",[ReceiptFooter] ";
                sql += ",[ReceiptFooterFontSize] ";
                sql += ",[ReceiptTypeID] ";
                sql += ",[PromoID] ";
                sql += ",[AdvertisementID] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_Receipts] ";
                sql += "WHERE IsActive =" + obj.IsActive + " ";
                sql += "AND IsDeleted =" + obj.IsDeleted + " ";
                sql += "AND ReceiptID =" + obj.ReceiptID + " ";
                dtResult = sqlManager.GetDataBySQLString(sql);
                if (dtResult.Rows.Count != 0)
                {
                    dtReturn = dtResult;
                }
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Receipts.GetReceiptByID");
            }

            return dtReturn;
        }
        public DataTable GetAllReceipts(TSPOS_Receipts obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                dtResult = new DataTable();
                sqlManager = new SQLManager();

                sql = "SELECT TOP 500 [ReceiptID] ";
                sql += ",[ReceiptCode] ";
                sql += ",[ReceiptLogo] ";
                sql += ",[ReceiptFontType] ";
                sql += ",[ReceiptHeader] ";
                sql += ",[ReceiptHeaderFontSize] ";
                sql += ",[ReceiptBodyFontSize] ";
                sql += ",[ReceiptFooter] ";
                sql += ",[ReceiptFooterFontSize] ";
                sql += ",[ReceiptTypeID] ";
                sql += ",[PromoID] ";
                sql += ",[AdvertisementID] ";
                sql += ",[Remarks] ";
                sql += ",[IsActive] ";
                sql += ",[IsDeleted] ";
                sql += ",[CreatedBy] ";
                sql += ",[CreatedOn] ";
                sql += ",[ModifiedBy] ";
                sql += ",[ModifiedOn] ";
                sql += "FROM [dbo].[TSPOS_Receipts] ";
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
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Receipts.GetAllReceipts");
            }

            return dtReturn;
        }

        public long InsertReceipts(TSPOS_Receipts obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@ReceiptID", obj.ReceiptID);
                dictio.Add("@ReceiptCode", obj.ReceiptCode);
                dictio.Add("@ReceiptLogo", obj.ReceiptLogo);
                dictio.Add("@ReceiptFontType", obj.ReceiptFontType);
                dictio.Add("@ReceiptHeader", obj.ReceiptHeader);
                dictio.Add("@ReceiptHeaderFontSize", obj.ReceiptHeaderFontSize);
                dictio.Add("@ReceiptBodyFontSize", obj.ReceiptHeaderFontSize);
                dictio.Add("@ReceiptFooter", obj.ReceiptFooter);
                dictio.Add("@ReceiptFooterFontSize", obj.ReceiptFooterFontSize);
                dictio.Add("@ReceiptTypeID", obj.ReceiptTypeID);
                dictio.Add("@PromoID", obj.PromoID);
                dictio.Add("@AdvertisementID", obj.AdvertisementID);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.CreatedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_Receipts]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Receipts.InsertReceipts");
            }
            return ReturnValue;
        }

        public long UpdateReceipts(TSPOS_Receipts obj)
        {
            long ReturnValue = 0;
            try
            {
                sqlManager = new SQLManager();
                dictio = new Dictionary<string, object>();

                dictio.Add("@ReceiptID", obj.ReceiptID);
                dictio.Add("@ReceiptCode", obj.ReceiptCode);
                dictio.Add("@ReceiptLogo", obj.ReceiptLogo);
                dictio.Add("@ReceiptFontType", obj.ReceiptFontType);
                dictio.Add("@ReceiptHeader", obj.ReceiptHeader);
                dictio.Add("@ReceiptHeaderFontSize", obj.ReceiptHeaderFontSize);
                dictio.Add("@ReceiptBodyFontSize", obj.ReceiptHeaderFontSize);
                dictio.Add("@ReceiptFooter", obj.ReceiptFooter);
                dictio.Add("@ReceiptFooterFontSize", obj.ReceiptFooterFontSize);
                dictio.Add("@ReceiptTypeID", obj.ReceiptTypeID);
                dictio.Add("@PromoID", obj.PromoID);
                dictio.Add("@AdvertisementID", obj.AdvertisementID);
                dictio.Add("@Remarks", obj.Remarks);
                dictio.Add("@IsActive", obj.IsActive);
                dictio.Add("@IsDeleted", obj.IsDeleted);
                dictio.Add("@CurrentUserID", obj.ModifiedBy);
                ReturnValue = sqlManager.InsertDataByStoredProcedure("[dbo].[InsertUpdate_Receipts]", dictio);
            }
            catch (Exception ex)
            {
                DALHelper = new DataAccessLayerHelper();
                DALHelper.ErrorLogs(ex, "TedSolutionDAL - Receipts.UpdateReceipts");
            }
            return ReturnValue;
        }
    }
}
