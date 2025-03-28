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
    public partial class frmServiceChargeTypes : Form
    {
        ServiceChargeTypes_BLL ServiceChargeTypesBLL;
        TSPOS_ServiceChargeTypes objectServiceChargeTypes;
        long ServiceChargeTypeID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";
        public frmServiceChargeTypes()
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

        private void GetAllServiceChargeTypes()
        {
            objectServiceChargeTypes = new TSPOS_ServiceChargeTypes();
            objectServiceChargeTypes.IsActive = 1;
            objectServiceChargeTypes.IsDeleted = 0;
            ServiceChargeTypesBLL = new ServiceChargeTypes_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = ServiceChargeTypesBLL.GetAllServiceChargeTypes(objectServiceChargeTypes);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void frmServiceChargeTypes_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllServiceChargeTypes();

        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtDescription.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            int i = dgvList.CurrentRow.Index;
            ServiceChargeTypeID = Convert.ToInt32(dgvList.Rows[i].Cells["ServiceChargeTypeID"].Value.ToString());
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
                ServiceChargeTypeID = Convert.ToInt32(dgvList.Rows[i].Cells["ServiceChargeTypeID"].Value.ToString());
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
            ServiceChargeTypeID = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtDescription)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectServiceChargeTypes = new TSPOS_ServiceChargeTypes();
                objectServiceChargeTypes.ServiceChargeTypeID = ServiceChargeTypeID;
                objectServiceChargeTypes.Description = txtDescription.Text.Trim();
                objectServiceChargeTypes.Remarks = txtRemarks.Text.Trim();
                objectServiceChargeTypes.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectServiceChargeTypes.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectServiceChargeTypes.CreatedBy = SystemHelper.CurrentUserID;

                    ServiceChargeTypesBLL = new ServiceChargeTypes_BLL();
                    ServiceChargeTypesBLL.InsertServiceChargeTypes(objectServiceChargeTypes);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectServiceChargeTypes.ModifiedBy = SystemHelper.CurrentUserID;

                    ServiceChargeTypesBLL = new ServiceChargeTypes_BLL();
                    ServiceChargeTypesBLL.UpdateServiceChargeTypes(objectServiceChargeTypes);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllServiceChargeTypes();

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
