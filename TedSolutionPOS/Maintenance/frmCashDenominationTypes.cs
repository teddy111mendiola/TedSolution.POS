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
    public partial class frmCashDenominationTypes : Form
    {
        CashDenominationTypes_BLL CashDenominationTypesBLL;
        TSPOS_CashDenominationTypes objectCashDenominationTypes;
        long CashDenominationTypeID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";

        public frmCashDenominationTypes()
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
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
        }

        private void GetAllCashDenominationTypes()
        {
            objectCashDenominationTypes = new TSPOS_CashDenominationTypes();
            objectCashDenominationTypes.IsActive = 1;
            objectCashDenominationTypes.IsDeleted = 0;
            CashDenominationTypesBLL = new CashDenominationTypes_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = CashDenominationTypesBLL.GetAllCashDenominationTypes(objectCashDenominationTypes);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void frmCashDenominationTypes_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllCashDenominationTypes();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCode.ReadOnly = true;
            txtDescription.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            int i = dgvList.CurrentRow.Index;
            CashDenominationTypeID = Convert.ToInt32(dgvList.Rows[i].Cells["CashDenominationTypeID"].Value.ToString());
            txtCode.Text = dgvList.Rows[i].Cells["CashDenominationTypeCode"].Value.ToString();
            txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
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
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";


                int i = dgvList.CurrentRow.Index;
                CashDenominationTypeID = Convert.ToInt32(dgvList.Rows[i].Cells["CashDenominationTypeID"].Value.ToString());
                txtCode.Text = dgvList.Rows[i].Cells["CashDenominationTypeCode"].Value.ToString();
                txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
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
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
            CashDenominationTypeID = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtCode)) { return; }
            if (systemHelper.ObjectIsEmpty(txtDescription)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectCashDenominationTypes = new TSPOS_CashDenominationTypes();
                objectCashDenominationTypes.CashDenominationTypeID = CashDenominationTypeID;
                objectCashDenominationTypes.CashDenominationTypeCode = txtCode.Text.Trim();
                objectCashDenominationTypes.Description = txtDescription.Text.Trim();
                objectCashDenominationTypes.Remarks = txtRemarks.Text.Trim();
                objectCashDenominationTypes.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectCashDenominationTypes.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectCashDenominationTypes.CreatedBy = SystemHelper.CurrentUserID;

                    CashDenominationTypesBLL = new CashDenominationTypes_BLL();
                    CashDenominationTypesBLL.InsertCashDenominationTypes(objectCashDenominationTypes);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectCashDenominationTypes.ModifiedBy = SystemHelper.CurrentUserID;

                    CashDenominationTypesBLL = new CashDenominationTypes_BLL();
                    CashDenominationTypesBLL.UpdateCashDenominationTypes(objectCashDenominationTypes);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllCashDenominationTypes();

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
