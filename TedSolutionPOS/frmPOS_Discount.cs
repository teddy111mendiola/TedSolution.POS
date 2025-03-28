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
    public partial class frmPOS_Discount : Form
    {
        //public frmPOS_Discount()
        //{
        //    InitializeComponent();
        //}

        private frmPOS mainFormPOS;
        public frmPOS_Discount(frmPOS callingForm)
        {
            mainFormPOS = callingForm as frmPOS; 
            InitializeComponent();
           
            
        }

        private DataTable GetAllDiscount()
        {
            DataTable dtReturn = new DataTable();
            try
            {
                TSPOS_Discounts objectDiscounts = new TSPOS_Discounts();
                objectDiscounts.IsActive = 1;
                objectDiscounts.IsDeleted = 0;
                Discounts_BLL DiscountsBLL = new Discounts_BLL();
                dtReturn = DiscountsBLL.GetAllDiscount(objectDiscounts);

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dtReturn;
        }

        private void frmPOS_Discount_Load(object sender, EventArgs e)
        {
            txtDiscounts.Clear();
            txtDiscountID.Clear();

            int top = 10;
            int left = 4;

            int dynamicButtonOnQueueCount = 0;

            //required parameters Top, Left, Name, BackColor
            DataTable dtDiscounts = new DataTable();
            dtDiscounts = GetAllDiscount();
            for (int i = 0; i < dtDiscounts.Rows.Count; i++)
            {
                long ServiceChargeID = Convert.ToInt32(dtDiscounts.Rows[i]["DiscountID"].ToString());
                string ServiceChargeCode = dtDiscounts.Rows[i]["DiscountCode"].ToString();
                string Description = dtDiscounts.Rows[i]["Description"].ToString();
                //====================================================
                GelButton button = new GelButton();
                button.Name = string.Format("btn{0}", ServiceChargeID);
                button.Tag = ServiceChargeID;
                button.Text = Description;
                button.ForeColor = Color.White;
                button.GradientTop = Color.FromArgb(1, 94, 186);
                button.GradientBottom = Color.FromArgb(1, 94, 186);
                button.Font = new Font("Verdana", 6, FontStyle.Bold);
                button.Size = new Size(100, 50);
                button.Left = left;
                button.Top = top;
                button.Click += new EventHandler(SelectDiscount_Click);
                panelDynamic.Controls.Add(button);

                dynamicButtonOnQueueCount = dynamicButtonOnQueueCount + 1;

                if (dynamicButtonOnQueueCount == 2)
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

        private void SelectDiscount_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            //### ready for multiple order types, for now this is deactivated
            //txtOrderTypes.Text = txtOrderTypes.Text + btn.Text + ", \r\n";
            //txtOrderTypeID.Text = txtOrderTypeID.Text + btn.Tag.ToString() + "|";

            txtDiscounts.Text = btn.Text;
            txtDiscountID.Text = btn.Tag.ToString();
        }

        private void gelBtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Cancel? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Close(); this.Dispose(); }
        }

        private void gelBtnSave_Click(object sender, EventArgs e)
        {
            if (txtDiscounts.Text.Length > 0)
            {
                this.mainFormPOS.txtDiscountID_holder = txtDiscountID.Text;
                //this.mainFormPOS.txtOrderTypes_holder = txtOrderTypes.Text;

                this.Close();
                this.Dispose();
            }
            else
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ValidationMessage("Please Select [Discount].");
            }
        }
    }
}
