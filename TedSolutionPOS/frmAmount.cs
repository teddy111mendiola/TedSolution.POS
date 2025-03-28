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
    public partial class frmAmount : Form
    {
        frmCashTender frmCashTender;//get the main form sender
        public frmAmount(frmCashTender frmCashTender)
        {
            this.frmCashTender = frmCashTender; //assign send back function to call the main form sender
            InitializeComponent();

        }


        //### Original Code
        public frmAmount()
        {
            InitializeComponent();
        }

        private void gelBtnCancel_Click(object sender, EventArgs e)
        {
            this.Close(); this.Dispose();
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

        private void gelBtn0_Click(object sender, EventArgs e)
        {
            txtAmount.Text = txtAmount.Text + "0";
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
            if (txtAmount.Text.Length > 0)
            {
                frmCashTender.txtAmountTendered.Text = txtAmount.Text;
                this.Close();
                this.Dispose();

            }
        }

        private void gelBtnClearAmount_Click(object sender, EventArgs e)
        {
            txtAmount.Text = "";
            txtAmount.Focus();
        }

        private void frmAmount_Load(object sender, EventArgs e)
        {

        }


      
    }
}
