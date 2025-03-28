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
using TedSolutionPOS.Buttons;

namespace TedSolutionPOS
{
    public partial class frmCashTender : Form
    {
        readonly string AllowedKeysNumber = "0123456789.";

        //public static decimal static_amount { get; set; }
        //public DataTable dtOrderDetails = new DataTable();

        private frmPOS mainFormPOS;
        public frmCashTender(frmPOS callingForm)
        {
            mainFormPOS = callingForm as frmPOS; 
            InitializeComponent();
           
            
        }

        private void GetAllPaymentTypes()
        {
            TSPOS_PaymentTypes objectPaymentTypes = new TSPOS_PaymentTypes();
            objectPaymentTypes.IsActive = 1;
            objectPaymentTypes.IsDeleted = 0;
            PaymentTypes_BLL PaymentTypesBLL = new PaymentTypes_BLL();
           
            DataTable dtList = new DataTable();
            dtList = PaymentTypesBLL.GetAllPaymentTypes(objectPaymentTypes);
            if (dtList.Rows.Count > 0)
            {
                cbPaymentType.DataSource = dtList;
                cbPaymentType.DisplayMember = "Description";
                cbPaymentType.ValueMember = "PaymentTypeID";
                cbPaymentType.SelectedValue = "1";
            }
        }

        public string DoFormat(decimal myNumber)
        {
            return string.Format("{0:0.00}", myNumber);
        }

        private void RefreshField()
        {
            GetAllPaymentTypes();
            txtSubTotal.Text = "0.00";
            txtTax.Text = "0.00";
            txtDiscounts.Text = "0.00";
            txtAmount.Text = "0.00";
            cbPaymentType.SelectedIndex = -1;
            txtAmountTendered.Text = "0.00";
            txtChange.Text = "0.00";
        }

