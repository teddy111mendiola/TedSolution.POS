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
    public partial class frmPOS : Form
    {
        public frmPOS()
        {
            InitializeComponent();
        }

        decimal public_totalQuantity = 0;
        decimal public_totalAmountDue = 0;

        //CheckBox lastChecked;
        private void refreshPOS()
        {
            txtStoreStationID.Text = SystemHelper.StoreStationID.ToString();
            txtCashierCode.Text = SystemHelper.CurrentUserCode.ToString();

            txtDiscount.ReadOnly = true;
            txtServiceCharge.ReadOnly = true;
            txtTax.ReadOnly = true;
            txtAmounDue.ReadOnly = true;

            int top = 0;
            int left = 4;

            //required parameters Top, Left, Name, BackColor
            DataTable dtMenuCategory = new DataTable();
            dtMenuCategory = getAllMenuCategories();
            for (int i = 0; i < dtMenuCategory.Rows.Count; i++)
            {
                long menuCategoryID = Convert.ToInt32(dtMenuCategory.Rows[i]["MenuCategoryID"].ToString());
                string menuCategoryName = dtMenuCategory.Rows[i]["Description"].ToString();
                //panelMenuCategory.Dock = DockStyle.Left;

                GelButton button = new GelButton();
                //CheckBox button = new CheckBox();

                button.Padding = new Padding(20, 3, 20, 3);
                button.FlatStyle = FlatStyle.Flat;
                //button.ForeColor = Color.White;
                //button.BackColor = Color.Silver;
                button.ForeColor = Color.White;
                button.GradientTop = Color.FromArgb(192, 64, 0);
                button.GradientBottom = Color.FromArgb(192, 64, 0);
                //button.Appearance = Appearance.Button;
                //button.FlatStyle = FlatStyle.Flat;
                string[] splitmenuCategoryName = menuCategoryName.Split('|');
                string newMenuCategoryName = "";
                for (int x = 0; x < splitmenuCategoryName.Count(); x++)
                {
                    newMenuCategoryName = newMenuCategoryName + splitmenuCategoryName[x] + System.Environment.NewLine;
                }

                button.Text = newMenuCategoryName;
                button.Tag = menuCategoryID;
                //button.Text = dr[10].ToString();
                button.Font = new Font("Verdana", 6, FontStyle.Bold);
                button.Size = new Size(90, 53);
                button.AutoEllipsis = true;

                button.Left = left;
                button.Top = top;
                //button.Size = new Size(200, 85);
                //this.Controls.Add(button);
                button.Click += new EventHandler(MenuItemSelection_Click);
                panelMenuCategoryHeader.Controls.Add(button);
                top += button.Height + 2;

                menuCategoryID = 0;
            }

            txtTableSet.Clear();
            txtTableSetID.Clear();

            txtOrderTypes.Text = "DINE-IN";
            txtOrderTypeID.Text = "1";

            txtDiscount.Text = "0.00";
            txtServiceCharge.Text = "0.00";
            txtTax.Text = "0.00";
            txtAmounDue.Text = "0.00";

            dgvList.DataSource = null;
            dgvList.Rows.Clear();

            public_totalAmountDue = 0;
            public_totalQuantity = 0;
            
        }

        private void frmPOS_Load(object sender, EventArgs e)
        {
            refreshPOS();
        }

        #region "Functions"

        private DataTable GetMenuItemByMenuCategoryID(long MenuCategoryID)
        {
            DataTable dtReturn = new DataTable();
            try
            {

                TSPOS_MenuItems objectMenuItems = new TSPOS_MenuItems();
                objectMenuItems.IsActive = 1;
                objectMenuItems.IsDeleted = 0;
                objectMenuItems.MenuCategoryID = MenuCategoryID;
                MenuItems_BLL MenuItemsBLL = new MenuItems_BLL();
                dtReturn = MenuItemsBLL.GetMenuItemByMenuCategoryID(objectMenuItems);

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dtReturn;

        }

        private DataTable getAllMenuCategories()
        {
            DataTable dtReturn = new DataTable();
            try
            {
                TSPOS_MenuCategories objectMenuCategeries = new TSPOS_MenuCategories();
                objectMenuCategeries.IsActive = 1;
                objectMenuCategeries.IsDeleted = 0;
                MenuCategories_BLL MenuCategoriesBLL = new MenuCategories_BLL();
                dtReturn = MenuCategoriesBLL.GetAllMenuCategories(objectMenuCategeries);

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dtReturn;
        }

        private void MenuItemSelection_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            SelectMenuItemByMenuCategoryID(Convert.ToInt32(btn.Tag.ToString()));

            //CheckBox activeCheckBox = sender as CheckBox;
            //if (activeCheckBox != lastChecked && lastChecked != null) lastChecked.Checked = false;
            //lastChecked = activeCheckBox.Checked ? activeCheckBox : null; 
        }

        private void MenuItemOrder_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            string[] splitMenuItemTag = btn.Tag.ToString().Split('|');
            long menuItemID = Convert.ToInt32(splitMenuItemTag[0]);
            string menuItemName = btn.Text;
            decimal menuItemPrice = Convert.ToDecimal(splitMenuItemTag[1]);
            int selectQuantity = Convert.ToInt32(txtSelectQuantity.Text);
            decimal totalPrice = Convert.ToDecimal(menuItemPrice * selectQuantity);

            AddItemIntoDataGrid(menuItemID, menuItemName, menuItemPrice, selectQuantity, totalPrice);
        }

        private void SelectMenuItemByMenuCategoryID(long MenuCategoryID)
        {

            int topSubMenu = 2;
            int leftSubMenu = 6;
            panelMenuItem.Controls.Clear();
            //required parameters Top, Left, Name, BackColor
            DataTable dtMenuItem = new DataTable();
            dtMenuItem = GetMenuItemByMenuCategoryID(MenuCategoryID);
            if (dtMenuItem.Rows.Count > 0)
            {
                int dynamicButtonOnQueueCount = 0;
                for (int i = 0; i < dtMenuItem.Rows.Count; i++)
                {
                    string menuItemID = dtMenuItem.Rows[i]["MenuItemID"].ToString();
                    string menuItemName = dtMenuItem.Rows[i]["Description"].ToString();
                    string menuItemPrice = dtMenuItem.Rows[i]["Price"].ToString();
                    //panelMenuItem.Dock = DockStyle.Left;
                    GelButton button = new GelButton();

                    button.Padding = new Padding(20, 3, 20, 3);
                    button.FlatStyle = FlatStyle.Flat;
                    //button.ForeColor = Color.White;
                    //button.BackColor = Color.Green;
                    button.ForeColor = Color.White;
                    button.GradientTop = Color.DarkCyan;
                    button.GradientBottom = Color.DarkCyan;

                    string[] splitMenuItemName = menuItemName.Split('|');
                    string newMenuItemName = "";
                    for (int x = 0; x < splitMenuItemName.Count(); x++)
                    {
                        newMenuItemName = newMenuItemName + splitMenuItemName[x] + System.Environment.NewLine;
                    }

                    button.Text = newMenuItemName; //"button " + i;
                    button.Tag = menuItemID + "|" + menuItemPrice;
                    //button.Text = dr[10].ToString();
                    button.Font = new Font("Verdana", 6, FontStyle.Bold);
                    button.Size = new Size(90, 53);
                    button.AutoEllipsis = true;

                    button.Left = leftSubMenu;
                    button.Top = topSubMenu;
                    //button.Size = new Size(200, 85);
                    //this.Controls.Add(button);
                    button.Click += new EventHandler(MenuItemOrder_Click); //change your action event here
                    panelMenuItem.Controls.Add(button);

                    dynamicButtonOnQueueCount = dynamicButtonOnQueueCount + 1;

                    if (dynamicButtonOnQueueCount == 4)
                    {
                        topSubMenu += button.Height + 2;
                        leftSubMenu = 6;

                        dynamicButtonOnQueueCount = 0;
                    }
                    else
                    {
                        leftSubMenu += button.Width + 2;
                    }
                }
            }
        }

        private void AddItemIntoDataGrid(long menuItemID, string menuItem, decimal price, int quantity, decimal totalPrice)
        {

            int duplicateMenuItemID = 0;
            decimal totalQty = 0;
            decimal totalAmountDue = 0;


            for (int i = 0; i < dgvList.Rows.Count; i++)
            {
                long select_MenuItemID = Convert.ToInt32(dgvList.Rows[i].Cells["MenuItemID"].Value.ToString());
                if (select_MenuItemID == menuItemID)
                {
                    duplicateMenuItemID = 1;
                }
            }

            if (duplicateMenuItemID == 0)
            {
                //### add Menu Item
                dgvList.Rows.Add(menuItem, price, quantity, totalPrice, menuItemID);
            }
            else if (duplicateMenuItemID == 1)
            {
                for (int i = 0; i < dgvList.Rows.Count; i++)
                {
                    long select_MenuItemID = Convert.ToInt32(dgvList.Rows[i].Cells["MenuItemID"].Value.ToString());
                    if (select_MenuItemID == menuItemID)
                    {
                        //### update Menu Item
                        DataGridViewRow newDataRow = dgvList.Rows[i];
                        newDataRow.Cells["Qty"].Value = Convert.ToInt32(newDataRow.Cells["Qty"].Value.ToString()) + quantity;
                        newDataRow.Cells["Total"].Value = Convert.ToDecimal(newDataRow.Cells["Total"].Value.ToString()) + totalPrice;
                    }
                }
            }


            for (int i = 0; i < dgvList.Rows.Count; i++)
            {
                decimal qty = Convert.ToDecimal(dgvList.Rows[i].Cells["Qty"].Value.ToString());
                decimal total = Convert.ToDecimal(dgvList.Rows[i].Cells["Total"].Value.ToString());

                totalQty = totalQty + qty;
                totalAmountDue = totalAmountDue + total;
            }

            txtAmounDue.Text = DoFormat(totalAmountDue);

            public_totalQuantity = totalQty;
            public_totalAmountDue = totalAmountDue;

        }

        public string DoFormat(decimal myNumber)
        {
            return string.Format("{0:0.00}", myNumber);
        }
        #endregion


        #region "Buttons"
        private void gelBtn1_Click(object sender, EventArgs e)
        {
            txtSelectQuantity.Text = "1";
        }

        private void gelBtn2_Click(object sender, EventArgs e)
        {
            txtSelectQuantity.Text = "2";
        }

        private void gelBtn3_Click(object sender, EventArgs e)
        {
            txtSelectQuantity.Text = "3";
        }

        private void gelBtn4_Click(object sender, EventArgs e)
        {
            txtSelectQuantity.Text = "4";
        }

        private void gelBtn5_Click(object sender, EventArgs e)
        {
            txtSelectQuantity.Text = "5";
        }

        private void gelBtn6_Click(object sender, EventArgs e)
        {
            txtSelectQuantity.Text = "6";
        }
        private void gelBtn7_Click(object sender, EventArgs e)
        {
            txtSelectQuantity.Text = "7";
        }

        private void gelBtn8_Click(object sender, EventArgs e)
        {
            txtSelectQuantity.Text = "8";
        }

        private void gelBtb9_Click(object sender, EventArgs e)
        {
            txtSelectQuantity.Text = "9";
        }
        private void getBtnDel_Click(object sender, EventArgs e)
        {
            txtSelectQuantity.Text = "1";
        }

        private void gelBtnBack_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to go [Back] to [Main Form]? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Close(); this.Dispose(); }
        }
        #endregion

        private void gelBtnCashTender_Click(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(txtAmounDue.Text) > 0 || dgvList.Rows.Count > 0)
            {
                frmCashTender frm = new frmCashTender(this);
                frm.txtTotalAmount.Text = DoFormat(public_totalAmountDue); //public_totalAmountDue.ToString();
                frm.txtTotalQuantity.Text = public_totalQuantity.ToString();
                frm.ShowDialog();
            }
            else
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ValidationMessage("Cannot Proceed, No Orders Found.");
            }

            //frm.dtOrderDetails.da
        }

        private void gelBtnQty_Click(object sender, EventArgs e)
        {
            
            FrmPOS_Quantity frm = new FrmPOS_Quantity(this);
            frm.ShowDialog();

        }

        private void gelBtnClearOrder_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to [Clear Order] Screen? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                refreshPOS();
            }
            
        }

        #region "Assign object to be available into other forms"
        public DataGridView dgvList_holder
        {
            get { return dgvList; }
            set { dgvList = value; }
        }

        public TextBox txtSelectQuantity_holder
        {
            get { return txtSelectQuantity; }
            set { txtSelectQuantity = value; }
        }

        public TextBox txtAmounDue_holder
        {
            get { return txtAmounDue; }
            set { txtAmounDue = value; }
        }

        public TextBox txtTax_holder
        {
            get { return txtTax; }
            set { txtTax = value; }
        }

        public TextBox txtSurcharge_holder
        {
            get { return txtServiceCharge; }
            set { txtServiceCharge = value; }
        }

        public TextBox txtDiscount_holder
        {
            get { return txtDiscount; }
            set { txtDiscount = value; }
        }

        public string txtOrderTypes_holder
        {
            get { return txtOrderTypes.Text; }
            set { txtOrderTypes.Text = value; }
        }

        public string txtOrderTypeID_holder
        {
            get { return txtOrderTypeID.Text; }
            set { txtOrderTypeID.Text = value; }
        }

        public string txtTableSet_holder
        {
            get { return txtTableSet.Text; }
            set { txtTableSet.Text = value; }
        }

        public string txtTableSetID_holder
        {
            get { return txtTableSetID.Text; }
            set { txtTableSetID.Text = value; }
        }

        public string txtServiceChargeID_holder
        {
            get { return txtServiceChargeID.Text; }
            set { txtServiceChargeID.Text = value; }
        }

        public string txtDiscountID_holder
        {
            get { return txtDiscountID.Text; }
            set { txtDiscountID.Text = value; }
        }
        #endregion

        public void refreshPOS_Click(object sender, EventArgs e)
        {
            refreshPOS();
        }

        private void getBtnVoid_Click(object sender, EventArgs e)
        {
            if (dgvList.Rows.Count > 0)
            {
                frmPOS_Void frm = new frmPOS_Void(this);
                frm.ShowDialog();
            }
            else
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ValidationMessage("Cannot Proceed, No Orders Found.");
            }
        }

        private void gelBtnOrderType_Click(object sender, EventArgs e)
        {

            //if (MessageBox.Show("Change [Order Type]? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            //{
                frmPOS_OrderType frm = new frmPOS_OrderType(this);
                frm.ShowDialog();
            //}

        }

        private void gelBtnTableSet_Click(object sender, EventArgs e)
        {
            if (txtTableSet.Text.Length > 0)
            {
                //if (MessageBox.Show("Change [Table Set]? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                //{
                    frmPOS_TableSet frm = new frmPOS_TableSet(this);
                    frm.ShowDialog();
                //}
            }
            else
            {
                frmPOS_TableSet frm = new frmPOS_TableSet(this);
                frm.ShowDialog();
            }
        }

        private void gelBtnDone_Click(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(txtAmounDue.Text) > 0 || dgvList.Rows.Count > 0)
            {
                //frmCashTender frm = new frmCashTender(this);
                //frm.txtTotalAmount.Text = public_totalAmountDue.ToString();
                //frm.txtTotalQuantity.Text = public_totalQuantity.ToString();
                //frm.ShowDialog();
                if (MessageBox.Show("Are you sure you want to [Done]? \r\nThe Order will assign as [Pending Order]. \r\nThe Order will display in [Recall Order] List.", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                { 
                    //this.Close(); 
                    //this.Dispose(); 

                    TSPOS_Orders objectOrders = new TSPOS_Orders();
                    TSPOS_OrderDetails objectOrderDetails = new TSPOS_OrderDetails();

                    SystemHelper systemHelper = new SystemHelper();
                    if (MessageBox.Show("Are you sure you want to Done? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                            using (TransactionScope tScope = new TransactionScope())
                            {
                                long return_OrderID = 0;
                                objectOrders = new TSPOS_Orders();
                                objectOrders.OrderID = 0;
                                objectOrders.OrderDateTime = DateTime.Now;
                                objectOrders.StoreStationID = SystemHelper.StoreStationID;

                                if (!string.IsNullOrEmpty(txtTableSetID.Text))
                                {
                                    objectOrders.TableSetID = Convert.ToInt32(txtTableSetID.Text);
                                }

                                objectOrders.CustomerID = 0;
                                objectOrders.OrderStatusID = 1;
                                objectOrders.TotalQuantity = Convert.ToDecimal(public_totalQuantity);
                                objectOrders.TotalTaxAmount = Convert.ToDecimal(txtTax.Text);
                                objectOrders.TotalOrderAmount = Convert.ToDecimal(txtAmounDue.Text);
                                objectOrders.TotalDiscountAmount = Convert.ToDecimal(txtDiscount.Text);
                                objectOrders.TotalPromoAmount = 0;
                                objectOrders.TotalNetAmount = Convert.ToDecimal(txtAmounDue.Text);
                                objectOrders.AmountTender = 0;
                                objectOrders.Change = 0;
                                objectOrders.IsVoided = 0;
                                objectOrders.IsRefund = 0;
                                objectOrders.IsDeleted = 0;
                                objectOrders.CreatedBy = SystemHelper.CurrentUserID;
                                Orders_BLL OrdersBLL = new Orders_BLL();
                                return_OrderID = OrdersBLL.InsertOrders(objectOrders);
                                if (return_OrderID > 0)
                                {
                                    int orderDetailsCount = 0;
                                    long return_OrderDetailID = 0;
                                    for (int i = 0; i < dgvList.Rows.Count; i++)
                                    {
                                        long menuItemID = Convert.ToInt32(dgvList.Rows[i].Cells["MenuItemID"].Value.ToString());
                                        string item = dgvList.Rows[i].Cells["Item"].Value.ToString();
                                        decimal price = Convert.ToDecimal(dgvList.Rows[i].Cells["Price"].Value.ToString());
                                        decimal qty = Convert.ToDecimal(dgvList.Rows[i].Cells["Qty"].Value.ToString());
                                        decimal total = Convert.ToDecimal(dgvList.Rows[i].Cells["Total"].Value.ToString());


                                        objectOrderDetails = new TSPOS_OrderDetails();
                                        objectOrderDetails.OrderDetailID = 0;
                                        objectOrderDetails.OrderDetailDateTime = DateTime.Now;
                                        objectOrderDetails.OrderID = return_OrderID;
                                        objectOrderDetails.OrderTypeID = Convert.ToInt32(txtOrderTypeID.Text);// Convert.ToInt32(this.mainFormPOS.txtOrderTypeID_holder);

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

                                        Pagimprenta printReceipt = new Pagimprenta();
                                        objectOrders.OrderID = return_OrderID;
                                        string receiptText = printReceipt.PrintOrderSlipDetails(objectOrders, "Print");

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
                            }

                            refreshPOS_Click(sender,e);

                       
                    }
                }
            }
            else
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ValidationMessage("Cannot Proceed, No Orders Found.");
            }
            
        }

        private void gelBtnSettle_Click(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(txtAmounDue.Text) > 0 || dgvList.Rows.Count > 0)
            {
                //frmCashTender frm = new frmCashTender(this);
                //frm.txtTotalAmount.Text = public_totalAmountDue.ToString();
                //frm.txtTotalQuantity.Text = public_totalQuantity.ToString();
                //frm.ShowDialog();
            }
            else
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ValidationMessage("Cannot Proceed, No Orders Found.");
            }
        }

        private void gelBtnServiceCharge_Click(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(txtAmounDue.Text) > 0 || dgvList.Rows.Count > 0)
            {

                frmPOS_ServiceCharge frm = new frmPOS_ServiceCharge(this);
                frm.ShowDialog();

            }
            else
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ValidationMessage("Cannot Proceed, No Orders Found.");
            }
        }

        private void gelBtnDiscount_Click(object sender, EventArgs e)
        {
            if (Convert.ToDecimal(txtAmounDue.Text) > 0 || dgvList.Rows.Count > 0)
            {

                frmPOS_Discount frm = new frmPOS_Discount(this);
                frm.ShowDialog();

            }
            else
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ValidationMessage("Cannot Proceed, No Orders Found.");
            }
        }

        private void gelBtnRecallOrder_Click(object sender, EventArgs e)
        {
            frmMain_Recall frm = new frmMain_Recall();
            frm.ShowDialog();
        }

        private void gelBtnUp_Click(object sender, EventArgs e)
        {
            Point current = panelMenuCategoryHeader.AutoScrollPosition;
            Point scrolled = new Point(current.X, -current.Y - 100);
            panelMenuCategoryHeader.AutoScrollPosition = scrolled;
        }

        private void gelBtnDown_Click(object sender, EventArgs e)
        {
            //scroll down
            Point current = panelMenuCategoryHeader.AutoScrollPosition;
            Point scrolled = new Point(current.X, -current.Y + 100);
            panelMenuCategoryHeader.AutoScrollPosition = scrolled;
        }

       
        //public string AmounDue
        //{
        //    get { return txtAmounDue.Text; }
        //    set { txtAmounDue.Text = value; }
        //}

        //public decimal Quantity
        //{
        //    get { return public_totalQuantity; }
        //    set { public_totalQuantity = value; }
        //}

        


    }
}
