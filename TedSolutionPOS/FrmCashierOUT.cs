using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using TedSolutionBLL;
using TedSolutionBOL;

namespace TedSolutionPOS
{
    public partial class FrmCashierOUT : Form
    {
        string btnOnFocus = "";
        int currentTabIndex = 0;
        string dateTimeCashierIN = "";
        public FrmCashierOUT()
        {
            InitializeComponent();
        }

        readonly string AllowedKeysNumber = "0123456789";

        private void FrmCashierOUT_Load(object sender, EventArgs e)
        {
            txtCashierCode.Text = SystemHelper.CurrentUserCode;
            txtCashierName.Text = SystemHelper.CurrentUserFullname;
            //long registerCashierID = SystemHelper.RegisterCashierID;
            //txtDateTimeIN.Text = DateTime.Now.ToString();
            DataTable dtCashierINDeno = new DataTable();
            dtCashierINDeno = GetCashierINDenominationByRegisterCashierID();
            if (dtCashierINDeno.Rows.Count > 0)
            {
                txtInitialCash.Text = DoFormat(Convert.ToDecimal(dtCashierINDeno.Rows[0]["TotalAmount"].ToString()));
                dateTimeCashierIN = dtCashierINDeno.Rows[0]["DateTimeCashierIN"].ToString();
            }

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
            txtActualCashCount.Text =  totalInitialCash.ToString();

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

        private DataTable GetCashierINDenominationByRegisterCashierID()
        {
            DataTable dtReturn = new DataTable();
            try
            {
                TSPOS_CashierINDenominations objCashierINDenominations = new TSPOS_CashierINDenominations();
                objCashierINDenominations.IsActive = 1;
                objCashierINDenominations.IsDeleted = 0;
                objCashierINDenominations.RegisterCashierID = SystemHelper.RegisterCashierID;
                CashierINDenominations_BLL CashierINDenominationsBLL = new CashierINDenominations_BLL();
                dtReturn = CashierINDenominationsBLL.GetCashierINDenominationByRegisterCashierID(objCashierINDenominations);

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


        private string GenerateRegisterCashierOUT_Receipt(TSPOS_RegisterCashiers objRegisterCashiers, DataTable dtCashDenominations)
        {
            string ReceiptText = "";
            try
            {
                string StrPrint = "";
                Pagimprenta Pagimprenta = new Pagimprenta();
                StrPrint = Pagimprenta.getSpace("Print Date/Time:", DateTime.Now.ToString());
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
                StrPrint = Pagimprenta.getSpace("Cashier OUT : ", objRegisterCashiers.DateTimeCashierOUT.ToString());
                ReceiptText = ReceiptText + StrPrint + "\r\n";
                ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";
                ReceiptText = ReceiptText + "AMOUNT                             COUNT" + "\r\n";
                ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";

                decimal totalActualCash = 0;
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
                    totalActualCash = totalActualCash + Convert.ToDecimal(txtTotalAmount.Text == "" ? "0" : txtTotalAmount.Text);
                }

                StrPrint = Pagimprenta.getSpace("TOTAL ACTUAL CASH :", totalActualCash.ToString());
                ReceiptText = ReceiptText + StrPrint + "\r\n";
                ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";
            }
            catch (Exception ex)
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ErrorLogs(ex, "TedSolutionPOS - frmCashierOUT.GenerateRegisterCashierOUT_Receipt");
                throw ex;
            }

            return ReceiptText;

        }

        private void gelBtnNext_Click(object sender, EventArgs e)
        {

            int getValue = 0;
            DataTable dtCashDenominations = new DataTable();
            dtCashDenominations = GetAllCashDenominations();
            for (int i = 0; i < dtCashDenominations.Rows.Count; i++)
            {
                long cashDenominationID = Convert.ToInt32(dtCashDenominations.Rows[i]["CashDenominationID"].ToString());
                Control select_txtOnFocus = GetControlByName(this, "txt" + cashDenominationID);

                Control txtOnFocus = GetControlByName(this, btnOnFocus);

                if (getValue == 1)
                {
                    Control txt = GetControlByName(this, "txt" + select_txtOnFocus.Tag);
                    txt.Focus();
                    txt.Select();
                }

                if (select_txtOnFocus.Tag == txtOnFocus.Tag)
                {
                    getValue = 1;
                }

                
            }

            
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

        private void gelBtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Cancel? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Close(); this.Dispose(); }
        }

