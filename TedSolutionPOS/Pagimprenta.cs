using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using TedSolutionBLL;
using TedSolutionBOL;
namespace TedSolutionPOS
{
    class Pagimprenta
    {
        string StrPrint = "";
        string ReceiptText = "";

        public string MidSpace(string CLen)
        {
            int totlen = 0;
            int totSpace = 0;

            if (CLen.Length > 40)
            {
                CLen = Left(CLen, 40);
            }

            totlen = CLen.Length;
            totSpace = (40 - totlen) / 2;
            string strSpace = new string(' ', totSpace);

            StrPrint = strSpace + CLen;
            return StrPrint;
        }


        public string LeftSpace(string CLen)
        {
            int totlen = 0;
            int totSpace = 0;

            if (CLen.Length > 40)
            {
                CLen = Left(CLen, 40);
            }
            StrPrint = CLen;
            return StrPrint;
        }

        public string getSpace(string LLEn, string Rlen)
        {
            int totSpace = 0;

            if (LLEn.Length > 25)
            {
                LLEn = Left(LLEn, 25);
            }
            if (Rlen.Length > 25)
            {
                Rlen = Left(Rlen, 25);
            }
            totSpace = 40 - (LLEn.Length + Rlen.Length);
            if (totSpace < 0)
            {
                StrPrint = Left(LLEn, 18) + " " + Left(Rlen, 18);
                return StrPrint;
            }
            string strSpace = new string(' ', totSpace);

            StrPrint = LLEn + strSpace + Rlen;
            return StrPrint;
        }
        public string PrintFooter()
        {
            DataTable _dtReceipts = new DataTable();

            //TSPOS_Receipts objReceipts, TSPOS_Store objStore
            TSPOS_Receipts objReceipts = new TSPOS_Receipts();
            objReceipts.IsActive = 1;
            objReceipts.IsDeleted = 0;
            objReceipts.ReceiptID = 1;
            Receipts_BLL ReceiptsBLL = new Receipts_BLL();
            _dtReceipts = ReceiptsBLL.GetReceiptByID(objReceipts);

            string ReturnValue = "";
            ReceiptText = "";

            string[] splitReceiptFooter = _dtReceipts.Rows[0]["ReceiptFooter"].ToString().Split('|');
            for (int x = 0; x < splitReceiptFooter.Count(); x++)
            {
                MidSpace(splitReceiptFooter[x]); //split to "|"
                ReceiptText = ReceiptText + StrPrint + "\r\n";

            }

            ReturnValue = ReceiptText;
            return ReturnValue;
        }

