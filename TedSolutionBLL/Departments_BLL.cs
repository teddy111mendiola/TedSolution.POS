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
    public class Departments_BLL
    {
        Departments Departments;
        BOLHelper BOLHelper;

        public DataTable GetDepartmentByID(TSPOS_Departments obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Departments = new Departments();
                dtReturn = Departments.GetDepartmentByID(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Departments_BLL.GetDepartmentByID");
            }
            return dtReturn;
        }

        public DataTable GetAllDepartments(TSPOS_Departments obj)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                Departments = new Departments();
                dtReturn = Departments.GetAllDepartments(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Departments_BLL.GetAllDepartments");
            }
            return dtReturn;
        }

        public long InsertDepartments(TSPOS_Departments obj)
        {
            long ReturnValue = 0;
            try
            {
                Departments = new Departments();
                ReturnValue = Departments.InsertDepartments(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Departments_BLL.InsertDepartments");
            }
            return ReturnValue;
        }

        public long UpdateDepartments(TSPOS_Departments obj)
        {
            long ReturnValue = 0;
            try
            {
                Departments = new Departments();
                ReturnValue = Departments.UpdateDepartments(obj);
            }
            catch (Exception ex)
            {
                BOLHelper = new BOLHelper();
                BOLHelper.ErrorLogs(ex, "TedSolutionBLL - Departments_BLL.UpdateDepartments");
            }
            return ReturnValue;
        }
    }
}
