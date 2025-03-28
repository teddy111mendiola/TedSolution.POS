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
    public class Discounts_BLL
    {
        Discounts Discounts;
        BOLHelper BOLHelper;

        public DataTable GetDiscountByID(TSPOS_Discounts obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Discounts = new Discounts();
                dtReturn = Discounts.GetDiscountByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Discounts_BLL.GetDiscountByID");
            }
            return dtReturn;
        }

        public DataTable GetAllDiscount(TSPOS_Discounts obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Discounts = new Discounts();
                dtReturn = Discounts.GetAllDiscount(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Discounts_BLL.GetAllDiscount");
            }
            return dtReturn;
        }

        public long InsertDiscounts(TSPOS_Discounts obj)
        {
            long ReturnValue = 0;
            try
            {
                Discounts = new Discounts();
                ReturnValue = Discounts.InsertDiscounts(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Discounts_BLL.InsertDiscounts");
            }
            return ReturnValue;
        }

        public long UpdateDiscounts(TSPOS_Discounts obj)
        {
            long ReturnValue = 0;
            try
            {
                Discounts = new Discounts();
                ReturnValue = Discounts.UpdateDiscounts(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Discounts_BLL.UpdateDiscounts");
            }
            return ReturnValue;
        }
    }
}
