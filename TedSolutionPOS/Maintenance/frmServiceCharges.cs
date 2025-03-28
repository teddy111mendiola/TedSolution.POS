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
    public partial class frmServiceCharges : Form
    {
        ServiceCharges_BLL ServiceChargesBLL;
        TSPOS_ServiceCharges objectServiceCharges;
        long ServiceChargeID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";

        public frmServiceCharges()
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
            cbServiceChargeType.Enabled = false;
            txtRate.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            cbServiceChargeType.SelectedIndex = -1;
            txtRate.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
        }

        private void GetAllServiceCharges()
        {
            objectServiceCharges = new TSPOS_ServiceCharges();
            objectServiceCharges.IsActive = 1;
            objectServiceCharges.IsDeleted = 0;
            ServiceChargesBLL = new ServiceCharges_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = ServiceChargesBLL.GetAllServiceCharges(objectServiceCharges);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void GetAllServiceChargeTypes()
        {
            TSPOS_ServiceChargeTypes objectServiceChargeTypes = new TSPOS_ServiceChargeTypes();
            objectServiceChargeTypes.IsActive = 1;
            objectServiceChargeTypes.IsDeleted = 0;

            ServiceChargeTypes_BLL ServiceChargeTypesBLL = new ServiceChargeTypes_BLL();
            DataTable dtList = new DataTable();
            dtList = ServiceChargeTypesBLL.GetAllServiceChargeTypes(objectServiceChargeTypes);
            if (dtList.Rows.Count > 0)
            {
                cbServiceChargeType.DataSource = dtList;
                cbServiceChargeType.DisplayMember = "Description";
                cbServiceChargeType.ValueMember = "ServiceChargeTypeID";
                cbServiceChargeType.SelectedIndex = -1;
            }
        }

        private void frmServiceCharges_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllServiceCharges();
            GetAllServiceChargeTypes();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCode.ReadOnly = true;
            txtDescription.ReadOnly = true;
            cbServiceChargeType.Enabled = false;
            txtRate.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            int i = dgvList.CurrentRow.Index;
            ServiceChargeID = Convert.ToInt32(dgvList.Rows[i].Cells["ServiceChargeID"].Value.ToString());
            txtCode.Text = dgvList.Rows[i].Cells["ServiceChargeCode"].Value.ToString();
            txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
            cbServiceChargeType.SelectedValue = dgvList.Rows[i].Cells["ServiceChargeTypeID"].Value.ToString();
            txtRate.Text = dgvList.Rows[i].Cells["Rate"].Value.ToString();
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
                cbServiceChargeType.Enabled = true;
                txtRate.ReadOnly = false;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";


                int i = dgvList.CurrentRow.Index;
                ServiceChargeID = Convert.ToInt32(dgvList.Rows[i].Cells["ServiceChargeID"].Value.ToString());
                txtCode.Text = dgvList.Rows[i].Cells["ServiceChargeCode"].Value.ToString();
                txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
                cbServiceChargeType.SelectedValue = dgvList.Rows[i].Cells["ServiceChargeTypeID"].Value.ToString();
                txtRate.Text = dgvList.Rows[i].Cells["Rate"].Value.ToString();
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
            cbServiceChargeType.Enabled = true;
            txtRate.ReadOnly = false;
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            cbServiceChargeType.SelectedIndex = -1;
            txtRate.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
            ServiceChargeID = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtCode)) { return; }
            if (systemHelper.ObjectIsEmpty(txtDescription)) { return; }
            if (systemHelper.ObjectIsEmpty(cbServiceChargeType)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRate)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectServiceCharges = new TSPOS_ServiceCharges();
                objectServiceCharges.ServiceChargeID = ServiceChargeID;
                objectServiceCharges.ServiceChargeCode = txtCode.Text.Trim();
                objectServiceCharges.Description = txtDescription.Text.Trim();
                objectServiceCharges.ServiceChargeTypeID = Convert.ToInt32(cbServiceChargeType.SelectedValue);
                objectServiceCharges.Rate = Convert.ToDecimal(txtRate.Text.Trim());
                objectServiceCharges.Remarks = txtRemarks.Text.Trim();
                objectServiceCharges.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectServiceCharges.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectServiceCharges.CreatedBy = SystemHelper.CurrentUserID;

                    ServiceChargesBLL = new ServiceCharges_BLL();
                    ServiceChargesBLL.InsertServiceCharges(objectServiceCharges);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectServiceCharges.ModifiedBy = SystemHelper.CurrentUserID;

                    ServiceChargesBLL = new ServiceCharges_BLL();
                    ServiceChargesBLL.UpdateServiceCharges(objectServiceCharges);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllServiceCharges();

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
