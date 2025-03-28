using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TedSolutionPOS
{
    public partial class FrmPOS_Quantity : Form
    {
        //public FrmPOS_Quantity()
        //{
        //    InitializeComponent();
        //}

        private frmPOS mainFormPOS;
        public FrmPOS_Quantity(frmPOS callingForm)
        {
            mainFormPOS = callingForm as frmPOS; 
            InitializeComponent();
           
            
        }
        private void gelBtnClearAmount_Click(object sender, EventArgs e)
        {
            txtQuantity.Text = "";
            txtQuantity.Focus();
        }

        private void gelBtn0_Click(object sender, EventArgs e)
        {
            txtQuantity.Text = txtQuantity.Text + "0";
        }

        private void gelbtnPoint_Click(object sender, EventArgs e)
        {
            if (txtQuantity.Text.Length < 1 || txtQuantity.Text.Contains("."))
            {

            }
            else
            {
                txtQuantity.Text = txtQuantity.Text + ".";
            }
        }

        private void gelBtn1_Click(object sender, EventArgs e)
        {
            txtQuantity.Text = txtQuantity.Text + "1";
        }

        private void gelBtn2_Click(object sender, EventArgs e)
        {
            txtQuantity.Text = txtQuantity.Text + "2";
        }

        private void gelBtn3_Click(object sender, EventArgs e)
        {
            txtQuantity.Text = txtQuantity.Text + "3";
        }

        private void gelBtn4_Click(object sender, EventArgs e)
        {
            txtQuantity.Text = txtQuantity.Text + "4";
        }

        private void gelBtn5_Click(object sender, EventArgs e)
        {
            txtQuantity.Text = txtQuantity.Text + "5";
        }

        private void gelBtn6_Click(object sender, EventArgs e)
        {
            txtQuantity.Text = txtQuantity.Text + "6";
        }

        private void gelBtn7_Click(object sender, EventArgs e)
        {
            txtQuantity.Text = txtQuantity.Text + "7";
        }

        private void gelBtn8_Click(object sender, EventArgs e)
        {
            txtQuantity.Text = txtQuantity.Text + "8";
        }

        private void gelBtb9_Click(object sender, EventArgs e)
        {
            txtQuantity.Text = txtQuantity.Text + "9";
        }

        private void gelBtnCancel_Click(object sender, EventArgs e)
        {
            this.Close(); this.Dispose();
        }

        private void gelBtnOK_Click(object sender, EventArgs e)
        {
            if (txtQuantity.Text.Length > 0)
            {
                this.mainFormPOS.txtSelectQuantity_holder.Text = txtQuantity.Text;
                this.Close();
                this.Dispose();

            }
        }

        private void FrmPOS_Quantity_Load(object sender, EventArgs e)
        {
            txtQuantity.Clear();
            txtQuantity.Focus();
        }
    }
}
