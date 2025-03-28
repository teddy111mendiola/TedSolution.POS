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
    public partial class frmCashDenominations : Form
    {
        CashDenominations_BLL CashDenominationsBLL;
        TSPOS_CashDenominations objectCashDenominations;
        long CashDenominationID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";

        public frmCashDenominations()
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
            cbCashDenominationType.Enabled = false;
            txtRate.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            cbCashDenominationType.SelectedIndex = -1;
            txtRate.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
        }

        private void GetAllCashDenominations()
        {
            objectCashDenominations = new TSPOS_CashDenominations();
            objectCashDenominations.IsActive = 1;
            objectCashDenominations.IsDeleted = 0;
            CashDenominationsBLL = new CashDenominations_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = CashDenominationsBLL.GetAllCashDenominations(objectCashDenominations);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void GetAllCashDenominationTypes()
        {
            TSPOS_CashDenominationTypes objectCashDenominationTypes = new TSPOS_CashDenominationTypes();
            objectCashDenominationTypes.IsActive = 1;
            objectCashDenominationTypes.IsDeleted = 0;
            CashDenominationTypes_BLL CashDenominationTypesBLL = new CashDenominationTypes_BLL();
            DataTable dtList = new DataTable();
            dtList = CashDenominationTypesBLL.GetAllCashDenominationTypes(objectCashDenominationTypes);
            if (dtList.Rows.Count > 0)
            {
                cbCashDenominationType.DataSource = dtList;
                cbCashDenominationType.DisplayMember = "Description";
                cbCashDenominationType.ValueMember = "CashDenominationTypeID";
                cbCashDenominationType.SelectedIndex = -1;
            }
        }

        private void frmCashDenominations_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllCashDenominations();
            GetAllCashDenominationTypes();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCode.ReadOnly = true;
            txtDescription.ReadOnly = true;
            cbCashDenominationType.Enabled = false;
            txtRate.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            int i = dgvList.CurrentRow.Index;
            CashDenominationID = Convert.ToInt32(dgvList.Rows[i].Cells["CashDenominationID"].Value.ToString());
            txtCode.Text = dgvList.Rows[i].Cells["CashDenominationCode"].Value.ToString();
            txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
            cbCashDenominationType.SelectedValue = dgvList.Rows[i].Cells["CashDenominationTypeID"].Value.ToString();
            txtRate.Text = dgvList.Rows[i].Cells["Amount"].Value.ToString();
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
                cbCashDenominationType.Enabled = true;
                txtRate.ReadOnly = false;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";


                int i = dgvList.CurrentRow.Index;
                CashDenominationID = Convert.ToInt32(dgvList.Rows[i].Cells["CashDenominationID"].Value.ToString());
                txtCode.Text = dgvList.Rows[i].Cells["CashDenominationCode"].Value.ToString();
                txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
                cbCashDenominationType.SelectedValue = dgvList.Rows[i].Cells["CashDenominationTypeID"].Value.ToString();
                txtRate.Text = dgvList.Rows[i].Cells["Amount"].Value.ToString();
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
            cbCashDenominationType.Enabled = true;
            txtRate.ReadOnly = false;
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            cbCashDenominationType.SelectedIndex = -1;
            txtRate.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
            CashDenominationID = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtCode)) { return; }
            if (systemHelper.ObjectIsEmpty(txtDescription)) { return; }
            if (systemHelper.ObjectIsEmpty(cbCashDenominationType)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRate)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectCashDenominations = new TSPOS_CashDenominations();
                objectCashDenominations.CashDenominationID = CashDenominationID;
                objectCashDenominations.CashDenominationCode = txtCode.Text.Trim();
                objectCashDenominations.Description = txtDescription.Text.Trim();
                objectCashDenominations.CashDenominationTypeID = Convert.ToInt32(cbCashDenominationType.SelectedValue);
                objectCashDenominations.Amount = Convert.ToDecimal(txtRate.Text.Trim());
                objectCashDenominations.Remarks = txtRemarks.Text.Trim();
                objectCashDenominations.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectCashDenominations.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectCashDenominations.CreatedBy = SystemHelper.CurrentUserID;

                    CashDenominationsBLL = new CashDenominations_BLL();
                    CashDenominationsBLL.InsertCashDenominations(objectCashDenominations);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectCashDenominations.ModifiedBy = SystemHelper.CurrentUserID;

                    CashDenominationsBLL = new CashDenominations_BLL();
                    CashDenominationsBLL.UpdateCashDenominations(objectCashDenominations);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllCashDenominations();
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
