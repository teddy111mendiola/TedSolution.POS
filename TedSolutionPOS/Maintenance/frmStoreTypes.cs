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
    public partial class frmStoreTypes : Form
    {
        StoreTypes_BLL StoreTypesBLL;
        TSPOS_StoreTypes objectStoreTypes;
        long StoreTypeID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";

       
        public frmStoreTypes()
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
            dtpStartTime.Enabled = false;
            dtpEndTime.Enabled = false;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            DateTime dt = DateTime.Now;
            dtpStartTime.Text = dt.ToString("hh:mm:ss");
            dtpEndTime.Text = dt.ToString("hh:mm:ss");
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
        }


        private void GetAllStoreTypes()
        {
            objectStoreTypes = new TSPOS_StoreTypes();
            objectStoreTypes.IsActive = 1;
            objectStoreTypes.IsDeleted = 0;
            StoreTypesBLL = new StoreTypes_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = StoreTypesBLL.GetAllStoreTypes(objectStoreTypes);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void frmStoreTypes_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllStoreTypes();

            dtpStartTime.Format = DateTimePickerFormat.Custom;
            dtpStartTime.ShowUpDown = true;

            dtpEndTime.Format = DateTimePickerFormat.Custom;
            dtpEndTime.ShowUpDown = true;
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCode.ReadOnly = true;
            txtDescription.ReadOnly = true;
            dtpStartTime.Enabled = false;
            dtpEndTime.Enabled = false;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            int i = dgvList.CurrentRow.Index;
            StoreTypeID = Convert.ToInt32(dgvList.Rows[i].Cells["StoreTypeID"].Value.ToString());
            txtCode.Text = dgvList.Rows[i].Cells["StoreTypeCode"].Value.ToString();
            txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
            dtpStartTime.Text = dgvList.Rows[i].Cells["StartTime"].Value.ToString();
            dtpEndTime.Text = dgvList.Rows[i].Cells["EndTime"].Value.ToString();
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
                dtpStartTime.Enabled = true;
                dtpEndTime.Enabled = true;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";


                int i = dgvList.CurrentRow.Index;
                StoreTypeID = Convert.ToInt32(dgvList.Rows[i].Cells["StoreTypeID"].Value.ToString());
                txtCode.Text = dgvList.Rows[i].Cells["StoreTypeCode"].Value.ToString();
                txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
                dtpStartTime.Text = dgvList.Rows[i].Cells["StartTime"].Value.ToString();
                dtpEndTime.Text = dgvList.Rows[i].Cells["EndTime"].Value.ToString();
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
            dtpStartTime.Enabled = true;
            dtpEndTime.Enabled = true;
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            DateTime dt = DateTime.Now;
            dtpStartTime.Text = dt.ToString("hh:mm:ss");
            dtpEndTime.Text = dt.ToString("hh:mm:ss");
            txtRemarks.Clear();
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
            StoreTypeID = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtCode)) { return; }
            if (systemHelper.ObjectIsEmpty(txtDescription)) { return; }
            if (systemHelper.ObjectIsEmpty(dtpStartTime)) { return; }
            if (systemHelper.ObjectIsEmpty(dtpEndTime)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectStoreTypes = new TSPOS_StoreTypes();
                objectStoreTypes.StoreTypeID = StoreTypeID;
                objectStoreTypes.StoreTypeCode = txtCode.Text.Trim();
                objectStoreTypes.Description = txtDescription.Text.Trim();
                objectStoreTypes.StartTime = dtpStartTime.Text;
                objectStoreTypes.EndTime = dtpEndTime.Text;
                objectStoreTypes.Remarks = txtRemarks.Text.Trim();
                objectStoreTypes.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectStoreTypes.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectStoreTypes.CreatedBy = SystemHelper.CurrentUserID;

                    StoreTypesBLL = new StoreTypes_BLL();
                    StoreTypesBLL.InsertStoreTypes(objectStoreTypes);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectStoreTypes.ModifiedBy = SystemHelper.CurrentUserID;

                    StoreTypesBLL = new StoreTypes_BLL();
                    StoreTypesBLL.UpdateStoreTypes(objectStoreTypes);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllStoreTypes();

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
