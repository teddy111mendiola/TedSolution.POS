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
    public class PaymentTypes_BLL
    {
        PaymentTypes PaymentTypes;
        BOLHelper BOLHelper;

        public DataTable GetPaymentTypeByID(TSPOS_PaymentTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                PaymentTypes = new PaymentTypes();
                dtReturn = PaymentTypes.GetPaymentTypeByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - PaymentTypes_BLL.GetPaymentTypeByID");
            }
            return dtReturn;
        }

        public DataTable GetAllPaymentTypes(TSPOS_PaymentTypes obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                PaymentTypes = new PaymentTypes();
                dtReturn = PaymentTypes.GetAllPaymentTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - PaymentTypes_BLL.GetAllPaymentTypes");
            }
            return dtReturn;
        }

        public long InsertPaymentTypes(TSPOS_PaymentTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                PaymentTypes = new PaymentTypes();
                ReturnValue = PaymentTypes.InsertPaymentTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - PaymentTypes_BLL.InsertPaymentTypes");
            }
            return ReturnValue;
        }

        public long UpdatePaymentTypes(TSPOS_PaymentTypes obj)
        {
            long ReturnValue = 0;
            try
            {
                PaymentTypes = new PaymentTypes();
                ReturnValue = PaymentTypes.UpdatePaymentTypes(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - PaymentTypes_BLL.UpdatePaymentTypes");
            }
            return ReturnValue;
        }
    }
}
