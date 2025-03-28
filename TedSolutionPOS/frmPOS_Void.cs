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
    public partial class frmPOS_Void : Form
    {
        //public frmPOS_Void()
        //{
        //    InitializeComponent();
        //}


        private frmPOS mainFormPOS;
        public frmPOS_Void(frmPOS callingForm)
        {
            mainFormPOS = callingForm as frmPOS; 
            InitializeComponent();
           
            
        }

        private void RefreshGridview()
        {
            dgvList.Rows.Clear();
            dgvList.DataSource = null;

            AddItemIntoDataGrid();

            txtOrder.Clear();
        }

        private void AddItemIntoDataGrid()
        {


            for (int i = 0; i < this.mainFormPOS.dgvList_holder.Rows.Count; i++)
            {
                string Item = this.mainFormPOS.dgvList_holder.Rows[i].Cells["Item"].Value.ToString();
                decimal Price = Convert.ToDecimal(this.mainFormPOS.dgvList_holder.Rows[i].Cells["Price"].Value.ToString());
                decimal Qty = Convert.ToDecimal(this.mainFormPOS.dgvList_holder.Rows[i].Cells["Qty"].Value.ToString());
                decimal Total = Convert.ToDecimal(this.mainFormPOS.dgvList_holder.Rows[i].Cells["Total"].Value.ToString());
                long MenuItemID = Convert.ToInt32(this.mainFormPOS.dgvList_holder.Rows[i].Cells["MenuItemID"].Value.ToString());

                dgvList.Rows.Add(Item, Price, Qty, Total, MenuItemID);

            }


        }

        private void frmPOS_Void_Load(object sender, EventArgs e)
        {
            RefreshGridview();
        }

        private void gelBtnVoid_Click(object sender, EventArgs e)
        {
            if (txtOrder.Text.Length > 0)
            {
                if (MessageBox.Show("Are you sure you want to [Void] the Selected Item? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    foreach (DataGridViewRow row in this.mainFormPOS.dgvList_holder.SelectedRows)
                    {
                        this.mainFormPOS.dgvList_holder.Rows.RemoveAt(row.Index);
                    }

                    foreach (DataGridViewRow row in dgvList.SelectedRows)
                    {
                        dgvList.Rows.RemoveAt(row.Index);
                    }

                    RefreshGridview();
                }
            }
            else
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ValidationMessage("Cannot Proceed, Please Select Item.");
            }
        }

        private void gelBtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to [Cancel]? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Close(); this.Dispose(); }
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = dgvList.CurrentRow.Index;
            string MenuItemID  = dgvList.Rows[i].Cells["MenuItemID"].Value.ToString();
            string Description = dgvList.Rows[i].Cells["Item"].Value.ToString();

            txtOrder.Text = string.Format("{0} - {1}", MenuItemID, Description);
        }

        private void gelBtnSave_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }
    }
}
