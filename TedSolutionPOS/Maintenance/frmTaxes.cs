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
    public partial class frmTaxes : Form
    {
        Taxes_BLL TaxesBLL;
        TSPOS_Taxes objectTaxes;
        long TaxID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";
        public frmTaxes()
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
            cbTaxType.Enabled = false;
            txtRate.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            cbTaxType.SelectedIndex = -1;
            txtRate.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
        }

        private void GetAllTaxes()
        {
            objectTaxes = new TSPOS_Taxes();
            objectTaxes.IsActive = 1;
            objectTaxes.IsDeleted = 0;
            TaxesBLL = new Taxes_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = TaxesBLL.GetAllTaxes(objectTaxes);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void GetAllTaxTypes()
        {
            TSPOS_TaxTypes objectTaxTypes = new TSPOS_TaxTypes();
            objectTaxTypes.IsActive = 1;
            objectTaxTypes.IsDeleted = 0;
            TaxTypes_BLL TaxTypesBLL = new TaxTypes_BLL();
            DataTable dtList = new DataTable();
            dtList = TaxTypesBLL.GetAllTaxTypes(objectTaxTypes);
            if (dtList.Rows.Count > 0)
            {
                cbTaxType.DataSource = dtList;
                cbTaxType.DisplayMember = "Description";
                cbTaxType.ValueMember = "TaxTypeID";
                cbTaxType.SelectedIndex = -1;
            }
        }

        private void frmTaxes_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllTaxes();
            GetAllTaxTypes();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCode.ReadOnly = true;
            txtDescription.ReadOnly = true;
            cbTaxType.Enabled = false;
            txtRate.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            int i = dgvList.CurrentRow.Index;
            TaxID = Convert.ToInt32(dgvList.Rows[i].Cells["TaxID"].Value.ToString());
            txtCode.Text = dgvList.Rows[i].Cells["TaxCode"].Value.ToString();
            txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
            cbTaxType.SelectedValue = dgvList.Rows[i].Cells["TaxTypeID"].Value.ToString();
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
                cbTaxType.Enabled = true;
                txtRate.ReadOnly = false;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";


                int i = dgvList.CurrentRow.Index;
                TaxID = Convert.ToInt32(dgvList.Rows[i].Cells["TaxID"].Value.ToString());
                txtCode.Text = dgvList.Rows[i].Cells["TaxCode"].Value.ToString();
                txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
                cbTaxType.SelectedValue = dgvList.Rows[i].Cells["TaxTypeID"].Value.ToString();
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
            cbTaxType.Enabled = true;
            txtRate.ReadOnly = false;
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            cbTaxType.SelectedIndex = -1;
            txtRate.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
            TaxID = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtCode)) { return; }
            if (systemHelper.ObjectIsEmpty(txtDescription)) { return; }
            if (systemHelper.ObjectIsEmpty(cbTaxType)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRate)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            decimal rateValue;
            if (!decimal.TryParse(txtRate.Text, out rateValue))
            {
                systemHelper.ValidationMessage("Invalid [Rate] Format, it should be decimal value!");
                return;
            }
            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectTaxes = new TSPOS_Taxes();
                objectTaxes.TaxID = TaxID;
                objectTaxes.TaxCode = txtCode.Text.Trim();
                objectTaxes.Description = txtDescription.Text.Trim();

                objectTaxes.TaxTypeID = Convert.ToInt32(cbTaxType.SelectedValue);
                objectTaxes.Rate = Convert.ToDecimal(txtRate.Text.Trim());


                objectTaxes.Remarks = txtRemarks.Text.Trim();
                objectTaxes.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectTaxes.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectTaxes.CreatedBy = SystemHelper.CurrentUserID;

                    TaxesBLL = new Taxes_BLL();
                    TaxesBLL.InsertTaxes(objectTaxes);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectTaxes.ModifiedBy = SystemHelper.CurrentUserID;

                    TaxesBLL = new Taxes_BLL();
                    TaxesBLL.UpdateTaxes(objectTaxes);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllTaxes();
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
