using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TedSolutionBLL;
using TedSolutionBOL;

namespace TedSolutionPOS
{
    public partial class frmMain_Recall : Form
    {
        public frmMain_Recall()
        {
            InitializeComponent();
        }
        readonly string AllowedKeysNumber = "0123456789";

        private void GetOrderByParameters()
        {
            txtOrderID.Clear();

            TSPOS_Orders objectOrders = new TSPOS_Orders();
            objectOrders.IsDeleted = 0;
            objectOrders.OrderID = Convert.ToInt32(txtSearch.Text.Trim());
            objectOrders.OrderStatusID = Convert.ToInt32(cbOrderStatus.SelectedValue);
            Orders_BLL OrdersBLL = new Orders_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = OrdersBLL.GetOrderByIDStatus(objectOrders);
            //if (dgvList.Rows.Count > 0)
            //    dgvList.Columns[0].Visible = false;
        }


        private void GetAllOrderStatus()
        {
            TSPOS_OrderStatus objectOrderStatus = new TSPOS_OrderStatus();
            objectOrderStatus.IsActive = 1;
            objectOrderStatus.IsDeleted = 0;
            OrderStatus_BLL OrderStatusBLL = new OrderStatus_BLL();
            DataTable dtList = new DataTable();
            dtList = OrderStatusBLL.GetAllOrderStatus(objectOrderStatus);
            if (dtList.Rows.Count > 0)
            {
                cbOrderStatus.DataSource = dtList;
                cbOrderStatus.DisplayMember = "OrderStatusCode";
                cbOrderStatus.ValueMember = "OrderStatusID";
                cbOrderStatus.SelectedIndex = 0;
                
            }
        }

        private void GetOrderAllPendingOrderByStationID()
        {
            TSPOS_Orders objectOrders = new TSPOS_Orders();
            objectOrders.StoreStationID = SystemHelper.StoreStationID;

            Orders_BLL OrdersBLL = new Orders_BLL();
            DataTable dtList = new DataTable();
            dtList = OrdersBLL.GetOrderAllPendingOrderByStationID(objectOrders);
            if (dtList.Rows.Count > 0)
            {
                dgvList.DataSource = null;
                dgvList.DataSource = dtList;

            }
        }

        private void frmMain_Recall_Load(object sender, EventArgs e)
        {
            txtOrderID.Clear();
            dgvList.DataSource = null;
            dgvList.Rows.Clear();
            txtSearch.Focus();
            txtSearch.SelectAll();
            GetAllOrderStatus();
            GetOrderAllPendingOrderByStationID();
        }

