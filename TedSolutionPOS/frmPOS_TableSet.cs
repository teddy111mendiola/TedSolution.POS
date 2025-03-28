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
    public partial class frmPOS_TableSet : Form
    {
        //public frmPOS_TableSet()
        //{
        //    InitializeComponent();
        //}

        private frmPOS mainFormPOS;
        public frmPOS_TableSet(frmPOS callingForm)
        {
            mainFormPOS = callingForm as frmPOS; 
            InitializeComponent();
           
            
        }

        private void gelBtnSave_Click(object sender, EventArgs e)
        {
            if (txtTableSet.Text.Length > 0)
            {
                this.mainFormPOS.txtTableSetID_holder = txtTableSetID.Text;
                this.mainFormPOS.txtTableSet_holder = txtTableSet.Text;

                this.Close();
                this.Dispose();
            }
            else
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ValidationMessage("Please select [Order Type].");
            }
        }

        private DataTable GetAllTableSets()
        {
            DataTable dtReturn = new DataTable();
            try
            {
                TSPOS_TableSets objectTableSets = new TSPOS_TableSets();
                objectTableSets.IsActive = 1;
                objectTableSets.IsDeleted = 0;
                TableSets_BLL TableSetsBLL = new TableSets_BLL();
                dtReturn = TableSetsBLL.GetAllTableSets(objectTableSets);

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dtReturn;
        }

        private void frmPOS_TableSet_Load(object sender, EventArgs e)
        {
            txtTableSetID.Clear();
            txtTableSet.Clear();

            int top = 15;
            int left = 4;

            int dynamicButtonOnQueueCount = 0;

            //required parameters Top, Left, Name, BackColor
            DataTable dtTableSets = new DataTable();
            dtTableSets = GetAllTableSets();
            for (int i = 0; i < dtTableSets.Rows.Count; i++)
            {
                long TableSetID = Convert.ToInt32(dtTableSets.Rows[i]["TableSetID"].ToString());
                string TableSetCode = dtTableSets.Rows[i]["TableSetCode"].ToString();
                string Description = dtTableSets.Rows[i]["Description"].ToString();
                //====================================================
                GelButton button = new GelButton();
                button.Name = string.Format("btn{0}", TableSetID);
                button.Tag = TableSetID;
                button.Text = TableSetCode;
                button.ForeColor = Color.White;
                button.GradientTop = Color.FromArgb(1, 94, 186);
                button.GradientBottom = Color.FromArgb(1, 94, 186);
                button.Font = new Font("Verdana", 6, FontStyle.Bold);
                button.Size = new Size(80, 50);
                button.Left = left;
                button.Top = top;
                button.Click += new EventHandler(SelectTableSet_Click);
                panelTableSet.Controls.Add(button);

                dynamicButtonOnQueueCount = dynamicButtonOnQueueCount + 1;

                if (dynamicButtonOnQueueCount == 4)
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
        private void SelectTableSet_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtTableSet.Text = btn.Text;
            txtTableSetID.Text = btn.Tag.ToString();
        }

        private void gelBtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Cancel? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Close(); this.Dispose(); }
        }
    }
}
