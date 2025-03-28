using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TedSolutionBOL;
using TedSolutionBLL;
using System.Transactions;
namespace TedSolutionPOS
{
    public partial class frmCashierIN : Form
    {
        string btnOnFocus = "";
        int currentTabIndex = 0;

        readonly string AllowedKeysNumber = "0123456789";
        public frmCashierIN()
        {
            InitializeComponent();
        }

        //private frmMain mainFormPOS;
        //public frmCashierIN(frmMain callingForm)
        //{
        //    mainFormPOS = callingForm as frmMain; 
        //    InitializeComponent();
           
            
        //}

        private void frmCashierIN_Load(object sender, EventArgs e)
        {
            txtCashierCode.Text = SystemHelper.CurrentUserCode;
            txtCashierName.Text = SystemHelper.CurrentUserFullname;
            txtDateTimeIN.Text = DateTime.Now.ToString();


            int txtTabIndex = 1;
            int txtTotalTabIndex = 50;
            int top = 15;
            int left = 4;

            //required parameters Top, Left, Name, BackColor
            DataTable dtCashDenominations = new DataTable();
            dtCashDenominations = GetAllCashDenominations();
            for (int i = 0; i < dtCashDenominations.Rows.Count; i++)
            {
                long cashDenominationID = Convert.ToInt32(dtCashDenominations.Rows[i]["CashDenominationID"].ToString());
                string CashDenominationCode = dtCashDenominations.Rows[i]["CashDenominationCode"].ToString();
                string Amount = dtCashDenominations.Rows[i]["Amount"].ToString();
                //====================================================
                Label lbl = new Label();
                lbl.Name = string.Format("lbl{0}", cashDenominationID);
                lbl.Tag = cashDenominationID;
                lbl.Text = CashDenominationCode;
                lbl.BackColor = Color.FromArgb(1, 94, 186);
                lbl.ForeColor = Color.White;
                lbl.Font = new Font("Verdana", 8, FontStyle.Bold);
                lbl.Size = new Size(39, 20);
                lbl.Left = left;
                lbl.Top = top;
                //lbl.Click += new EventHandler(MenuItemSelection_Click);
                gbCashDenomination.Controls.Add(lbl);
                left += lbl.Width + 2;
                //=============================================
                
                TextBox txt = new TextBox();
                txt.Name = string.Format("txt{0}", cashDenominationID);
                txt.Tag = cashDenominationID;
                txt.Text = "";
                txt.TabIndex = txtTabIndex;
                txt.BackColor = Color.White;
                txt.ForeColor = Color.Black;
                txt.Font = new Font("Verdana", 8, FontStyle.Regular);
                txt.Size = new Size(60, 21);
                txt.Left = left;
                txt.Top = top;
                gbCashDenomination.Controls.Add(txt);
                left += txt.Width + 2;
                txt.GotFocus += txtPieces_GotFocus;
                txt.KeyDown += txtPieces_KeyDown;
                txt.TextChanged += txtPieces_TextChanged;
                txt.KeyPress += txtPieces_KeyPress;

                if (i == 1)
                {
                    btnOnFocus = txt.Name;
                    currentTabIndex = 1;
                    txt.Focus();
                }

                txtTabIndex = txtTabIndex + 1;
                //====================================================
                
                TextBox txtTotal = new TextBox();
                txtTotal.Name = string.Format("txtTotalAmount{0}", cashDenominationID);
                txtTotal.Tag = cashDenominationID;
                txtTotal.Text = "";
                txtTotal.TabIndex = txtTotalTabIndex;
                txtTotal.BackColor = Color.AliceBlue;
                txtTotal.ForeColor = Color.Black;
                txtTotal.Font = new Font("Verdana", 8, FontStyle.Regular);
                txtTotal.Size = new Size(89, 21);
                txtTotal.Left = left;
                txtTotal.Top = top;
                gbCashDenomination.Controls.Add(txtTotal);
                top += txtTotal.Height + 4;
                left = 4;

                txtTotalTabIndex = txtTotalTabIndex + 1;
                //====================================================
            }
            gbCashDenomination.Height = top + 20;
           // gbTotalBreakDown.Top = gbCashDenomination.Height + 5;
            
        }

        //Added
        private void txtPieces_GotFocus(object sender, EventArgs e)
        {
            TextBox txtPieces = (TextBox)sender;
            currentTabIndex = txtPieces.TabIndex;
            btnOnFocus = txtPieces.Name;
        }

