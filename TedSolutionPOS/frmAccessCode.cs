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
    public partial class frmAccessCode : Form
    {
        int formAccessLevel = 0;
        public frmAccessCode()
        {
            InitializeComponent();
        }

        private static frmMain mainFormPOS;
        public frmAccessCode(frmMain callingForm)
        {
            mainFormPOS = callingForm as frmMain;
            InitializeComponent();
           
            
        }

        private void gelBtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Cancel? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Close(); this.Dispose(); }
        }

        private void gelBtn0_Click(object sender, EventArgs e)
        {
            txtAccessCode.Text = txtAccessCode.Text + "0";
        }

        private void gelBtn1_Click(object sender, EventArgs e)
        {
            txtAccessCode.Text = txtAccessCode.Text + "1";
        }

        private void gelBtn2_Click(object sender, EventArgs e)
        {
            txtAccessCode.Text = txtAccessCode.Text + "2";
        }

        private void gelBtn3_Click(object sender, EventArgs e)
        {
            txtAccessCode.Text = txtAccessCode.Text + "3";
        }

        private void gelBtn4_Click(object sender, EventArgs e)
        {
            txtAccessCode.Text = txtAccessCode.Text + "4";
        }

        private void gelBtn5_Click(object sender, EventArgs e)
        {
            txtAccessCode.Text = txtAccessCode.Text + "5";
        }

        private void gelBtn6_Click(object sender, EventArgs e)
        {
            txtAccessCode.Text = txtAccessCode.Text + "6";
        }

        private void gelBtn7_Click(object sender, EventArgs e)
        {
            txtAccessCode.Text = txtAccessCode.Text + "7";
        }

        private void gelBtn8_Click(object sender, EventArgs e)
        {
            txtAccessCode.Text = txtAccessCode.Text + "8";
        }

        private void gelBtb9_Click(object sender, EventArgs e)
        {
            txtAccessCode.Text = txtAccessCode.Text + "9";
        }

        private void gelBtnOK_Click(object sender, EventArgs e)
        {
            //get user access here
            //add condition here
            this.Visible = false;

            if (!string.IsNullOrEmpty(txtAccessCode.Text.Trim()) && txtAccessCode.Text.Trim().Length > 3)
            {
 

                SystemHelper systemHelper = new SystemHelper();

                TSPOS_Users objectUsers = new TSPOS_Users();
                objectUsers.IsActive = 1;
                objectUsers.IsDeleted = 0;
                objectUsers.AccessCode = systemHelper.IbahinAngSalita(txtAccessCode.Text.Trim());
                objectUsers.SwipeCode = systemHelper.IbahinAngSalita(txtAccessCode.Text.Trim());

                
                Users_BLL UsersBLL = new Users_BLL();
                DataTable dtList = new DataTable();
                dtList = UsersBLL.GetUsersByAccessSwipeCode(objectUsers);
                if (dtList.Rows.Count > 0)
                {
                    string currentUserID = dtList.Rows[0]["UserID"].ToString();
                    string currentUserCode = dtList.Rows[0]["UserCode"].ToString();
                    string CurrentUserFullName = string.Format("{0}, {1} {2}", dtList.Rows[0]["LastName"].ToString(), dtList.Rows[0]["FirstName"].ToString(), dtList.Rows[0]["MiddleName"].ToString());

                    SystemHelper.CurrentUserID = Convert.ToInt32(currentUserID);
                    SystemHelper.CurrentUserCode = currentUserCode;
                    SystemHelper.CurrentUserFullname = CurrentUserFullName;


                    if (SystemHelper.AccessCodeType == "POS")
                    {
                        formAccessLevel = 1;

                        frmPOS frm = new frmPOS();
                        FormClose("frmPOS");
                        frm.ShowDialog();
                    }
                    else if (SystemHelper.AccessCodeType == "CashCount")
                    {
                        formAccessLevel = 4;
                        //frmCashierIN frm = new frmCashierIN();
                        //FormClose("frmCashierIN");
                        //frm.ShowDialog();
                    }
                    else if (SystemHelper.AccessCodeType == "Recall")
                    {
                        formAccessLevel = 4;
                        frmMain_Recall frm = new frmMain_Recall();
                        FormClose("frmMain_Recall");
                        frm.ShowDialog();
                    }
                    else if (SystemHelper.AccessCodeType == "Void")
                    {
                        formAccessLevel = 3;
                        //frmCashierIN frm = new frmCashierIN();
                        //FormClose("frmCashierIN");
                        //frm.ShowDialog();
                    }
                    else if (SystemHelper.AccessCodeType == "OpenDrawer")
                    {
                        formAccessLevel = 4;
                        //frmCashierIN frm = new frmCashierIN();
                        //FormClose("frmCashierIN");
                        //frm.ShowDialog();
                    }
                    else if (SystemHelper.AccessCodeType == "MenuItem")
                    {
                        formAccessLevel = 4;
                        frmMenuItems frm = new frmMenuItems();
                        FormClose("frmMenuItems");
                        frm.Height = 600;
                        frm.Width = 800;
                        frm.WindowState = FormWindowState.Normal;
                        frm.StartPosition = FormStartPosition.CenterScreen;
                        frm.ShowDialog();
                    }
                    else if (SystemHelper.AccessCodeType == "CashierIN")
                    {
                        formAccessLevel = 4;

                        frmCashierIN frm = new frmCashierIN();
                        FormClose("frmCashierIN");
                        frm.ShowDialog();
                        mainFormPOS.RefreshButton_Click(sender, e);
                    }
                    else if (SystemHelper.AccessCodeType == "CashierOUT")
                    {
                        formAccessLevel = 4;

                        FrmCashierOUT frm = new FrmCashierOUT();
                        FormClose("FrmCashierOUT");
                        frm.ShowDialog();
                        this.Close();
                        this.Dispose();
                        mainFormPOS.Close();
                        mainFormPOS.Dispose();

                        //mainFormPOS.RefreshButton_Click(sender, e);

                    }
                    else if (SystemHelper.AccessCodeType == "Report")
                    {
                        formAccessLevel = 4;
                        //frmCashierIN frm = new frmCashierIN();
                        //FormClose("frmCashierIN");
                        //frm.ShowDialog();
                    }
                    else if (SystemHelper.AccessCodeType == "TableSet")
                    {
                        formAccessLevel = 3;
                        frmTableSets frm = new frmTableSets();
                        FormClose("frmTableSets");
                        frm.Height = 600;
                        frm.Width = 800;
                        frm.WindowState = FormWindowState.Normal;
                        frm.StartPosition = FormStartPosition.CenterScreen;
                        frm.ShowDialog();
                    }
                    else if (SystemHelper.AccessCodeType == "Settings")
                    {
                        formAccessLevel = 2;

                        frmSettings frm = new frmSettings();
                        FormClose("frmSettings");
                        frm.ShowDialog();
                    }
                }
                else
                {
                    systemHelper = new SystemHelper();
                    systemHelper.ErrorMessage("Invalid Access/Swipe Code!");
                    txtAccessCode.Clear();
                    txtAccessCode.Focus();
                }

                ////#### Test mode without access/swipe code
                //if (SystemHelper.AccessCodeType == "Settings")
                //{
                //    frmSettings frm = new frmSettings();
                //    FormClose("frmSettings");
                //    frm.ShowDialog();
                //}
                //else if (SystemHelper.AccessCodeType == "POS")
                //{
                //    frmPOS frm = new frmPOS();
                //    FormClose("frmPOS");
                //    frm.ShowDialog();
                //}
                ////===============================================

            }
            else
            {
                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ValidationMessage("Please Input Access/Swipe Code!");
                txtAccessCode.Clear();
                txtAccessCode.Focus();
            }
        }

        private void FormClose(string formName)
        {
            Form[] forms = Application.OpenForms.Cast<Form>().ToArray();
            foreach (Form thisForm in forms)
            {
                if (thisForm.Name == "frmLogin" || thisForm.Name == "frmMain" || thisForm.Name == formName) { }
                else { thisForm.Close(); }
            }
        }

        private void frmAccessCode_Load(object sender, EventArgs e)
        {
            txtAccessCode.Clear();
            txtAccessCode.Focus();
        }

        private void txtAccessCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Enter))
            {
                gelBtnOK_Click(sender, e);
            }
            
        }

        private void txtAccessCode_Enter(object sender, EventArgs e)
        {
            
        }
        
    }
}