        private void gelBtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to [Cancel]? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Close(); this.Dispose(); }
        }

        private void gelBtnFinish_Click(object sender, EventArgs e)
        {
            this.Close(); 
            this.Dispose(); 
        }


        private void gelBtnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            txtSearch.Focus();
        }

        private void gelBtn0_Click(object sender, EventArgs e)
        {
            txtSearch.Text = txtSearch.Text + "0";
        }

        private void gelBtn1_Click(object sender, EventArgs e)
        {
            txtSearch.Text = txtSearch.Text + "1";
        }

        private void gelBtn2_Click(object sender, EventArgs e)
        {
            txtSearch.Text = txtSearch.Text + "2";
        }

        private void gelBtn3_Click(object sender, EventArgs e)
        {
            txtSearch.Text = txtSearch.Text + "3";
        }

        private void gelBtn4_Click(object sender, EventArgs e)
        {
            txtSearch.Text = txtSearch.Text + "4";
        }

        private void gelBtn5_Click(object sender, EventArgs e)
        {
            txtSearch.Text = txtSearch.Text + "5";
        }

        private void gelBtn6_Click(object sender, EventArgs e)
        {
            txtSearch.Text = txtSearch.Text + "6";
        }

        private void gelBtn7_Click(object sender, EventArgs e)
        {
            txtSearch.Text = txtSearch.Text + "7";
        }

        private void gelBtn8_Click(object sender, EventArgs e)
        {
            txtSearch.Text = txtSearch.Text + "8";
        }

        private void gelBtb9_Click(object sender, EventArgs e)
        {
            txtSearch.Text = txtSearch.Text + "9";
        }

        private void gelBtnSearch_Click(object sender, EventArgs e)
        {
            SystemHelper hp = new SystemHelper();
            if (txtSearch.Text.Trim().Length == 0)
            {
                hp.ValidationMessage("Please input [Order Number]");
                txtSearch.Focus();
                txtSearch.SelectAll();
            }
            else
            {
                GetOrderByParameters();
            }
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Space))
            { e.Handled = false; }
            else if (e.KeyChar == Convert.ToChar(Keys.Back))
            { e.Handled = false; }
            else if (e.KeyChar == Convert.ToChar(Keys.Enter))
            { gelBtnSearch_Click(sender, e); }
            else { e.Handled = !AllowedKeysNumber.Contains(e.KeyChar); }
        }

        private void cbOrderStatus_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cbOrderStatus.SelectedIndex == 0) //pending
            {
                gelBtnPrintOrderSlip.Enabled = true;
                gelBtnPrintBill.Enabled = false;
                gelBtnViewDetails.Enabled = true;
                
            }
            else if (cbOrderStatus.SelectedIndex == 1) //settled
            {
                gelBtnPrintOrderSlip.Enabled = false;
                gelBtnPrintBill.Enabled = true;
                gelBtnViewDetails.Enabled = false;

            }
            else
            {
                gelBtnPrintOrderSlip.Enabled = true;
                gelBtnPrintBill.Enabled = true;
                gelBtnViewDetails.Enabled = false;

            }
        }

        private void gelBtnPrintOrderSlip_Click(object sender, EventArgs e)
        {
            SystemHelper hp = new SystemHelper();
            if (txtOrderID.Text.Trim().Length == 0 && dgvList.Rows.Count == 0)
            {
                hp.ValidationMessage("Please input [Order Number]");
                txtSearch.Focus();
                txtSearch.SelectAll();
            }
            else
            {
                if (txtOrderID.Text.Trim().Length > 0)
                {
                    DataTable dtOrderParam = new DataTable();
                    Pagimprenta printReceipt = new Pagimprenta();
                    TSPOS_Orders obj = new TSPOS_Orders();
                    obj.IsDeleted = 0;
                    obj.OrderID = Convert.ToInt32(txtOrderID.Text.Trim());
                    Orders_BLL OrdersBLL = new Orders_BLL();
                    dtOrderParam = OrdersBLL.GetOrderByID(obj);
                    if (dtOrderParam.Rows.Count > 0)
                    {
                        TSPOS_Orders objectOrders = new TSPOS_Orders();
                        objectOrders.OrderID = Convert.ToInt32(txtOrderID.Text.Trim());
                        objectOrders.OrderDateTime = Convert.ToDateTime(dtOrderParam.Rows[0]["OrderDateTime"].ToString());
                        objectOrders.StoreStationID = Convert.ToInt32(dtOrderParam.Rows[0]["StoreStationID"].ToString());
                        objectOrders.TableSetID = Convert.ToInt32(dtOrderParam.Rows[0]["TableSetID"].ToString());
                        objectOrders.CustomerID = Convert.ToInt32(dtOrderParam.Rows[0]["CustomerID"].ToString());
                        objectOrders.OrderStatusID = Convert.ToInt32(dtOrderParam.Rows[0]["OrderStatusID"].ToString());
                        objectOrders.TotalQuantity = Convert.ToDecimal(dtOrderParam.Rows[0]["TotalQuantity"].ToString());
                        objectOrders.TotalTaxAmount = Convert.ToDecimal(dtOrderParam.Rows[0]["TotalTaxAmount"].ToString());
                        objectOrders.TotalOrderAmount = Convert.ToDecimal(dtOrderParam.Rows[0]["TotalOrderAmount"].ToString());
                        objectOrders.TotalDiscountAmount = Convert.ToDecimal(dtOrderParam.Rows[0]["TotalDiscountAmount"].ToString());
                        objectOrders.TotalPromoAmount = Convert.ToDecimal(dtOrderParam.Rows[0]["TotalPromoAmount"].ToString());
                        objectOrders.TotalNetAmount = Convert.ToDecimal(dtOrderParam.Rows[0]["TotalNetAmount"].ToString());
                        objectOrders.AmountTender = Convert.ToDecimal(dtOrderParam.Rows[0]["AmountTender"].ToString());
                        objectOrders.Change = Convert.ToDecimal(dtOrderParam.Rows[0]["Change"].ToString());

                        string receiptText = printReceipt.PrintOrderSlipDetails(objectOrders, "Reprint");

                        if (!string.IsNullOrEmpty(receiptText))
                        {
                            frmPrintReceipt frm = new frmPrintReceipt();
                            frm.receiptStatus = "Reprint";
                            frm.RTBReceipt.Text = receiptText;
                            frm.ShowDialog();

                            //systemHelper.InformationMessage("Successfully Saved!");
                        }
                    }
                }
                else 
                {
                    hp.ValidationMessage("Please Select Orders.");
                }
                
            }
        }

        private void gelBtnPrintBill_Click(object sender, EventArgs e)
        {
            SystemHelper hp = new SystemHelper();
            if (txtOrderID.Text.Trim().Length == 0 &&  dgvList.Rows.Count == 0)
            {
                hp.ValidationMessage("Please input [Order Number]");
                txtSearch.Focus();
                txtSearch.SelectAll();
            }
            else
            {
                if (txtOrderID.Text.Trim().Length > 0)
                {
                    DataTable dtOrderParam = new DataTable();
                    Pagimprenta printReceipt = new Pagimprenta();
                    TSPOS_Orders obj = new TSPOS_Orders();
                    obj.IsDeleted = 0;
                    obj.OrderID = Convert.ToInt32(txtOrderID.Text.Trim());
                    Orders_BLL OrdersBLL = new Orders_BLL();
                    dtOrderParam = OrdersBLL.GetOrderByID(obj);
                    if (dtOrderParam.Rows.Count > 0)
                    {
                        TSPOS_Orders objectOrders = new TSPOS_Orders();
                        objectOrders.OrderID = Convert.ToInt32(txtOrderID.Text.Trim());
                        objectOrders.OrderDateTime = Convert.ToDateTime(dtOrderParam.Rows[0]["OrderDateTime"].ToString());
                        objectOrders.StoreStationID = Convert.ToInt32(dtOrderParam.Rows[0]["StoreStationID"].ToString());
                        objectOrders.TableSetID = Convert.ToInt32(dtOrderParam.Rows[0]["TableSetID"].ToString());
                        objectOrders.CustomerID = Convert.ToInt32(dtOrderParam.Rows[0]["CustomerID"].ToString());
                        objectOrders.OrderStatusID = Convert.ToInt32(dtOrderParam.Rows[0]["OrderStatusID"].ToString());
                        objectOrders.TotalQuantity = Convert.ToDecimal(dtOrderParam.Rows[0]["TotalQuantity"].ToString());
                        objectOrders.TotalTaxAmount = Convert.ToDecimal(dtOrderParam.Rows[0]["TotalTaxAmount"].ToString());
                        objectOrders.TotalOrderAmount = Convert.ToDecimal(dtOrderParam.Rows[0]["TotalOrderAmount"].ToString());
                        objectOrders.TotalDiscountAmount = Convert.ToDecimal(dtOrderParam.Rows[0]["TotalDiscountAmount"].ToString());
                        objectOrders.TotalPromoAmount = Convert.ToDecimal(dtOrderParam.Rows[0]["TotalPromoAmount"].ToString());
                        objectOrders.TotalNetAmount = Convert.ToDecimal(dtOrderParam.Rows[0]["TotalNetAmount"].ToString());
                        objectOrders.AmountTender = Convert.ToDecimal(dtOrderParam.Rows[0]["AmountTender"].ToString());
                        objectOrders.Change = Convert.ToDecimal(dtOrderParam.Rows[0]["Change"].ToString());

                        string receiptText = printReceipt.PrintReceiptDetails(objectOrders, "Reprint");

                        if (!string.IsNullOrEmpty(receiptText))
                        {
                            frmPrintReceipt frm = new frmPrintReceipt();
                            frm.receiptStatus = "Reprint";
                            frm.RTBReceipt.Text = receiptText;
                            frm.ShowDialog();
                        }
                    }
                }
                else
                {
                    hp.ValidationMessage("Please Select Orders.");
                }
            }
        }

        private void gelBtnViewDetails_Click(object sender, EventArgs e)
        {
            SystemHelper hp = new SystemHelper();
            if (txtOrderID.Text.Trim().Length == 0 && dgvList.Rows.Count == 0)
            {
                hp.ValidationMessage("Please input [Order Number]");
                txtSearch.Focus();
                txtSearch.SelectAll();
            }
            else
            {
                if (MessageBox.Show("are you sure you want to View on [POS/Ordering Screen]? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    //frmPOS_OrderType frm = new frmPOS_OrderType(this);
                    //frm.ShowDialog();
                }
                //GetOrderByParameters();
            }
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtOrderID.Clear();

            int i = dgvList.CurrentRow.Index;
            txtOrderID.Text = dgvList.Rows[i].Cells["OrderNo"].Value.ToString();
        }

       
    }
}