        private void txtPieces_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtPieces_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Space))
            { e.Handled = false; }
            else if (e.KeyChar == Convert.ToChar(Keys.Back))
            { e.Handled = false; }
            else { e.Handled = !AllowedKeysNumber.Contains(e.KeyChar); }
        }

        private void txtPieces_TextChanged(object sender, EventArgs e)
        {
            TextBox txtPieces = (TextBox)sender;
            string index = txtPieces.Tag.ToString();

            Control lblAmount = GetControlByName(this, "lbl" + index);
            Control txtTotalAmount = GetControlByName(this, "txtTotalAmount" + index);

            if ((txtPieces.Text != "") && (lblAmount.Text != ""))
            {
                txtTotalAmount.Text = (Convert.ToDecimal(txtPieces.Text) * Convert.ToDecimal(lblAmount.Text)).ToString();
            }
            else
            {
                txtPieces.Text = "0";
                txtTotalAmount.Text = "0";
            }
            //txtTotalCash.Text = (Convert.ToDecimal(txtTotalCash.Text) + Convert.ToDecimal(txtTotalAmount.Text)).ToString();

            decimal totalDenomination = 0;
            decimal totalInitialCash = 0;
            DataTable dtCashDenominations = new DataTable();
            dtCashDenominations = GetAllCashDenominations();
            for (int i = 0; i < dtCashDenominations.Rows.Count; i++)
            {
                long cashDenominationID = Convert.ToInt32(dtCashDenominations.Rows[i]["CashDenominationID"].ToString());
                Control txtTotalAmount2 = GetControlByName(this, "txtTotalAmount" + cashDenominationID);
                totalInitialCash = totalInitialCash + Convert.ToDecimal(txtTotalAmount2.Text == "" ? "0" : txtTotalAmount2.Text);
            }

            txtTotalCash.Text = totalInitialCash.ToString();
            txtInitialCash.Text = totalInitialCash.ToString();

        }

        public Control GetControlByName(Control ParentCntl, string NameToSearch)
        {
            if (ParentCntl.Name == NameToSearch)
                return ParentCntl;

            foreach (Control ChildCntl in ParentCntl.Controls)
            {
                Control ResultCntl = GetControlByName(ChildCntl, NameToSearch);
                if (ResultCntl != null)
                    return ResultCntl;
            }
            return null;
        }

        public void NextTab(Control ParentCntl, string NameToSearch)
        {
            if (ParentCntl.Name == NameToSearch)
            {
                //return ParentCntl;
                goto jump;
            }

            foreach (Control ChildCntl in ParentCntl.Controls)
            {
                Control ResultCntl = GetControlByName(ChildCntl, NameToSearch);
                if (ResultCntl != null)
                {
                    ResultCntl.TabIndex = ResultCntl.TabIndex + 1;
                    ResultCntl.Focus();
                }
                    //return ResultCntl;
            }
        jump: ;
        }

        private DataTable GetCashDenominationByID(TSPOS_CashDenominations objectCashDenominations)
        {
            DataTable dtReturn = new DataTable();
            try
            {
                objectCashDenominations.IsActive = 1;
                objectCashDenominations.IsDeleted = 0;
                CashDenominations_BLL CashDenominationsBLL = new CashDenominations_BLL();
                dtReturn = CashDenominationsBLL.GetCashDenominationByID(objectCashDenominations);

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dtReturn;
        }

        private DataTable GetAllCashDenominations()
        {
            DataTable dtReturn = new DataTable();
            try
            {
                TSPOS_CashDenominations objectCashDenominations = new TSPOS_CashDenominations();
                objectCashDenominations.IsActive = 1;
                objectCashDenominations.IsDeleted = 0;
                CashDenominations_BLL CashDenominationsBLL = new CashDenominations_BLL();
                dtReturn = CashDenominationsBLL.GetAllCashDenominations(objectCashDenominations);

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dtReturn;
        }

        private void gelBtnNext_Click(object sender, EventArgs e)
        {
            ////make sure in [TSPOS_CashDenominations] there no cut running number. 

            //Control txtPieces = GetControlByName(this, btnOnFocus);

            //int tagValue = Convert.ToInt32(txtPieces.Tag.ToString()) + 1;
            //Control txt = GetControlByName(this, "txt" + tagValue);
            //txt.Focus();

            NextTab(this, btnOnFocus);


        
        }

        private void gelBtn0_Click(object sender, EventArgs e)
        {
            Control txtPieces = GetControlByName(this, btnOnFocus);
            if (string.IsNullOrEmpty(txtPieces.Text) || txtPieces.Text == "0")
            {
                txtPieces.Text = "0";
            }
            else
            {
                txtPieces.Text = txtPieces.Text + "0";
            }
            txtPieces.Focus();
        }

        private void gelBtn1_Click(object sender, EventArgs e)
        {
            Control txtPieces = GetControlByName(this, btnOnFocus);
            if (string.IsNullOrEmpty(txtPieces.Text) || txtPieces.Text == "0")
            {
                txtPieces.Text = "1";
            }
            else
            {
                txtPieces.Text = txtPieces.Text + "1";
            }
            txtPieces.Focus();
        }

        private void gelBtn2_Click(object sender, EventArgs e)
        {
            Control txtPieces = GetControlByName(this, btnOnFocus);
            if (string.IsNullOrEmpty(txtPieces.Text) || txtPieces.Text == "0")
            {
                txtPieces.Text = "2";
            }
            else
            {
                txtPieces.Text = txtPieces.Text + "2";
            }
            txtPieces.Focus();
        }

        private void gelBtn3_Click(object sender, EventArgs e)
        {
            Control txtPieces = GetControlByName(this, btnOnFocus);
            if (string.IsNullOrEmpty(txtPieces.Text) || txtPieces.Text == "0")
            {
                txtPieces.Text = "3";
            }
            else
            {
                txtPieces.Text = txtPieces.Text + "3";
            }
            txtPieces.Focus();
        }

        private void gelBtn4_Click(object sender, EventArgs e)
        {
            Control txtPieces = GetControlByName(this, btnOnFocus);
            if (string.IsNullOrEmpty(txtPieces.Text) || txtPieces.Text == "0")
            {
                txtPieces.Text = "4";
            }
            else
            {
                txtPieces.Text = txtPieces.Text + "4";
            }
            txtPieces.Focus();
        }

        private void gelBtn5_Click(object sender, EventArgs e)
        {
            Control txtPieces = GetControlByName(this, btnOnFocus);
            if (string.IsNullOrEmpty(txtPieces.Text) || txtPieces.Text == "0")
            {
                txtPieces.Text = "5";
            }
            else
            {
                txtPieces.Text = txtPieces.Text + "5";
            }
            txtPieces.Focus();
        }

        private void gelBtn6_Click(object sender, EventArgs e)
        {
            Control txtPieces = GetControlByName(this, btnOnFocus);
            if (string.IsNullOrEmpty(txtPieces.Text) || txtPieces.Text == "0")
            {
                txtPieces.Text = "6";
            }
            else
            {
                txtPieces.Text = txtPieces.Text + "6";
            }
            txtPieces.Focus();
        }

        private void gelBtn7_Click(object sender, EventArgs e)
        {
            Control txtPieces = GetControlByName(this, btnOnFocus);
            if (string.IsNullOrEmpty(txtPieces.Text) || txtPieces.Text == "0")
            {
                txtPieces.Text = "7";
            }
            else
            {
                txtPieces.Text = txtPieces.Text + "7";
            }
            txtPieces.Focus();
        }

        private void gelBtn8_Click(object sender, EventArgs e)
        {
            Control txtPieces = GetControlByName(this, btnOnFocus);
            if (string.IsNullOrEmpty(txtPieces.Text) || txtPieces.Text == "0")
            {
                txtPieces.Text = "8";
            }
            else
            {
                txtPieces.Text = txtPieces.Text + "8";
            }
            txtPieces.Focus();
        }

        private void gelBtb9_Click(object sender, EventArgs e)
        {
            Control txtPieces = GetControlByName(this, btnOnFocus);
            if (string.IsNullOrEmpty(txtPieces.Text) || txtPieces.Text == "0")
            {
                txtPieces.Text = "9";
            }
            else
            {
                txtPieces.Text = txtPieces.Text + "9";
            }
            txtPieces.Focus();
        }

        private void gelBtnClear_Click(object sender, EventArgs e)
        {
            Control txtPieces = GetControlByName(this, btnOnFocus);
            Control txtTotalAmount = GetControlByName(this, "txtTotalAmount" + txtPieces.Tag);
            txtPieces.Text = "";
            txtPieces.Focus();

            txtTotalAmount.Text = "";
        }

        private void gelBtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure you want to Save this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (TransactionScope tScope = new TransactionScope())
                    {
                        long RegisterCashierID = 0;
                        long CashierINDenominationID = 0;
                        SystemHelper systemHelper = new SystemHelper();
                        if (systemHelper.ObjectIsEmpty(txtInitialCash)) { return; }

                        TSPOS_RegisterCashiers objectRegisterCashiers = new TSPOS_RegisterCashiers();
                        objectRegisterCashiers.RegisterCashierID = 0;
                        objectRegisterCashiers.DateTimeCashierIN = DateTime.Now;
                        objectRegisterCashiers.DateTimeCashierOUT = Convert.ToDateTime("1901-01-01");
                        objectRegisterCashiers.UserID = SystemHelper.CurrentUserID;
                        objectRegisterCashiers.StoreStationID = SystemHelper.StoreStationID;
                        objectRegisterCashiers.InitialCash = Convert.ToDecimal(txtInitialCash.Text.Trim());
                        objectRegisterCashiers.TransactionCount = 0;
                        objectRegisterCashiers.TotalGrossAmount = 0;
                        objectRegisterCashiers.TotalTaxAmount = 0;
                        objectRegisterCashiers.TotalDiscountAmount = 0;
                        objectRegisterCashiers.TotalVoidAmount = 0;
                        objectRegisterCashiers.TotalRefundAmount = 0;
                        objectRegisterCashiers.TotalPromoAmount = 0;
                        objectRegisterCashiers.TotalNetAmount = 0;
                        objectRegisterCashiers.ShortAmount = 0;
                        objectRegisterCashiers.OverAmount = 0;
                        objectRegisterCashiers.Remarks = "Cashier IN Status";
                        objectRegisterCashiers.RegisterCashierStatusID = 1;
                        objectRegisterCashiers.IsDeleted = 0;
                        objectRegisterCashiers.CreatedBy = SystemHelper.CurrentUserID;

                        RegisterCashiers_BLL RegisterCashiersBLL = new RegisterCashiers_BLL();
                        RegisterCashierID = RegisterCashiersBLL.InsertRegisterCashiers(objectRegisterCashiers);
                        if (RegisterCashierID > 0)
                        {
                            int tranCount = 0;
                            DataTable dtCashDenominations = new DataTable();
                            dtCashDenominations = GetAllCashDenominations();
                            for (int i = 0; i < dtCashDenominations.Rows.Count; i++)
                            {
                                long cashDenominationID = Convert.ToInt32(dtCashDenominations.Rows[i]["CashDenominationID"].ToString());
                                Control txtPieces = GetControlByName(this, "txt" + cashDenominationID);
                                Control txtTotalAmount = GetControlByName(this, "txtTotalAmount" + cashDenominationID);
                                TSPOS_CashierINDenominations objectCashierINDenominations = new TSPOS_CashierINDenominations();
                                objectCashierINDenominations.CashierINDenominationID = 0;
                                objectCashierINDenominations.RegisterCashierID = RegisterCashierID;
                                objectCashierINDenominations.CashDenominationID = cashDenominationID;
                                objectCashierINDenominations.Quantity = Convert.ToDecimal(txtPieces.Text == "" ? "0" : txtPieces.Text);
                                objectCashierINDenominations.TotalAmount = Convert.ToDecimal(txtTotalAmount.Text == "" ? "0" : txtTotalAmount.Text);
                                objectCashierINDenominations.Remarks = "Cashier IN";
                                objectCashierINDenominations.IsActive = 1;
                                objectCashierINDenominations.IsDeleted = 0;
                                objectCashierINDenominations.CreatedBy = SystemHelper.CurrentUserID;

                                CashierINDenominations_BLL CashierINDenominationsBLL = new CashierINDenominations_BLL();
                                CashierINDenominationID = CashierINDenominationsBLL.InsertCashierINDenominations(objectCashierINDenominations);
                                if (CashierINDenominationID > 0)
                                {
                                    tranCount = tranCount + 1;
                                }
                            }

                            if (RegisterCashierID > 0 || tranCount > 0)
                            {
                                string receiptText = GenerateRegisterCashierIN_Receipt(objectRegisterCashiers, dtCashDenominations);

                                if (!string.IsNullOrEmpty(receiptText))
                                {
                                    frmPrintReceipt frm = new frmPrintReceipt();
                                    frm.receiptStatus = "Print";
                                    frm.RTBReceipt.Text = receiptText;
                                    frm.Show();

                                    //systemHelper.InformationMessage("Successfully Saved!");
                                }

                                
                            }
                        }

                        tScope.Complete();

                        this.Close(); 
                        this.Dispose();
                    }
                    
                }
            }
            catch (Exception ex)
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ErrorLogs(ex, "TedSolutionPOS - frmCashierIN.gelBtnSave_Click");
                throw ex;
            }
            
        }

        private void gelBtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Cancel? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Close(); this.Dispose(); }
        }

        private string GenerateRegisterCashierIN_Receipt(TSPOS_RegisterCashiers objRegisterCashiers, DataTable dtCashDenominations)
        {
            string ReceiptText = "";
            try
            {
                string StrPrint = "";
                Pagimprenta Pagimprenta = new Pagimprenta();

                ReceiptText = ReceiptText + "\r\n";
                ReceiptText = ReceiptText + "\r\n";
                //ReceiptText = ReceiptText + "\r\n";
                //ReceiptText = ReceiptText + "\r\n";
                //ReceiptText = ReceiptText + "\r\n";
                //ReceiptText = ReceiptText + "\r\n";
                //ReceiptText = ReceiptText + "\r\n";

                StrPrint = Pagimprenta.getSpace("Printed Date :", DateTime.Now.ToString());
                ReceiptText = ReceiptText + StrPrint + "\r\n";

                ReceiptText = ReceiptText + " " + "\r\n";

                ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";
                ReceiptText = ReceiptText + "CASH BREAKDOWN                          " + "\r\n";
                ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";
                StrPrint = Pagimprenta.getSpace("Cashier Name : ", txtCashierName.Text);
                ReceiptText = ReceiptText + StrPrint + "\r\n";
                StrPrint = Pagimprenta.getSpace("Computer Name : ", "Computer");
                ReceiptText = ReceiptText + StrPrint + "\r\n";
                StrPrint = Pagimprenta.getSpace("Cashier IN : ", objRegisterCashiers.DateTimeCashierIN.ToString());
                ReceiptText = ReceiptText + StrPrint + "\r\n";
                ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";
                ReceiptText = ReceiptText + "AMOUNT                             COUNT" + "\r\n";
                ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";

                decimal totalInitialCash = 0;
                decimal totalDenomination = 0;
                for (int i = 0; i < dtCashDenominations.Rows.Count; i++)
                {
                    long cashDenominationID = Convert.ToInt32(dtCashDenominations.Rows[i]["CashDenominationID"].ToString());
                    Control lblAmount = GetControlByName(this, "lbl" + cashDenominationID);
                    Control txtPieces = GetControlByName(this, "txt" + cashDenominationID);
                    Control txtTotalAmount = GetControlByName(this, "txtTotalAmount" + cashDenominationID);

                    string currency = lblAmount.Text == "" ? "0" : lblAmount.Text;
                    string piecesCount = txtPieces.Text == "" ? "0" : txtPieces.Text;

                    StrPrint = Pagimprenta.getSpace(currency, DoFormat(Convert.ToDecimal(piecesCount)));
                    ReceiptText = ReceiptText + StrPrint + "\r\n";
                    totalDenomination = totalDenomination + (Convert.ToDecimal(currency) * Convert.ToDecimal(piecesCount));
                    totalInitialCash = totalInitialCash + Convert.ToDecimal(txtTotalAmount.Text == "" ? "0" : txtTotalAmount.Text);
                }

                ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";
                StrPrint = Pagimprenta.getSpace("INITIAL CASH :", totalInitialCash.ToString());
                ReceiptText = ReceiptText + StrPrint + "\r\n";
                ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";
            }
            catch (Exception ex)
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ErrorLogs(ex, "TedSolutionPOS - frmCashierIN.GenerateRegisterCashierIN_Receipt");
                throw ex;
            }

            return ReceiptText;

        }

        public string DoFormat(decimal myNumber)
        {
            return string.Format("{0:0.00}", myNumber);
        }
    }
}
