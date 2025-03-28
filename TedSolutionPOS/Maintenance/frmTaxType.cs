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
    public partial class frmTaxType : Form
    {
        TaxTypes_BLL TaxTypesBLL;
        TSPOS_TaxTypes objectTaxTypes;
        long TaxTypeID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";

        public frmTaxType()
        {
            InitializeComponent();
        }

        private void RefreshField()
        {
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = true;

            txtDescription.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            txtDescription.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
        }

        private void GetAllTaxTypes()
        {
            objectTaxTypes = new TSPOS_TaxTypes();
            objectTaxTypes.IsActive = 1;
            objectTaxTypes.IsDeleted = 0;
            TaxTypesBLL = new TaxTypes_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = TaxTypesBLL.GetAllTaxTypes(objectTaxTypes);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void frmTaxType_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllTaxTypes();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtDescription.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            int i = dgvList.CurrentRow.Index;
            TaxTypeID = Convert.ToInt32(dgvList.Rows[i].Cells["TaxTypeID"].Value.ToString());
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

                txtDescription.ReadOnly = false;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";

                int i = dgvList.CurrentRow.Index;
                TaxTypeID = Convert.ToInt32(dgvList.Rows[i].Cells["TaxTypeID"].Value.ToString());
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

            txtDescription.ReadOnly = false;
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            txtDescription.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
            TaxTypeID = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtDescription)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectTaxTypes = new TSPOS_TaxTypes();
                objectTaxTypes.TaxTypeID = TaxTypeID;
                objectTaxTypes.Description = txtDescription.Text.Trim();
                objectTaxTypes.Remarks = txtRemarks.Text.Trim();
                objectTaxTypes.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectTaxTypes.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectTaxTypes.CreatedBy = SystemHelper.CurrentUserID;

                    TaxTypesBLL = new TaxTypes_BLL();
                    TaxTypesBLL.InsertTaxTypes(objectTaxTypes);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectTaxTypes.ModifiedBy = SystemHelper.CurrentUserID;

                    TaxTypesBLL = new TaxTypes_BLL();
                    TaxTypesBLL.UpdateTaxTypes(objectTaxTypes);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllTaxTypes();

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
