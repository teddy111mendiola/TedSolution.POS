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
    public partial class frmStoreStations : Form
    {

        StoreStations_BLL StoreStationsBLL;
        TSPOS_StoreStations objectStoreStations;
        long StoreStationID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";

        public frmStoreStations()
        {
            InitializeComponent();
        }

        private void RefreshField()
        {
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = true;


            txtCode.ReadOnly = true;
            txtDescription.ReadOnly = true;
            cbTerminal.Enabled = false;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            cbTerminal.SelectedIndex = -1;
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
        }

        private void GetAllStoreStation()
        {
            objectStoreStations = new TSPOS_StoreStations();
            objectStoreStations.IsActive = 1;
            objectStoreStations.IsDeleted = 0;
            StoreStationsBLL = new StoreStations_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = StoreStationsBLL.GetAllStoreStation(objectStoreStations);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void GetAllTerminals()
        {
            TSPOS_Terminals objectTerminal = new TSPOS_Terminals();
            objectTerminal.IsActive = 1;
            objectTerminal.IsDeleted = 0;

            Terminals_BLL TerminalsBLL = new Terminals_BLL();
            DataTable dtList = new DataTable();
            dtList = TerminalsBLL.GetAllTerminals(objectTerminal);
            if (dtList.Rows.Count > 0)
            {
                cbTerminal.DataSource = dtList;
                cbTerminal.DisplayMember = "DisplayCode";
                cbTerminal.ValueMember = "TerminalID";
                cbTerminal.SelectedIndex = -1;
            }
        }

        private void frmStoreStations_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllStoreStation();
            GetAllTerminals();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCode.ReadOnly = true;
            txtDescription.ReadOnly = true;
            cbTerminal.Enabled = false;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            int i = dgvList.CurrentRow.Index;
            StoreStationID = Convert.ToInt32(dgvList.Rows[i].Cells["StoreStationID"].Value.ToString());
            txtCode.Text = dgvList.Rows[i].Cells["StoreStationCode"].Value.ToString();
            txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
            cbTerminal.SelectedValue = dgvList.Rows[i].Cells["TerminalID"].Value.ToString();
            txtRemarks.Text = dgvList.Rows[i].Cells["Remarks"].Value.ToString();
            chkIsActive.Checked = dgvList.Rows[i].Cells["IsActive"].Value.ToString() == "1" ? true : false;
            chkIsDeleted.Checked = dgvList.Rows[i].Cells["IsDeleted"].Value.ToString() == "1" ? true : false;
        }

        private void dgvList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Edit this Record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                btnNew.Enabled = false;
                btnSave.Enabled = true;
                btnCancel.Enabled = true;


                txtCode.ReadOnly = false;
                txtDescription.ReadOnly = false;
                cbTerminal.Enabled = true;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";


                int i = dgvList.CurrentRow.Index;
                StoreStationID = Convert.ToInt32(dgvList.Rows[i].Cells["StoreStationID"].Value.ToString());
                txtCode.Text = dgvList.Rows[i].Cells["StoreStationCode"].Value.ToString();
                txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
                cbTerminal.SelectedValue = dgvList.Rows[i].Cells["TerminalID"].Value.ToString();
                txtRemarks.Text = dgvList.Rows[i].Cells["Remarks"].Value.ToString();
                chkIsActive.Checked = dgvList.Rows[i].Cells["IsActive"].Value.ToString() == "1" ? true : false;
                chkIsDeleted.Checked = dgvList.Rows[i].Cells["IsDeleted"].Value.ToString() == "1" ? true : false;
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            btnNew.Enabled = false;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;


            txtCode.ReadOnly = false;
            txtDescription.ReadOnly = false;
            cbTerminal.Enabled = true;
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            cbTerminal.SelectedIndex = -1;
            txtRemarks.Clear();
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
            StoreStationID = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtCode)) { return; }
            if (systemHelper.ObjectIsEmpty(txtDescription)) { return; }
            if (systemHelper.ObjectIsEmpty(cbTerminal)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectStoreStations = new TSPOS_StoreStations();
                objectStoreStations.StoreStationID = StoreStationID;
                objectStoreStations.StoreStationCode = txtCode.Text.Trim();
                objectStoreStations.Description = txtDescription.Text.Trim();
                objectStoreStations.TerminalID = Convert.ToInt32(cbTerminal.SelectedValue);
                objectStoreStations.Remarks = txtRemarks.Text.Trim();
                objectStoreStations.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectStoreStations.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectStoreStations.CreatedBy = SystemHelper.CurrentUserID;

                    StoreStationsBLL = new StoreStations_BLL();
                    StoreStationsBLL.InsertStoreStations(objectStoreStations);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectStoreStations.ModifiedBy = SystemHelper.CurrentUserID;

                    StoreStationsBLL = new StoreStations_BLL();
                    StoreStationsBLL.UpdateStoreStations(objectStoreStations);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllStoreStation();

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            RefreshField();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to close this Form? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Dispose(); this.Close(); }
        }


    }
}
