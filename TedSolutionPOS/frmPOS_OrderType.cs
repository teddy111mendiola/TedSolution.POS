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
using TedSolutionPOS.Buttons;

namespace TedSolutionPOS
{
    public partial class frmPOS_OrderType : Form
    {
        //public frmOrderType()
        //{
        //    InitializeComponent();
        //}

        private frmPOS mainFormPOS;
        public frmPOS_OrderType(frmPOS callingForm)
        {
            mainFormPOS = callingForm as frmPOS; 
            InitializeComponent();
           
            
        }

        private void gelBtnSave_Click(object sender, EventArgs e)
        {
            if (txtOrderTypes.Text.Length > 0)
            {
                this.mainFormPOS.txtOrderTypeID_holder = txtOrderTypeID.Text;
                this.mainFormPOS.txtOrderTypes_holder = txtOrderTypes.Text;

                this.Close();
                this.Dispose();
            }
            else
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ValidationMessage("Please select [Order Type].");
            }

            
        }

        private DataTable GetAllOrderTypes()
        {
            DataTable dtReturn = new DataTable();
            try
            {
                TSPOS_OrderTypes objectOrderTypes = new TSPOS_OrderTypes();
                objectOrderTypes.IsActive = 1;
                objectOrderTypes.IsDeleted = 0;
                OrderTypes_BLL OrderTypesBLL = new OrderTypes_BLL();
                dtReturn = OrderTypesBLL.GetAllOrderTypes(objectOrderTypes);

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dtReturn;
        }

        private void frmOrderType_Load(object sender, EventArgs e)
        {

            txtOrderTypeID.Clear();
            txtOrderTypes.Clear();

            int top = 15;
            int left = 4;

            int dynamicButtonOnQueueCount = 0;

            //required parameters Top, Left, Name, BackColor
            DataTable dtOrderTypes = new DataTable();
            dtOrderTypes = GetAllOrderTypes();
            for (int i = 0; i < dtOrderTypes.Rows.Count; i++)
            {
                long OrderTypeID = Convert.ToInt32(dtOrderTypes.Rows[i]["OrderTypeID"].ToString());
                string OrderTypeCode = dtOrderTypes.Rows[i]["OrderTypeCode"].ToString();
                string Description = dtOrderTypes.Rows[i]["Description"].ToString();
                //====================================================
                GelButton button = new GelButton();
                button.Name = string.Format("btn{0}", OrderTypeID);
                button.Tag = OrderTypeID;
                button.Text = Description;
                button.ForeColor = Color.White;
                button.GradientTop = Color.FromArgb(1, 94, 186);
                button.GradientBottom = Color.FromArgb(1, 94, 186);
                button.Font = new Font("Verdana", 6, FontStyle.Bold);
                button.Size = new Size(80, 50);
                button.Left = left;
                button.Top = top;
                button.Click += new EventHandler(SelectOrderType_Click);
                panelOrderTypes.Controls.Add(button);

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
        }

        private void SelectOrderType_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            //### ready for multiple order types, for now this is deactivated
            //txtOrderTypes.Text = txtOrderTypes.Text + btn.Text + ", \r\n";
            //txtOrderTypeID.Text = txtOrderTypeID.Text + btn.Tag.ToString() + "|";

            txtOrderTypes.Text = btn.Text;
            txtOrderTypeID.Text = btn.Tag.ToString();
        }

        private void gelBtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Cancel? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Close(); this.Dispose(); }
        }
    }
}
