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
    public partial class frmStore : Form
    {
        Store_BLL StoreBLL;
        TSPOS_Store objectStore;
        long StoreID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";

        public frmStore()
        {
            InitializeComponent();
        }

        private void RefreshField()
        {
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = true;


            txtCode.ReadOnly = true;
            txtName.ReadOnly = true;
            cbStoreType.Enabled = false;
            txtAddress.ReadOnly = true;
            txtContactNumber.ReadOnly = true;
            txtTaxNumber.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtName.Clear();
            cbStoreType.SelectedIndex = -1;
            txtAddress.Clear();
            txtContactNumber.Clear();
            txtTaxNumber.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
        }

        private void GetAllStore()
        {
            objectStore = new TSPOS_Store();
            objectStore.IsActive = 1;
            objectStore.IsDeleted = 0;
            StoreBLL = new Store_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = StoreBLL.GetAllStore(objectStore);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void GetAllStoreTypes()
        {
            TSPOS_StoreTypes objectStoreTypes = new TSPOS_StoreTypes();
            objectStoreTypes.IsActive = 1;
            objectStoreTypes.IsDeleted = 0;

            StoreTypes_BLL StoreTypesBLL = new StoreTypes_BLL();
            DataTable dtList = new DataTable();
            dtList = StoreTypesBLL.GetAllStoreTypes(objectStoreTypes);
            if (dtList.Rows.Count > 0)
            {
                cbStoreType.DataSource = dtList;
                cbStoreType.DisplayMember = "Description";
                cbStoreType.ValueMember = "StoreTypeID";
                cbStoreType.SelectedIndex = -1;
            }
        }

        private void frmStore_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllStore();
            GetAllStoreTypes();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCode.ReadOnly = true;
            txtName.ReadOnly = true;
            cbStoreType.Enabled = false;
            txtAddress.ReadOnly = true;
            txtContactNumber.ReadOnly = true;
            txtTaxNumber.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            int i = dgvList.CurrentRow.Index;
            StoreID = Convert.ToInt32(dgvList.Rows[i].Cells["StoreID"].Value.ToString());
            txtCode.Text = dgvList.Rows[i].Cells["StoreCode"].Value.ToString();
            txtName.Text = dgvList.Rows[i].Cells["StoreName"].Value.ToString();
            cbStoreType.SelectedValue = dgvList.Rows[i].Cells["StoreTypeID"].Value.ToString();
            txtAddress.Text = dgvList.Rows[i].Cells["Address"].Value.ToString();
            txtContactNumber.Text = dgvList.Rows[i].Cells["ContactNumber"].Value.ToString();
            txtTaxNumber.Text = dgvList.Rows[i].Cells["TaxNumber"].Value.ToString();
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
                txtName.ReadOnly = false;
                cbStoreType.Enabled = true;
                txtAddress.ReadOnly = false;
                txtContactNumber.ReadOnly = false;
                txtTaxNumber.ReadOnly = false;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";


                int i = dgvList.CurrentRow.Index;
                StoreID = Convert.ToInt32(dgvList.Rows[i].Cells["StoreID"].Value.ToString());
                txtCode.Text = dgvList.Rows[i].Cells["StoreCode"].Value.ToString();
                txtName.Text = dgvList.Rows[i].Cells["StoreName"].Value.ToString();
                cbStoreType.SelectedValue = dgvList.Rows[i].Cells["StoreTypeID"].Value.ToString();
                txtAddress.Text = dgvList.Rows[i].Cells["Address"].Value.ToString();
                txtContactNumber.Text = dgvList.Rows[i].Cells["ContactNumber"].Value.ToString();
                txtTaxNumber.Text = dgvList.Rows[i].Cells["TaxNumber"].Value.ToString();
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

            txtName.ReadOnly = false;
            cbStoreType.Enabled = true;
            txtAddress.ReadOnly = false;
            txtContactNumber.ReadOnly = false;
            txtTaxNumber.ReadOnly = false;

            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtName.Clear();
            cbStoreType.SelectedIndex = -1;
            txtAddress.Clear();
            txtContactNumber.Clear();
            txtTaxNumber.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
            StoreID = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtCode)) { return; }
            if (systemHelper.ObjectIsEmpty(txtName)) { return; }
            if (systemHelper.ObjectIsEmpty(cbStoreType)) { return; }
            if (systemHelper.ObjectIsEmpty(txtAddress)) { return; }
            if (systemHelper.ObjectIsEmpty(txtContactNumber)) { return; }
            if (systemHelper.ObjectIsEmpty(txtTaxNumber)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectStore = new TSPOS_Store();
                objectStore.StoreID = StoreID;
                objectStore.StoreCode = txtCode.Text.Trim();
                objectStore.StoreName = txtName.Text.Trim();
                objectStore.Address = txtAddress.Text.Trim();
                objectStore.ContactNumber = txtContactNumber.Text.Trim();
                objectStore.TaxNumber = txtTaxNumber.Text.Trim();
                objectStore.StoreTypeID = Convert.ToInt32(cbStoreType.SelectedValue);
                objectStore.Remarks = txtRemarks.Text.Trim();
                objectStore.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectStore.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectStore.CreatedBy = SystemHelper.CurrentUserID;

                    StoreBLL = new Store_BLL();
                    StoreBLL.InsertStore(objectStore);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectStore.ModifiedBy = SystemHelper.CurrentUserID;

                    StoreBLL = new Store_BLL();
                    StoreBLL.UpdateStore(objectStore);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllStore();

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
