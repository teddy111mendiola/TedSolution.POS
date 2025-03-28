using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TedSolutionBLL;
using TedSolutionBOL;

namespace TedSolutionPOS
{
    public partial class frmPrintReceipt : Form
    {
        public string receiptStatus = "";
        public string stringText = "";

        public static int intCurrentChar;

        Pagimprenta Pagimprenta = new Pagimprenta();

        public frmPrintReceipt()
        {
            InitializeComponent();
        }

        private void frmPrintReceipt_Load(object sender, EventArgs e)
        {
            if (receiptStatus == "Print")
            {
                //gelBtnPrint_Click(sender, e);

                LogTransaction(RTBReceipt.Text);

                this.Close(); 
                this.Dispose();
            }
        }

        private void PDocReceipt_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            DataTable _dtReceipts = new DataTable();
            TSPOS_Receipts objReceipts = new TSPOS_Receipts();
            objReceipts.IsActive = 1;
            objReceipts.IsDeleted = 0;
            objReceipts.ReceiptID = 1;
            Receipts_BLL ReceiptsBLL = new Receipts_BLL();
            _dtReceipts = ReceiptsBLL.GetReceiptByID(objReceipts);

            string strText = RTBReceipt.Text;
            // Assign Font
            Font fntPrintFont;
            fntPrintFont = new Font("Courier New", 8, FontStyle.Bold);
            //  Variables

            e.PageSettings.Landscape = false;
            int intPrintAreaHeight = 0;
            int intPrintAreaWidth = 0;
            int intMarginLeft = 0;
            int intMarginTop = 0;
            // Receipt Paper Type
            // With...
            intPrintAreaHeight = (PDocReceipt.DefaultPageSettings.PaperSize.Height
                        - (PDocReceipt.DefaultPageSettings.Margins.Top - PDocReceipt.DefaultPageSettings.Margins.Bottom));
            intPrintAreaWidth = 297;
            intMarginLeft = 1;
            intMarginTop = 1;
            //  If Landscape set, swap printing height/width
            if (PDocReceipt.DefaultPageSettings.Landscape)
            {
                int intTemp;
                intTemp = intPrintAreaHeight;
                intPrintAreaHeight = intPrintAreaWidth;
                intPrintAreaWidth = intTemp;
            }

            //### LOGO #####################################################################
            //Image newImage = Image.FromFile(_dtReceipts.Rows[0]["ReceiptLogo"].ToString());
            //e.Graphics.DrawImage(newImage, 80, 20);
            //###############################################################################

            //Image newImage = Image.FromFile((Application.StartupPath + "\\cdo Logo.bmp"));
            //e.Graphics.DrawImage(newImage, 20, 1);

            //  Calculate total number of lines
            int intLineCount = Convert.ToInt32((intPrintAreaHeight / fntPrintFont.Height));

            //### LOGO for logo #####################################################################################################
            //RectangleF rectPrintingArea = new RectangleF(intMarginLeft, intMarginTop + 110, intPrintAreaWidth, intPrintAreaHeight);
            //#######################################################################################################################

            RectangleF rectPrintingArea = new RectangleF(intMarginLeft, intMarginTop, intPrintAreaWidth, intPrintAreaHeight);
            //  Initialise StringFormat class, for text layout
            StringFormat objSF = new StringFormat(StringFormatFlags.LineLimit);
            //  Figure out how many lines will fit into rectangle
            int intLinesFilled = 0;
            int intCharsFitted = 0;
            SizeF stringSize = new SizeF();
            stringSize = e.Graphics.MeasureString(strText.Substring((UpgradeZeros(intCurrentChar) - 1)), fntPrintFont);

            //e.Graphics.MeasureString(strText.Substring((UpgradeZeros(intCurrentChar) - 1)), fntPrintFont, new SizeF(intPrintAreaWidth, intPrintAreaHeight), objSF, intCharsFitted, intLinesFilled);
            //e.Graphics.DrawRectangle(new Pen(Color.Red, 1), 0.0F, 0.0F, stringSize.Width, stringSize.Height);
            //  Print the text to the page
            e.Graphics.DrawString(strText.Substring((UpgradeZeros(intCurrentChar) - 1)), fntPrintFont, Brushes.Black, rectPrintingArea, objSF);
            //  Increase current char count
            intCurrentChar = intCurrentChar + intCharsFitted;

            //  Check whether we need to print more
            //if ((intCurrentChar < strText.Length))
            //{
            //    e.HasMorePages = true;
            //}
            //else
            //{
            //    e.HasMorePages = false;
            //    intCurrentChar = 0;
            //}
        }
        public int UpgradeZeros(int Input)
        {
            //  Upgrades all zeros to ones
            //  - used as opposed to defunct IIF or messy If statements
            if ((Input == 0))
            {
                return 1;
            }
            else
            {
                return Input;
            }

        }

        public static string Left(string param, int length)
        {
            string result = param.Substring(0, length);
            return result;
        }

        public static string Right(string param, int length)
        {
            string result = param.Substring(param.Length - length, length);
            return result;
        }

        public static string Mid(string param, int startIndex, int length)
        {
            string result = param.Substring(startIndex, length);
            return result;
        }

        private void gelBtnPrint_Click(object sender, EventArgs e)
        {

            if (RTBReceipt.Text != "")
            {
                try
                {
                    PDocReceipt.DefaultPageSettings.Landscape = false;
                    PDocReceipt.Print();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(("No Printer Attached! " + ex.Message), "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void gelBtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to [Cancel]? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Close(); this.Dispose(); }
        }

        private void LogTransaction(string receiptText)
        {
            StreamWriter objSw = null;
            try
            {
                string RootSystemLogPath = ConfigurationManager.AppSettings["RootSystemLogPath"];
                string dateFolder = DateTime.Now.ToString("yyyy-MM-dd");
                string datePath = string.Format("{0}{1}", RootSystemLogPath, dateFolder);

                bool FolderIsExists = System.IO.Directory.Exists(datePath);

                if (!FolderIsExists)
                    System.IO.Directory.CreateDirectory(datePath);

                string sFilePath = string.Format(@"{0}\ReceiptTransaction_{1}.log", datePath, DateTime.Now.ToString("yyyy-MM-dd_HHmmss"));

                // Use this to use only 1 file
                objSw = new StreamWriter(sFilePath, true);
                //objSw.WriteLine(DateTime.Now.ToString() + " " + sMessage + Environment.NewLine);
                objSw.WriteLine(receiptText);

            }
            catch (Exception ex)
            {
                throw ex;
                //LogTransaction("Error -" + ex.Message);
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