        public string PrintHeader()
        {
            DataTable _dtReceipts = new DataTable();

            //TSPOS_Receipts objReceipts, TSPOS_Store objStore
            TSPOS_Receipts objReceipts = new TSPOS_Receipts();
            objReceipts.IsActive = 1;
            objReceipts.IsDeleted = 0;
            objReceipts.ReceiptID = 1;
            Receipts_BLL ReceiptsBLL = new Receipts_BLL();
            _dtReceipts = ReceiptsBLL.GetReceiptByID(objReceipts);

            string ReturnValue = "";
            ReceiptText = "";

            //ReceiptText = ReceiptText + "\r\n";
            //ReceiptText = ReceiptText + "\r\n";
            //ReceiptText = ReceiptText + "\r\n";
            //ReceiptText = ReceiptText + "\r\n";
            //ReceiptText = ReceiptText + "\r\n";
            //ReceiptText = ReceiptText + "\r\n";
            //ReceiptText = ReceiptText + "\r\n";


            //MidSpace(_dtReceipts.Rows[0]["ReceiptHeader"].ToString());
            //ReceiptText = ReceiptText + StrPrint + "\r\n";

            string[] splitReceiptHeader = _dtReceipts.Rows[0]["ReceiptHeader"].ToString().Split('|');
            for (int x = 0; x < splitReceiptHeader.Count(); x++)
            {
                MidSpace(splitReceiptHeader[x]); //split to "|"
                ReceiptText = ReceiptText + StrPrint + "\r\n";

            }

            DataTable dtStore = new DataTable();
            TSPOS_Store objStore = new TSPOS_Store();
            objStore.IsActive = 1;
            objStore.IsDeleted = 0;
            objStore.StoreID = 1;
            Store_BLL StoreBLL = new Store_BLL();
            dtStore = StoreBLL.GetStoreByID(objStore);

            //MidSpace(String.Format("{0} {1}", dtStore.Rows[0]["StoreCode"].ToString(), dtStore.Rows[0]["StoreName"].ToString()));
            //ReceiptText = ReceiptText + StrPrint + "\r\n";

            //MidSpace(dtStore.Rows[0]["Address"].ToString()); //split to "|"
            //ReceiptText = ReceiptText + StrPrint + "\r\n";

            //MidSpace( dtStore.Rows[0]["StoreName"].ToString());
            //ReceiptText = ReceiptText + StrPrint + "\r\n";

            string[] splitStoreName = dtStore.Rows[0]["StoreName"].ToString().Split('|');
            for (int x = 0; x < splitStoreName.Count(); x++)
            {
                MidSpace(splitStoreName[x]); //split to "|"
                ReceiptText = ReceiptText + StrPrint + "\r\n";

            }

            string[] splitAddress = dtStore.Rows[0]["Address"].ToString().Split('|');
            for (int x = 0; x < splitAddress.Count(); x++)
            {
                MidSpace(splitAddress[x]); //split to "|"
                ReceiptText = ReceiptText + StrPrint + "\r\n";

            }
            //MidSpace(String.Format("TAX #:{0}", dtStore.Rows[0]["TaxNumber"].ToString()));
            //ReceiptText = ReceiptText + StrPrint + "\r\n";

            //MidSpace(String.Format("TEL #:{0}", dtStore.Rows[0]["ContactNumber"].ToString()));
            //ReceiptText = ReceiptText + StrPrint + "\r\n";

            string[] splitContactNumber = dtStore.Rows[0]["ContactNumber"].ToString().Split('|');
            for (int x = 0; x < splitContactNumber.Count(); x++)
            {
                MidSpace(String.Format("TEL #:{0}", splitContactNumber[x])); //split to "|"
                ReceiptText = ReceiptText + StrPrint + "\r\n";

            }

            ReturnValue = ReceiptText;
            return ReturnValue;
        }

        public string DoFormat(decimal myNumber)
        {
            return string.Format("{0:0.00}", myNumber);
        }