        private void gelBtnFinish_Click(object sender, EventArgs e)
        {
            TSPOS_Orders objectOrders = new TSPOS_Orders();
            TSPOS_OrderDetails objectOrderDetails = new TSPOS_OrderDetails();

            SystemHelper systemHelper = new SystemHelper();
            if (MessageBox.Show("Are you sure you want to Finish? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (Convert.ToDecimal(txtAmountTendered.Text) >= Convert.ToDecimal(txtTotalAmount.Text))
                {
                    long return_OrderID = 0;
                    int orderDetailsCount = 0;
                    long return_OrderDetailID = 0;
                    long return_OrderPaymentID = 0;
                    using (TransactionScope tScope = new TransactionScope())
                    {
                        objectOrders = new TSPOS_Orders();
                        objectOrders.OrderID = 0;
                        objectOrders.OrderDateTime = DateTime.Now;
                        objectOrders.StoreStationID = SystemHelper.StoreStationID;

                        if (!string.IsNullOrEmpty(this.mainFormPOS.txtTableSetID_holder))
                        {
                            objectOrders.TableSetID = Convert.ToInt32(this.mainFormPOS.txtTableSetID_holder);
                        }

                        objectOrders.CustomerID = 0;
                        objectOrders.OrderStatusID = 2;
                        objectOrders.TotalQuantity = Convert.ToDecimal(txtTotalQuantity.Text);
                        objectOrders.TotalTaxAmount = Convert.ToDecimal(txtTax.Text);
                        objectOrders.TotalOrderAmount = Convert.ToDecimal(txtTotalAmount.Text);
                        objectOrders.TotalDiscountAmount = Convert.ToDecimal(txtDiscounts.Text);
                        objectOrders.TotalPromoAmount = 0;
                        objectOrders.TotalNetAmount = Convert.ToDecimal(txtTotalAmount.Text);
                        objectOrders.AmountTender = Convert.ToDecimal(txtAmountTendered.Text);
                        objectOrders.Change = Convert.ToDecimal(txtChange.Text);
                        objectOrders.IsVoided = 0;
                        objectOrders.IsRefund = 0;
                        objectOrders.IsDeleted = 0;
                        objectOrders.CreatedBy = SystemHelper.CurrentUserID;
                        Orders_BLL OrdersBLL = new Orders_BLL();
                        return_OrderID = OrdersBLL.InsertOrders(objectOrders);
                        if (return_OrderID > 0)
                        {
                            
                            for (int i = 0; i < this.mainFormPOS.dgvList_holder.Rows.Count; i++)
                            {
                                long menuItemID = Convert.ToInt32(this.mainFormPOS.dgvList_holder.Rows[i].Cells["MenuItemID"].Value.ToString());
                                string item = this.mainFormPOS.dgvList_holder.Rows[i].Cells["Item"].Value.ToString();
                                decimal price = Convert.ToDecimal(this.mainFormPOS.dgvList_holder.Rows[i].Cells["Price"].Value.ToString());
                                decimal qty = Convert.ToDecimal(this.mainFormPOS.dgvList_holder.Rows[i].Cells["Qty"].Value.ToString());
                                decimal total = Convert.ToDecimal(this.mainFormPOS.dgvList_holder.Rows[i].Cells["Total"].Value.ToString());


                                objectOrderDetails = new TSPOS_OrderDetails();
                                objectOrderDetails.OrderDetailID = 0;
                                objectOrderDetails.OrderDetailDateTime = DateTime.Now;
                                objectOrderDetails.OrderID = return_OrderID;
                                objectOrderDetails.OrderTypeID = Convert.ToInt32(this.mainFormPOS.txtOrderTypeID_holder);

                                DataTable dtMenuItem_Details = new DataTable();
                                TSPOS_MenuItems objMenuItems = new TSPOS_MenuItems();
                                objMenuItems.IsActive = 1;
                                objMenuItems.IsDeleted = 0;
                                objMenuItems.MenuItemID = menuItemID;
                                MenuItems_BLL MenuItemsBLL = new MenuItems_BLL();
                                dtMenuItem_Details = MenuItemsBLL.GetMenuItemByID(objMenuItems);
                                if (dtMenuItem_Details.Rows.Count > 0)
                                {
                                    objectOrderDetails.MenuCategoryID = Convert.ToInt32(dtMenuItem_Details.Rows[0]["MenuCategoryID"].ToString());
                                }
                                
                                objectOrderDetails.MenuItemID = menuItemID;
                                objectOrderDetails.Quantity = qty;
                                objectOrderDetails.Price = price;
                                objectOrderDetails.TotalPrice = total;
                                objectOrderDetails.DiscountID = 0;
                                objectOrderDetails.DiscountAmount = 0;
                                objectOrderDetails.PromoID = 0;
                                objectOrderDetails.PromoAmount = 0;
                                objectOrderDetails.TotalAmount = total;
                                objectOrderDetails.IsVoided = 0;
                                objectOrderDetails.IsDeleted = 0;
                                objectOrderDetails.CreatedBy = SystemHelper.CurrentUserID;
                                OrderDetails_BLL OrderDetailsBLL = new OrderDetails_BLL();
                                return_OrderDetailID = OrderDetailsBLL.InsertOrderDetails(objectOrderDetails);
                                if (return_OrderDetailID > 0)
                                {
                                    orderDetailsCount = orderDetailsCount + 1;
                                }
                            }
                            
                            if (orderDetailsCount > 0)
                            {
                                
                                TSPOS_OrderPayments objectOrderPayments = new TSPOS_OrderPayments();
                                objectOrderPayments.OrderPaymentID = 0;
                                objectOrderPayments.OrderPaymentDateTime = DateTime.Now;
                                objectOrderPayments.OrderID = return_OrderID;
                                objectOrderPayments.PaymentTypeID = Convert.ToInt32(cbPaymentType.SelectedValue);
                                objectOrderPayments.PaymentAmount = objectOrders.TotalNetAmount;
                                objectOrderPayments.Remarks = "Cash Payment";
                                objectOrderPayments.IsRefund = 0;
                                objectOrderPayments.IsDeleted = 0;
                                OrderPayments_BLL OrderPaymentsBLL = new OrderPayments_BLL();
                                return_OrderPaymentID = OrderPaymentsBLL.InsertOrderPayments(objectOrderPayments);

                                tScope.Complete();
                            }

                        }

                    }

                    if (return_OrderPaymentID > 0)
                    {

                        Pagimprenta printReceipt = new Pagimprenta();
                        objectOrders.OrderID = return_OrderID;
                        string receiptText = printReceipt.PrintReceiptDetails(objectOrders, "Print");

                        if (!string.IsNullOrEmpty(receiptText))
                        {
                            frmPrintReceipt frm = new frmPrintReceipt();
                            frm.receiptStatus = "Print";
                            frm.RTBReceipt.Text = receiptText;
                            frm.Show();

                            //systemHelper.InformationMessage("Successfully Saved!");

                            frmOrderFinishDetails frmOrderFinish = new frmOrderFinishDetails();
                            frmOrderFinish.txtOrderNumber.Text = return_OrderID.ToString("D8");
                            frmOrderFinish.txtTotalAmount.Text = DoFormat(Convert.ToDecimal(txtTotalAmount.Text));
                            frmOrderFinish.txtAmountTendered.Text = DoFormat(Convert.ToDecimal(txtAmountTendered.Text));
                            frmOrderFinish.txtChange.Text = DoFormat(Convert.ToDecimal(txtChange.Text));
                            frmOrderFinish.ShowDialog();

                        }
                    }
                    else
                    {
                        systemHelper.ValidationMessage("No Record Found!");
                    }

                    RefreshField();
                    this.Close();
                    this.Dispose();

                    

                    this.mainFormPOS.refreshPOS_Click(sender,e);

                }
                else
                {
                    systemHelper.ValidationMessage("Invalid Amount, Please insert the correct amount!");
                    txtAmountTendered.Text = "0";
                    txtAmountTendered.Focus();
                    txtAmountTendered.SelectAll();
                }
            }
        }

        private void frmCashTender_Load(object sender, EventArgs e)
        {
            int top = 15;
            int left = 4;

            int dynamicButtonOnQueueCount = 0;

            //required parameters Top, Left, Name, BackColor
            DataTable dtCashDenominations = new DataTable();
            dtCashDenominations = GetAllCashDenominations();
            for (int i = 0; i < dtCashDenominations.Rows.Count; i++)
            {
                long cashDenominationID = Convert.ToInt32(dtCashDenominations.Rows[i]["CashDenominationID"].ToString());
                string CashDenominationCode = dtCashDenominations.Rows[i]["CashDenominationCode"].ToString();
                string Amount = dtCashDenominations.Rows[i]["Amount"].ToString();
                //====================================================
                GelButton button = new GelButton();
                button.Name = string.Format("btn{0}", cashDenominationID);
                button.Tag = cashDenominationID;
                button.Text = CashDenominationCode;
                button.ForeColor = Color.White;
                button.GradientTop = Color.FromArgb(1, 94, 186);
                button.GradientBottom = Color.FromArgb(1, 94, 186);
                button.Font = new Font("Verdana", 8, FontStyle.Bold);
                button.Size = new Size(80, 50);
                button.Left = left;
                button.Top = top;
                button.Click += new EventHandler(CashPayment_Click);
                gbCashDenomination.Controls.Add(button);

                dynamicButtonOnQueueCount = dynamicButtonOnQueueCount + 1;

                if (dynamicButtonOnQueueCount == 3)
                {
                    top += button.Height + 2;
                    left = 4;
                    dynamicButtonOnQueueCount = 0;
                }
                else
                {
                    left += button.Width + 2;
                }
            }

            #region "Button Exact Amount"
            GelButton btnExactAmount = new GelButton();
            btnExactAmount.Name = string.Format("btn{0}", DoFormat(Convert.ToDecimal(txtTotalAmount.Text)));
            btnExactAmount.Tag = DoFormat(Convert.ToDecimal(txtTotalAmount.Text));
            btnExactAmount.Text = DoFormat(Convert.ToDecimal(txtTotalAmount.Text));
            btnExactAmount.ForeColor = Color.White;
            btnExactAmount.GradientTop = Color.FromArgb(1, 94, 186);
            btnExactAmount.GradientBottom = Color.FromArgb(1, 94, 186);
            btnExactAmount.Font = new Font("Verdana", 8, FontStyle.Bold);
            btnExactAmount.Size = new Size(80, 50);
            btnExactAmount.Left = left;
            btnExactAmount.Top = top;
            btnExactAmount.Click += new EventHandler(CashPayment_Click);
            gbCashDenomination.Controls.Add(btnExactAmount);
            #endregion

            gbCashDenomination.Height = top + 20;
            //gelBtnExactAmount.Text = txtTotalAmount.Text;

            GetAllPaymentTypes();
        }

        private void CashPayment_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtAmountTendered.Text = btn.Text;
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

        private void gelBtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Cancel? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Close(); this.Dispose(); }
        }

