using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TedSolutionBLL;
using TedSolutionBOL;

namespace TedSolutionPOS
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        public void RefreshButton_Click(object sender, EventArgs e)
        {
            RefreshMainForm();
        }

        public void RefreshButtonByCashierOUT_Click(object sender, EventArgs e)
        {
            RefreshMainForm();
        }

        private void RefreshMainForm()
        {
            GetAndCheckPOSRegistrationByTerminalCode();

            GetRegisterCashierByUserIDAndStoreStation();
        }

        private void GetAndCheckPOSRegistrationByTerminalCode()
        { 

            TSPOS_Terminals objectTerminals = new TSPOS_Terminals();
            objectTerminals.IsActive = 1;
            objectTerminals.IsDeleted = 0;
            objectTerminals.TerminalCode = System.Environment.MachineName.ToString();
            Terminals_BLL TerminalsBLL = new Terminals_BLL();
            DataTable dtListTerminal = new DataTable();
            dtListTerminal = TerminalsBLL.GetTerminalByTerminalCode(objectTerminals);
            if (dtListTerminal.Rows.Count > 0)
            {
                txtTerminalID.Text = dtListTerminal.Rows[0]["TerminalID"].ToString();
                txtTerminalComputerName.Text = dtListTerminal.Rows[0]["TerminalCode"].ToString();

                txtStoreStationID.Text = dtListTerminal.Rows[0]["StoreStationID"].ToString();
                txtStoreStationCode.Text = dtListTerminal.Rows[0]["StoreStationCode"].ToString();

                SystemHelper.TerminalID = Convert.ToInt32(txtTerminalID.Text);
                SystemHelper.TerminalCode = txtTerminalComputerName.Text;
                SystemHelper.StoreStationID = Convert.ToInt32(txtStoreStationID.Text);
                SystemHelper.StoreStationCode = txtStoreStationCode.Text; 
            } 
            else
            {
                txtTerminalID.Clear();
                txtTerminalComputerName.Clear();

                txtStoreStationID.Clear();
                txtStoreStationCode.Clear();

                SystemHelper systemHelper = new SystemHelper();
                systemHelper.ErrorMessage("This POS Terminal is not yet Set-up/Registered, Please Contact System Admin.");
                gelBtnPOS.Enabled = false;
                gelBtnRecall.Enabled = false;
                gelBtnVoid.Enabled = false;
                gelBtnCashierIN.Enabled = false;
                gelBtnCashierOut.Enabled = false;
            }

        }

        private void GetRegisterCashierByUserIDAndStoreStation()
        {

            TSPOS_RegisterCashiers objectRegisterCashiers = new TSPOS_RegisterCashiers();
            //objectRegisterCashiers.UserID = SystemHelper.CurrentUserID;
            objectRegisterCashiers.StoreStationID = Convert.ToInt32(txtStoreStationID.Text == "" ? "0" : txtStoreStationID.Text);
            objectRegisterCashiers.IsDeleted = 0;
            RegisterCashiers_BLL RegisterCashiersBLL = new RegisterCashiers_BLL();
            DataTable dtListRegister = new DataTable();
            dtListRegister = RegisterCashiersBLL.GetRegisterCashierByUserIDAndStoreStation(objectRegisterCashiers);
            if (dtListRegister.Rows.Count > 0)
            {
                txtCashierCode.Text = dtListRegister.Rows[0]["UserCode"].ToString();
                txtCashierName.Text = dtListRegister.Rows[0]["UserFullName"].ToString();

                SystemHelper.RegisterCashierID = Convert.ToInt32(dtListRegister.Rows[0]["RegisterCashierID"].ToString());

                gelBtnPOS.Enabled = true;
                gelBtnRecall.Enabled = true;
                gelBtnVoid.Enabled = true;
                gelBtnCashierIN.Enabled = false;
                gelBtnCashierOut.Enabled = true;
                
                
            } 
            else
            {
                txtCashierCode.Text = "";
                txtCashierName.Text = "";
                SystemHelper.RegisterCashierID = 0;
                gelBtnPOS.Enabled = false;
                gelBtnRecall.Enabled = false;
                gelBtnVoid.Enabled = false;
                gelBtnCashierIN.Enabled = true;
                gelBtnCashierOut.Enabled = false;
                
            }

        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            DateTime date_Expiration = Convert.ToDateTime("2022-12-31 00:00:00");//static
            int res = date_Expiration.CompareTo(DateTime.Now);
            if (res < 0)
            {
                //MessageBox.Show("System Expired!");
                MessageBox.Show(this, "System Expired, Please contact IT Support to Activate the System.", "TedSolutions POS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                this.Dispose();
            }
            else
            {
                if (IProcessIsRunning("TedSolutionPOS.exe") == true)
                {
                    MessageBox.Show(this, "[TedSolutions POS] Already Running!", "Executable Program", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    this.Dispose();
                }

                RefreshMainForm();

                //MessageBox.Show("System Not Expired!");
            }

            
            
            //check if computer/pos name is match to terminalID if not display button and ask for admin/managers access
            //to change the Terminal settings
        }

        private void gelBtnPOS_Click(object sender, EventArgs e)
        {

            SystemHelper.AccessCodeType = "POS";
            frmAccessCode frm = new frmAccessCode();
            FormClose("frmAccessCode");
            frm.ShowDialog();

        }

        private void gelBtnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Exit this application? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Close(); this.Dispose(); }
        }

        private void gelBtnSettings_Click(object sender, EventArgs e)
        {

            SystemHelper.AccessCodeType = "Settings";
            frmAccessCode frm = new frmAccessCode();
            FormClose("frmAccessCode");
            frm.ShowDialog();
        }

        private void gelBtnOpenDrawer_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Open drawer? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SystemHelper.AccessCodeType = "OpenDrawer";
                frmAccessCode frm = new frmAccessCode();
                FormClose("frmAccessCode");
                frm.ShowDialog();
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

        private void gelBtnCashierIN_Click(object sender, EventArgs e)
        {
            SystemHelper.AccessCodeType = "CashierIN";
            frmAccessCode frm = new frmAccessCode(this);
            FormClose("frmAccessCode");
            frm.ShowDialog();
        }

        public bool IProcessIsRunning(string ExeName)
        {
            //bool functionReturnValue = false;
            string strname = "";
            int i = 0;
            System.Diagnostics.Process[] pList = System.Diagnostics.Process.GetProcesses();
            foreach (System.Diagnostics.Process proc in pList)
            {
                strname = proc.ProcessName.ToUpper() + ".EXE";
                if (strname == ExeName.ToUpper())
                {
                    i += 1;
                    if (i > 1)
                    {
                        return true;
                        //return functionReturnValue;
                    }
                }
            }
            return false;
            //return functionReturnValue;
        }

        private void gelBtnMenuItems_Click(object sender, EventArgs e)
        {
            SystemHelper.AccessCodeType = "MenuItem";
            frmAccessCode frm = new frmAccessCode();
            FormClose("frmAccessCode");
            frm.ShowDialog();
        }

        private void gelBtnTableSet_Click(object sender, EventArgs e)
        {
            SystemHelper.AccessCodeType = "TableSet";
            frmAccessCode frm = new frmAccessCode();
            FormClose("frmAccessCode");
            frm.ShowDialog();
        }

        private void gelBtnCashierOut_Click(object sender, EventArgs e)
        {
            SystemHelper.AccessCodeType = "CashierOUT";
            frmAccessCode frm = new frmAccessCode();
            FormClose("frmAccessCode");
            frm.ShowDialog();
        }

        private void gelBtnRecall_Click(object sender, EventArgs e)
        {
            SystemHelper.AccessCodeType = "Recall";
            frmAccessCode frm = new frmAccessCode();
            FormClose("frmAccessCode");
            frm.ShowDialog();
        }
    }
}
