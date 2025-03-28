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
    public class DiscountTypes_BLL
    {
        DiscountTypes DiscountTypes;
        BOLHelper BOLHelper;

        public DataTable GetDiscountTypeByID(TSPOS_DiscountTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                DiscountTypes = new DiscountTypes();
                dtReturn = DiscountTypes.GetDiscountTypeByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - DiscountTypes_BLL.GetDiscountTypeByID");
            }
            return dtReturn;
        }

        public DataTable GetAllDiscountType(TSPOS_DiscountTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                DiscountTypes = new DiscountTypes();
                dtReturn = DiscountTypes.GetAllDiscountType(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - DiscountTypes_BLL.GetAllDiscountType");
            }
            return dtReturn;
        }

        public long InsertDiscountTypes(TSPOS_DiscountTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                DiscountTypes = new DiscountTypes();
                ReturnValue = DiscountTypes.InsertDiscountTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - DiscountTypes_BLL.InsertDiscountTypes");
            }
            return ReturnValue;
        }

        public long UpdateDiscountTypes(TSPOS_DiscountTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                DiscountTypes = new DiscountTypes();
                ReturnValue = DiscountTypes.UpdateDiscountTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - DiscountTypes_BLL.UpdateDiscountTypes");
            }
            return ReturnValue;
        }
    }
}