        private void gelBtnClear_Click(object sender, EventArgs e)
        {
            txtAmountTendered.Text = "0.00";
        }

        private void gelBtnAmount_Click(object sender, EventArgs e)
        {

            frmAmount frm = new frmAmount(this);
            frm.ShowDialog();
            //gbEnterAmount.Visible = true;
            //gbEnterAmount.Top = 1;
            //gbEnterAmount.Left = 1;
            //gbEnterAmount.Width = 619;
            //gbEnterAmount.Height = 426;

            //txtAmount.Text = "";
            //txtAmount.Focus();
        }

        private void gelBtnClearAmount_Click(object sender, EventArgs e)
        {
            txtAmount.Text = "";
        }

        private void gelBtn0_Click(object sender, EventArgs e)
        {
            txtAmount.Text = txtAmount.Text + "0";
        }

        private void gelbtnPoint_Click(object sender, EventArgs e)
        {
            if (txtAmount.Text.Length < 1 || txtAmount.Text.Contains("."))
            {

            }
            else
            {
                txtAmount.Text = txtAmount.Text + ".";
            }
        }

        private void gelBtn1_Click(object sender, EventArgs e)
        {
            txtAmount.Text = txtAmount.Text + "1";
        }

        private void gelBtn2_Click(object sender, EventArgs e)
        {
            txtAmount.Text = txtAmount.Text + "2";
        }

