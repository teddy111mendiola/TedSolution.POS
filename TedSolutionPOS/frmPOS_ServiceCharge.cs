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
    public partial class frmPOS_ServiceCharge : Form
    {
        //public frmPOS_ServiceCharge()
        //{
        //    InitializeComponent();
        //}

        private frmPOS mainFormPOS;
        public frmPOS_ServiceCharge(frmPOS callingForm)
        {
            mainFormPOS = callingForm as frmPOS; 
            InitializeComponent();
           
            
        }

        private DataTable GetAllServiceCharges()
        {
            DataTable dtReturn = new DataTable();
            try
            {
                TSPOS_ServiceCharges objectServiceCharges = new TSPOS_ServiceCharges();
                objectServiceCharges.IsActive = 1;
                objectServiceCharges.IsDeleted = 0;
                ServiceCharges_BLL ServiceChargesBLL = new ServiceCharges_BLL();
                dtReturn = ServiceChargesBLL.GetAllServiceCharges(objectServiceCharges);

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dtReturn;
        }
        private void frmPOS_ServiceCharge_Load(object sender, EventArgs e)
        {
            txtServiceCharges.Clear();
            txtServiceChargeID.Clear();

            int top = 10;
            int left = 4;

            int dynamicButtonOnQueueCount = 0;

            //required parameters Top, Left, Name, BackColor
            DataTable dtServiceCharges = new DataTable();
            dtServiceCharges = GetAllServiceCharges();
            for (int i = 0; i < dtServiceCharges.Rows.Count; i++)
            {
                long ServiceChargeID = Convert.ToInt32(dtServiceCharges.Rows[i]["ServiceChargeID"].ToString());
                string ServiceChargeCode = dtServiceCharges.Rows[i]["ServiceChargeCode"].ToString();
                string Description = dtServiceCharges.Rows[i]["Description"].ToString();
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
                button.Click += new EventHandler(SelectServiceCharge_Click);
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
        private void SelectServiceCharge_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            //### ready for multiple order types, for now this is deactivated
            //txtOrderTypes.Text = txtOrderTypes.Text + btn.Text + ", \r\n";
            //txtOrderTypeID.Text = txtOrderTypeID.Text + btn.Tag.ToString() + "|";

            txtServiceCharges.Text = btn.Text;
            txtServiceChargeID.Text = btn.Tag.ToString();
        }
        private void gelBtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Cancel? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Close(); this.Dispose(); }
        }

        private void gelBtnSave_Click(object sender, EventArgs e)
        {
            if (txtServiceCharges.Text.Length > 0)
            {
                this.mainFormPOS.txtServiceChargeID_holder = txtServiceChargeID.Text;
                //this.mainFormPOS.txtOrderTypes_holder = txtOrderTypes.Text;

                this.Close();
                this.Dispose();
            }
            else
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ValidationMessage("Please select [Service Charge].");
            }
        }
    }
}
