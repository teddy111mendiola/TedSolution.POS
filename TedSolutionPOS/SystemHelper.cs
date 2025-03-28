using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace TedSolutionPOS
{
    public class SystemHelper
    {
        private string susi = "TedSolutions";
        private byte[] apat = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 };
        private int sukatNgBloke = 128;

        string RootSystemLogPath = ConfigurationManager.AppSettings["RootSystemLogPath"].ToString();
        string DateFolderFormatter = ConfigurationManager.AppSettings["DateFolderFormatter"].ToString();
        
        public static string AccessCodeType { get; set; }
        public static long CurrentUserID { get; set; }
        public static string CurrentUserCode { get; set; }
        public static string CurrentUserFullname { get; set; }
        public static long StoreStationID { get; set; }
        public static string StoreStationCode { get; set; }
        public static long TerminalID { get; set; }
        public static string TerminalCode { get; set; }
        public static int AccessUserLevel { get; set; }
        public static long RegisterCashierID { get; set; }
        //reference for date globalization
        System.Globalization.CultureInfo culture = new System.Globalization.CultureInfo("en-GB");

        public string IbahinAngSalita(string lihimNaSalita)
        {
            string returnValue;
            try 
            {
                byte[] bytes = Encoding.Unicode.GetBytes(lihimNaSalita);
                //Encrypt
                SymmetricAlgorithm crypt = Aes.Create();
                HashAlgorithm hash = MD5.Create();
                crypt.BlockSize = sukatNgBloke;
                crypt.Key = hash.ComputeHash(Encoding.Unicode.GetBytes(susi));
                crypt.IV = apat;

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream =
                       new CryptoStream(memoryStream, crypt.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(bytes, 0, bytes.Length);
                    }

                    returnValue = Convert.ToBase64String(memoryStream.ToArray());
                }
            }
            catch (Exception ex)
            {
                ErrorLogs(ex, "TedSolutionPOS - SystemHelper.IbahinAngSalita");

                throw ex;
            }
            return returnValue;
        }

        public string IbalikAngSalita(string lihimNaSalita)
        {
            string returnValue;
            try
            {
                byte[] bytes = Convert.FromBase64String(lihimNaSalita);
                SymmetricAlgorithm crypt = Aes.Create();
                HashAlgorithm hash = MD5.Create();
                crypt.Key = hash.ComputeHash(Encoding.Unicode.GetBytes(susi));
                crypt.IV = apat;

                using (MemoryStream memoryStream = new MemoryStream(bytes))
                {
                    using (CryptoStream cryptoStream =
                       new CryptoStream(memoryStream, crypt.CreateDecryptor(), CryptoStreamMode.Read))
                    {
                        byte[] decryptedBytes = new byte[bytes.Length];
                        cryptoStream.Read(decryptedBytes, 0, decryptedBytes.Length);
                        returnValue = Encoding.Unicode.GetString(decryptedBytes);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogs(ex, "TedSolutionPOS - SystemHelper.IbalikAngSalita");
                throw ex;
            }
            return returnValue;
        }

        public void ErrorMessage(string Message)
        {
            MessageBox.Show(Message, "TedSolutionPOS - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void InformationMessage(string Message)
        {
            MessageBox.Show(Message, "TedSolutionPOS - Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void ValidationMessage(string Message)
        {
            MessageBox.Show(Message, "TedSolutionPOS - Validation", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }

        public bool ObjectIsEmpty(Control Cntrl)
        {

            if (Cntrl is TextBox)
            {
                if (Cntrl.Text == "")
                {
                    ValidationMessage("Please Input : " + Cntrl.Tag);
                    return true;
                }
            }

            else if (Cntrl is Label)
            {
                if (Cntrl.Text == "")
                {
                    ValidationMessage("Please Input : " + Cntrl.Tag);
                    return true;
                }

            }

            else if (Cntrl is ComboBox)
            {
                if (Cntrl.Text == "")
                {
                    ValidationMessage("Please Select : " + Cntrl.Tag);
                    return true;
                }

            }
            return false;
        }

        public void ErrorLogs(Exception errorMessage, string moduleName)
        {
             try
            {
                string url = "n/a";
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
            catch(Exception ex)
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