        private void gelBtn3_Click(object sender, EventArgs e)
        {
            txtAmount.Text = txtAmount.Text + "3";
        }

        private void gelBtn4_Click(object sender, EventArgs e)
        {
            txtAmount.Text = txtAmount.Text + "4";
        }

        private void gelBtn5_Click(object sender, EventArgs e)
        {
            txtAmount.Text = txtAmount.Text + "5";
        }

        private void gelBtn6_Click(object sender, EventArgs e)
        {
            txtAmount.Text = txtAmount.Text + "6";
        }

        private void gelBtn7_Click(object sender, EventArgs e)
        {
            txtAmount.Text = txtAmount.Text + "7";
        }

        private void gelBtn8_Click(object sender, EventArgs e)
        {
            txtAmount.Text = txtAmount.Text + "8";
        }

        private void gelBtb9_Click(object sender, EventArgs e)
        {
            txtAmount.Text = txtAmount.Text + "9";
        }

        private void gelBtnOK_Click(object sender, EventArgs e)
        {
            txtAmountTendered.Text = txtAmount.Text;

            gbEnterAmount.Visible = false;
            txtAmount.Text = "";
        }

        private void gelButton1_Click(object sender, EventArgs e)
        {
            gbEnterAmount.Visible = false;
            txtAmount.Text = "";
        }

        private void txtAmountTendered_TextChanged(object sender, EventArgs e)
        {
        
            if (txtAmountTendered.Text.Length == 0)
            {
                txtAmountTendered.Text = "0.00";
                txtAmountTendered.SelectAll();
            }
            else
            {
                if (txtAmountTendered.TextLength > 9)
                {
                    txtAmountTendered.Text = txtAmountTendered.Text.Remove(0, 1);
                    txtAmountTendered.SelectionStart = txtAmountTendered.TextLength;
                }

                //add condtion later for cash display change, for other payment set to 'zero'
                txtChange.Text = (Convert.ToDecimal(txtAmountTendered.Text) - Convert.ToDecimal(txtTotalAmount.Text)).ToString();
            }
        }

        private void txtAmountTendered_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Space))
            { e.Handled = false; }
            else if (e.KeyChar == Convert.ToChar(Keys.Back))
            { e.Handled = false; }
            else { e.Handled = !AllowedKeysNumber.Contains(e.KeyChar); }
        }

    }
}
