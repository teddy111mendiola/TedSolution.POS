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
    public class Terminals_BLL
    {
        Terminals terminals;
        BOLHelper BOLHelper;

        public DataTable GetTerminalByTerminalCode(TSPOS_Terminals obj)
        {
            DataTable ReturnValue = new DataTable();
            try
            {
                terminals = new Terminals();
                ReturnValue = terminals.GetTerminalByTerminalCode(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Terminals_BLL.GetTerminalByTerminalCode");
            }

            return ReturnValue;
        }

        public DataTable GetTerminalByID(TSPOS_Terminals obj)
        {
            DataTable ReturnValue = new DataTable();
            try
            {
                terminals = new Terminals();
                ReturnValue = terminals.GetTerminalByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Terminals_BLL.GetTerminalByID");
            }

            return ReturnValue;
        }

        public DataTable GetAllTerminals(TSPOS_Terminals obj)
        {
            DataTable ReturnValue = new DataTable();
            try
            {
                terminals = new Terminals();
                ReturnValue = terminals.GetAllTerminals(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Terminals_BLL.GetAllTerminals");
            }

            return ReturnValue;
        }

        public long InsertTerminals(TSPOS_Terminals obj)
        {
            long ReturnValue = 0;
            try
            {
                terminals = new Terminals();
                ReturnValue = terminals.InsertTerminals(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Terminals_BLL.InsertTerminals");
            }
            return ReturnValue;
        }

        public long UpdateTerminals(TSPOS_Terminals obj)
        {
            long ReturnValue = 0;
            try
            {
                terminals = new Terminals();
                ReturnValue = terminals.UpdateTerminals(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Terminals_BLL.UpdateTerminals");
            }
            return ReturnValue;
        }
    }
}