        public string PrintReceiptDetails(TSPOS_Orders objOrders, string OrderStatus)
        {

            DataTable _dtTransHeader = new DataTable();

            //Print Header of Receipt
            ReceiptText = PrintHeader();

            ReceiptText = ReceiptText + " " + "\r\n";

            MidSpace("*** INVOICE ***");
            ReceiptText = ReceiptText + StrPrint + "\r\n";

            //ReceiptText = ReceiptText + " " + "\r\n";

            ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";

            getSpace("Order #:", objOrders.OrderID.ToString("D8"));
            ReceiptText = ReceiptText + StrPrint + "\r\n";

            getSpace("Cashier :", SystemHelper.CurrentUserCode);
            ReceiptText = ReceiptText + StrPrint + "\r\n";

            getSpace("POS :", SystemHelper.TerminalCode.ToString());
            ReceiptText = ReceiptText + StrPrint + "\r\n";

            DataTable dtTableSetsList = new DataTable();
            TSPOS_TableSets objectTableSets = new TSPOS_TableSets();
            objectTableSets.IsActive = 1;
            objectTableSets.IsDeleted = 0;
            objectTableSets.TableSetID = objOrders.TableSetID;
            TableSets_BLL TableSetsBLL = new TableSets_BLL();
            dtTableSetsList = TableSetsBLL.GetTableSetByID(objectTableSets);
            if (dtTableSetsList.Rows.Count > 0)
            {
                getSpace("Table :", dtTableSetsList.Rows[0]["TableSetCode"].ToString());
                ReceiptText = ReceiptText + StrPrint + "\r\n";
            }

            getSpace("Date :", objOrders.OrderDateTime.ToString());
            ReceiptText = ReceiptText + StrPrint + "\r\n";

            ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";
            //ReceiptText = ReceiptText + "Qty | Description            Total Price" + "\r\n";
            getSpace("Qty | Description", "Total Price");
            ReceiptText = ReceiptText + StrPrint + "\r\n";
            ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";

            TSPOS_OrderDetails obj = new TSPOS_OrderDetails();
            obj.IsDeleted = 0;
            obj.OrderID = objOrders.OrderID;

            DataTable dtOrderDetails = new DataTable();
            OrderDetails_BLL OrderDetailsBLL = new OrderDetails_BLL();
            dtOrderDetails = OrderDetailsBLL.GetOrderDetailByOrderID(obj);

            if (dtOrderDetails.Rows.Count > 0)
            {
                for (int i = 0; i < dtOrderDetails.Rows.Count; i++)
                {
                    long MenuItemID = Convert.ToInt32(dtOrderDetails.Rows[i]["MenuItemID"].ToString());
                    decimal Quantity = Convert.ToDecimal(dtOrderDetails.Rows[i]["Quantity"].ToString());
                    decimal Price = Convert.ToDecimal(dtOrderDetails.Rows[i]["Price"].ToString());
                    decimal TotalPrice = Convert.ToDecimal(dtOrderDetails.Rows[i]["TotalPrice"].ToString());

                    DataTable dtMenuItem_Details = new DataTable();
                    TSPOS_MenuItems objMenuItems = new TSPOS_MenuItems();
                    objMenuItems.IsActive = 1;
                    objMenuItems.IsDeleted = 0;
                    objMenuItems.MenuItemID = MenuItemID;
                    MenuItems_BLL MenuItemsBLL = new MenuItems_BLL();
                    dtMenuItem_Details = MenuItemsBLL.GetMenuItemByID(objMenuItems);

                    getSpace(Quantity + " " + dtMenuItem_Details.Rows[0]["Description"].ToString().Replace("|", ""), DoFormat(TotalPrice));
                    ReceiptText = ReceiptText + StrPrint + "\r\n";

                    //LeftSpace(Quantity + " x @ " + DoFormat(Price));
                    //ReceiptText = ReceiptText + StrPrint + "\r\n";
                    //ReceiptText = ReceiptText + " " + "\r\n";

                }
            }

            ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";
            //getSpace("Item(s) Count :", DoFormat(objOrders.TotalQuantity));
            //ReceiptText = ReceiptText + StrPrint + "\r\n";
            getSpace("TOTAL :", DoFormat(objOrders.TotalNetAmount));
            ReceiptText = ReceiptText + StrPrint + "\r\n";
            getSpace("CASH :", DoFormat(objOrders.AmountTender));
            ReceiptText = ReceiptText + StrPrint + "\r\n";
            getSpace("CHANGE :", DoFormat(objOrders.Change));
            ReceiptText = ReceiptText + StrPrint + "\r\n";

            ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";
            ReceiptText = ReceiptText + PrintFooter();
            //getSpace("Vatable Sales :", "580.36");
            //ReceiptText = ReceiptText + StrPrint + "\r\n";

            //getSpace("Vat Exempt Sales :", "0.00");
            //ReceiptText = ReceiptText + StrPrint + "\r\n";

            //getSpace("Zero Rated Sales :", "0.00");
            //ReceiptText = ReceiptText + StrPrint + "\r\n";

            //getSpace("Vat Amount :", "69.64");
            //ReceiptText = ReceiptText + StrPrint + "\r\n";

            ReceiptText = ReceiptText + "****************************************" + "\r\n";

            if (OrderStatus == "Reprint")
            {
                MidSpace("*** REPRINT COPY ***");
                ReceiptText = ReceiptText + StrPrint + "\r\n";
            }
            else if (OrderStatus == "Void")
            {
                MidSpace("*** VOID COPY ***");
                ReceiptText = ReceiptText + StrPrint + "\r\n";
            }


            return ReceiptText;
        }

