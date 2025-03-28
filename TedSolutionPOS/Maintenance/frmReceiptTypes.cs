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
    public partial class frmReceiptTypes : Form
    {
        ReceiptTypes_BLL ReceiptTypesBLL;
        TSPOS_ReceiptTypes objectReceiptTypes;
        long ReceiptTypeID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";

        public frmReceiptTypes()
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

        private void GetAllReceiptTypes()
        {
            objectReceiptTypes = new TSPOS_ReceiptTypes();
            objectReceiptTypes.IsActive = 1;
            objectReceiptTypes.IsDeleted = 0;
            ReceiptTypesBLL = new ReceiptTypes_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = ReceiptTypesBLL.GetAllReceiptTypes(objectReceiptTypes);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void frmReceiptTypes_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllReceiptTypes();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCode.ReadOnly = true;
            txtDescription.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            int i = dgvList.CurrentRow.Index;
            ReceiptTypeID = Convert.ToInt32(dgvList.Rows[i].Cells["ReceiptTypeID"].Value.ToString());
            txtCode.Text = dgvList.Rows[i].Cells["ReceiptTypeCode"].Value.ToString();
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
                ReceiptTypeID = Convert.ToInt32(dgvList.Rows[i].Cells["ReceiptTypeID"].Value.ToString());
                txtCode.Text = dgvList.Rows[i].Cells["ReceiptTypeCode"].Value.ToString();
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
            ReceiptTypeID = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtCode)) { return; }
            if (systemHelper.ObjectIsEmpty(txtDescription)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectReceiptTypes = new TSPOS_ReceiptTypes();
                objectReceiptTypes.ReceiptTypeID = ReceiptTypeID;
                objectReceiptTypes.ReceiptTypeCode = txtCode.Text.Trim();
                objectReceiptTypes.Description = txtDescription.Text.Trim();
                objectReceiptTypes.Remarks = txtRemarks.Text.Trim();
                objectReceiptTypes.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectReceiptTypes.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectReceiptTypes.CreatedBy = SystemHelper.CurrentUserID;

                    ReceiptTypesBLL = new ReceiptTypes_BLL();
                    ReceiptTypesBLL.InsertReceiptTypes(objectReceiptTypes);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectReceiptTypes.ModifiedBy = SystemHelper.CurrentUserID;

                    ReceiptTypesBLL = new ReceiptTypes_BLL();
                    ReceiptTypesBLL.UpdateReceiptTypes(objectReceiptTypes);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllReceiptTypes();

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