        private void gelBtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure you want to Save this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    TSPOS_Orders objectOrders = new TSPOS_Orders();
                    objectOrders.StoreStationID = SystemHelper.StoreStationID;
                    objectOrders.OrderDateTime = Convert.ToDateTime(dateTimeCashierIN);
                    Orders_BLL Orders_BLL = new Orders_BLL();
                    DataTable dtTotalSales = Orders_BLL.GetTotalSalesByDateRangeStationID(objectOrders);

                    using (TransactionScope tScope = new TransactionScope())
                    {
                        long registerCashierID = SystemHelper.RegisterCashierID;
                        long CashierOUTDenominationID = 0;
                        SystemHelper systemHelper = new SystemHelper();
                        if (systemHelper.ObjectIsEmpty(txtInitialCash)) { return; }
                        if (systemHelper.ObjectIsEmpty(txtActualCashCount)) { return; }

                        int continueCashierOUTStatus = 1;
                        if (txtActualCashCount.Text == "0" || txtActualCashCount.Text == "0.00")
                        {
                            if (MessageBox.Show("No [Cash Breakdown] detected it will cause [Short/Over Sales], Are you sure you want to Continue?", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                continueCashierOUTStatus = 1;
                            }
                            else 
                            {
                                continueCashierOUTStatus = 0;
                            }

                        }

                        if (continueCashierOUTStatus == 1)
                        {
                            TSPOS_RegisterCashiers objectRegisterCashiers = new TSPOS_RegisterCashiers();
                            objectRegisterCashiers.RegisterCashierID = registerCashierID;
                            objectRegisterCashiers.DateTimeCashierIN = Convert.ToDateTime(dateTimeCashierIN);
                            objectRegisterCashiers.DateTimeCashierOUT = DateTime.Now;
                            
                            decimal shortOverAmount = 0;
                            if (dtTotalSales.Rows.Count > 0)
                            {
                                objectRegisterCashiers.TransactionCount = Convert.ToDecimal(dtTotalSales.Rows[0]["TransactionCount"].ToString());
                                objectRegisterCashiers.TotalGrossAmount = Convert.ToDecimal(dtTotalSales.Rows[0]["TotalGrossAmount"].ToString());
                                objectRegisterCashiers.TotalTaxAmount = Convert.ToDecimal(dtTotalSales.Rows[0]["TotalTaxAmount"].ToString());
                                objectRegisterCashiers.TotalDiscountAmount = Convert.ToDecimal(dtTotalSales.Rows[0]["TotalDiscountAmount"].ToString());
                                objectRegisterCashiers.TotalVoidAmount = 0;
                                objectRegisterCashiers.TotalRefundAmount = 0;
                                objectRegisterCashiers.TotalPromoAmount = Convert.ToDecimal(dtTotalSales.Rows[0]["TotalPromoAmount"].ToString());
                                objectRegisterCashiers.TotalNetAmount = Convert.ToDecimal(dtTotalSales.Rows[0]["TotalNetAmount"].ToString());

                                shortOverAmount = Convert.ToDecimal(txtActualCashCount.Text) - Convert.ToDecimal(dtTotalSales.Rows[0]["TotalGrossAmount"].ToString());
                            }
                            else
                            {
                                objectRegisterCashiers.TransactionCount = 0;
                                objectRegisterCashiers.TotalGrossAmount = 0;
                                objectRegisterCashiers.TotalTaxAmount = 0;
                                objectRegisterCashiers.TotalDiscountAmount = 0;
                                objectRegisterCashiers.TotalVoidAmount = 0;
                                objectRegisterCashiers.TotalRefundAmount = 0;
                                objectRegisterCashiers.TotalPromoAmount = 0;
                                objectRegisterCashiers.TotalNetAmount = 0;
                                shortOverAmount = 0;
                                
                            }
                            objectRegisterCashiers.ActualCashAmount = Convert.ToDecimal(txtActualCashCount.Text);

                            
                            
                            if (shortOverAmount > 0)
                            {
                                objectRegisterCashiers.ShortAmount = 0;
                                objectRegisterCashiers.OverAmount = shortOverAmount;
                                objectRegisterCashiers.Remarks = "Cashier OUT Status - Over Amount.";
                            }
                            else if (shortOverAmount < 0)
                            {
                                objectRegisterCashiers.ShortAmount = shortOverAmount;
                                objectRegisterCashiers.OverAmount = 0;
                                objectRegisterCashiers.Remarks = "Cashier OUT Status- Short Amount with discrepancy.";
                            }
                            else
                            {
                                objectRegisterCashiers.ShortAmount = 0;
                                objectRegisterCashiers.OverAmount = 0;
                                objectRegisterCashiers.Remarks = "Cashier OUT Status- without discrepancy";
                            }
                            
                            objectRegisterCashiers.RegisterCashierStatusID = 2;
                            objectRegisterCashiers.IsDeleted = 0;
                            objectRegisterCashiers.ModifiedBy = SystemHelper.CurrentUserID;

                            RegisterCashiers_BLL RegisterCashiersBLL = new RegisterCashiers_BLL();
                            registerCashierID = RegisterCashiersBLL.UpdateRegisterCashiers(objectRegisterCashiers);
                            if (registerCashierID > 0)
                            {
                                int tranCount = 0;
                                DataTable dtCashDenominations = new DataTable();
                                dtCashDenominations = GetAllCashDenominations();
                                for (int i = 0; i < dtCashDenominations.Rows.Count; i++)
                                {
                                    long cashDenominationID = Convert.ToInt32(dtCashDenominations.Rows[i]["CashDenominationID"].ToString());
                                    Control txtPieces = GetControlByName(this, "txt" + cashDenominationID);
                                    Control txtTotalAmount = GetControlByName(this, "txtTotalAmount" + cashDenominationID);
                                    TSPOS_CashierOUTDenominations objectCashierOUTDenominations = new TSPOS_CashierOUTDenominations();
                                    objectCashierOUTDenominations.CashierOUTDenominationID = 0;
                                    objectCashierOUTDenominations.RegisterCashierID = registerCashierID;
                                    objectCashierOUTDenominations.CashDenominationID = cashDenominationID;
                                    objectCashierOUTDenominations.Quantity = Convert.ToDecimal(txtPieces.Text == "" ? "0" : txtPieces.Text);
                                    objectCashierOUTDenominations.TotalAmount = Convert.ToDecimal(txtTotalAmount.Text == "" ? "0" : txtTotalAmount.Text);
                                    objectCashierOUTDenominations.Remarks = "Cashier OUT";
                                    objectCashierOUTDenominations.IsActive = 1;
                                    objectCashierOUTDenominations.IsDeleted = 0;
                                    objectCashierOUTDenominations.CreatedBy = SystemHelper.CurrentUserID;

                                    CashierOUTDenominations_BLL CashierOUTDenominationsBLL = new CashierOUTDenominations_BLL();
                                    CashierOUTDenominationID = CashierOUTDenominationsBLL.InsertCashierOUTDenominations(objectCashierOUTDenominations);
                                    if (CashierOUTDenominationID > 0)
                                    {
                                        tranCount = tranCount + 1;
                                    }
                                }

                                if (registerCashierID > 0 || tranCount > 0)
                                {
                                    string receiptText = GenerateRegisterCashierOUT_Receipt(objectRegisterCashiers, dtCashDenominations);

                                    if (!string.IsNullOrEmpty(receiptText))
                                    {
                                        frmPrintReceipt frm = new frmPrintReceipt();
                                        frm.receiptStatus = "Print";
                                        frm.RTBReceipt.Text = receiptText;
                                        frm.Show();

                                        systemHelper.InformationMessage("Successfully Cashier-out!");
                                    }


                                }
                            }

                            tScope.Complete();

                            
                        }
                    }

                    this.Close();
                    this.Dispose();

                }
                //this.mainForm.RefreshButtonByCashierOUT_Click(sender, e);
            }
            catch (Exception ex)
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ErrorLogs(ex, "TedSolutionPOS - FrmCashierOUT.gelBtnSave_Click");
                throw ex;
            }
        }

        public string DoFormat(decimal myNumber)
        {
            return string.Format("{0:0.00}", myNumber);
        }
    }
}