        public string PrintOrderSlipDetails(TSPOS_Orders objOrders, string OrderStatus)
        {

            DataTable _dtTransHeader = new DataTable();

            //Print Header of Receipt
            ReceiptText = PrintHeader();

            ReceiptText = ReceiptText + " " + "\r\n";

            MidSpace("*** ORDER SLIP ***");
            ReceiptText = ReceiptText + StrPrint + "\r\n";

            //ReceiptText = ReceiptText + " " + "\r\n";

            ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";

            getSpace("Order Ref #:", objOrders.OrderID.ToString("D8"));
            ReceiptText = ReceiptText + StrPrint + "\r\n";

            getSpace("Cashier :", SystemHelper.CurrentUserCode);
            ReceiptText = ReceiptText + StrPrint + "\r\n";

            getSpace("POS :", SystemHelper.TerminalCode.ToString());
            ReceiptText = ReceiptText + StrPrint + "\r\n";

            DataTable dtTableSetsList = new DataTable();
            TSPOS_TableSets objectTableSets = new TSPOS_TableSets();
            objectTableSets.IsActive = 1;
            objectTableSets.IsDeleted = 0;
            objectTableSets.TableSetID = objOrders.TableSetID;
            TableSets_BLL TableSetsBLL = new TableSets_BLL();
            dtTableSetsList = TableSetsBLL.GetTableSetByID(objectTableSets);
            if (dtTableSetsList.Rows.Count > 0)
            {
                getSpace("Table :", dtTableSetsList.Rows[0]["TableSetCode"].ToString());
                ReceiptText = ReceiptText + StrPrint + "\r\n";
            }

            getSpace("Ref Date :", objOrders.OrderDateTime.ToString());
            ReceiptText = ReceiptText + StrPrint + "\r\n";

            ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";
            getSpace("Description", "Qty");
            ReceiptText = ReceiptText + StrPrint + "\r\n";
            ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";

            TSPOS_OrderDetails obj = new TSPOS_OrderDetails();
            obj.IsDeleted = 0;
            obj.OrderID = objOrders.OrderID;

            DataTable dtOrderDetails = new DataTable();
            OrderDetails_BLL OrderDetailsBLL = new OrderDetails_BLL();
            dtOrderDetails = OrderDetailsBLL.GetOrderDetailByOrderID(obj);

            if (dtOrderDetails.Rows.Count > 0)
            {
                for (int i = 0; i < dtOrderDetails.Rows.Count; i++)
                {
                    long MenuItemID = Convert.ToInt32(dtOrderDetails.Rows[i]["MenuItemID"].ToString());
                    decimal Quantity = Convert.ToDecimal(dtOrderDetails.Rows[i]["Quantity"].ToString());

                    DataTable dtMenuItem_Details = new DataTable();
                    TSPOS_MenuItems objMenuItems = new TSPOS_MenuItems();
                    objMenuItems.IsActive = 1;
                    objMenuItems.IsDeleted = 0;
                    objMenuItems.MenuItemID = MenuItemID;
                    MenuItems_BLL MenuItemsBLL = new MenuItems_BLL();
                    dtMenuItem_Details = MenuItemsBLL.GetMenuItemByID(objMenuItems);

                    getSpace(dtMenuItem_Details.Rows[0]["Description"].ToString().Replace("|",""), DoFormat(Quantity));
                    ReceiptText = ReceiptText + StrPrint + "\r\n";
                    //ReceiptText = ReceiptText + " " + "\r\n";

                }
            }

            ReceiptText = ReceiptText + "----------------------------------------" + "\r\n";
            getSpace("Item(s) Count :", DoFormat(objOrders.TotalQuantity));
            ReceiptText = ReceiptText + StrPrint + "\r\n";
            ReceiptText = ReceiptText + "****************************************" + "\r\n";

            if (OrderStatus == "Reprint")
            {
                MidSpace("*** REPRINT COPY ***");
                ReceiptText = ReceiptText + StrPrint + "\r\n";
            }
            else if (OrderStatus == "Void")
            {
                MidSpace("*** VOID COPY ***");
                ReceiptText = ReceiptText + StrPrint + "\r\n";
            }

            return ReceiptText;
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
    }
}
