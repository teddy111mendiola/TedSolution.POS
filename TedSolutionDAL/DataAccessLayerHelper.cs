using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TedSolutionDAL
{
    public class DataAccessLayerHelper
    {
        string RootSystemLogPath = ConfigurationManager.AppSettings["RootSystemLogPath"].ToString();
        string DateFolderFormatter = ConfigurationManager.AppSettings["DateFolderFormatter"].ToString();

        public void ErrorLogs(Exception errorMessage, string moduleName)
        {
            try
            {
                string message = "-----------------------------------------------------------";
                message += Environment.NewLine;
                message += string.Format("[Date/Time]: {0}", DateTime.Now.ToString());
                message += Environment.NewLine;
                message += string.Format("[Module]: {0}", moduleName);
                message += Environment.NewLine;
                message += string.Format("[Message]: {0}", errorMessage.Message);
                message += Environment.NewLine;
                message += string.Format("[InnerMessage]: {0}", errorMessage.InnerException != null ? errorMessage.InnerException.Message : "");
                message += Environment.NewLine;
                message += string.Format("[StackTrace]: {0}", errorMessage.StackTrace);
                message += Environment.NewLine;
                message += string.Format("[Source]: {0}", errorMessage.Source);
                message += Environment.NewLine;
                message += string.Format("[TargetSite]: {0}", errorMessage.TargetSite.ToString());
                message += Environment.NewLine;
                message += "-----------------------------------------------------------";
                message += Environment.NewLine;

                //string errMsg = string.Format("{0}{1}{2}{3}{4}{5}{6}", url, Environment.NewLine, ex.InnerException != null ? ex.InnerException.Message : ex.Message, Environment.NewLine, ex.StackTrace, Environment.NewLine, ex.GetType().FullName);

                LogUpdate(message);
            }
            catch (Exception ex)
            {
                LogUpdate("Error getting Latest Server Error. " + ex);
            }
        }
        private void LogUpdate(string sMessage)
        {
            StreamWriter objSw = null;
            try
            {
                string dateFolder = DateTime.Now.ToString(DateFolderFormatter);
                string datePath = string.Format("{0}{1}", RootSystemLogPath, dateFolder);

                bool FolderIsExists = System.IO.Directory.Exists(datePath);

                if (!FolderIsExists)
                    System.IO.Directory.CreateDirectory(datePath);

                string sFilePath = string.Format(@"{0}\Error.log", datePath);

                // Use this to use only 1 file
                objSw = new StreamWriter(sFilePath, true);
                objSw.WriteLine(sMessage);

            }
            catch (Exception ex)
            {
                LogUpdate("Error -" + ex.Message);
            }
            finally
            {
                if (objSw != null)
                {
                    objSw.Flush();
                    objSw.Dispose();
                }
            }
        }
    }
}
