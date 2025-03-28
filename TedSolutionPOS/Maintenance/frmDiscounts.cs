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
    public partial class frmDiscounts : Form
    {
        Discounts_BLL DiscountsBLL;
        TSPOS_Discounts objectDiscounts;
        long DiscountID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";

        public frmDiscounts()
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
            cbDiscountType.Enabled = false;
            txtRate.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            cbDiscountType.SelectedIndex = -1;
            txtRate.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
        }

        private void GetAllDiscount()
        {
            objectDiscounts = new TSPOS_Discounts();
            objectDiscounts.IsActive = 1;
            objectDiscounts.IsDeleted = 0;
            DiscountsBLL = new Discounts_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = DiscountsBLL.GetAllDiscount(objectDiscounts);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void GetAllDiscountType()
        {
            TSPOS_DiscountTypes objectDiscountTypes = new TSPOS_DiscountTypes();
            objectDiscountTypes.IsActive = 1;
            objectDiscountTypes.IsDeleted = 0;

            DiscountTypes_BLL DiscountTypesBLL = new DiscountTypes_BLL();
            DataTable dtList = new DataTable();
            dtList = DiscountTypesBLL.GetAllDiscountType(objectDiscountTypes);
            if (dtList.Rows.Count > 0)
            {
                cbDiscountType.DataSource = dtList;
                cbDiscountType.DisplayMember = "Description";
                cbDiscountType.ValueMember = "DiscountTypeID";
                cbDiscountType.SelectedIndex = -1;
            }
        }

        private void frmDiscounts_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllDiscount();
            GetAllDiscountType();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCode.ReadOnly = true;
            txtDescription.ReadOnly = true;
            cbDiscountType.Enabled = false;
            txtRate.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            int i = dgvList.CurrentRow.Index;
            DiscountID = Convert.ToInt32(dgvList.Rows[i].Cells["DiscountID"].Value.ToString());
            txtCode.Text = dgvList.Rows[i].Cells["DiscountCode"].Value.ToString();
            txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
            cbDiscountType.SelectedValue = dgvList.Rows[i].Cells["DiscountTypeID"].Value.ToString();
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
                cbDiscountType.Enabled = true;
                txtRate.ReadOnly = false;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";


                int i = dgvList.CurrentRow.Index;
                DiscountID = Convert.ToInt32(dgvList.Rows[i].Cells["DiscountID"].Value.ToString());
                txtCode.Text = dgvList.Rows[i].Cells["DiscountCode"].Value.ToString();
                txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
                cbDiscountType.SelectedValue = dgvList.Rows[i].Cells["DiscountTypeID"].Value.ToString();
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
            cbDiscountType.Enabled = true;
            txtRate.ReadOnly = false;
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            cbDiscountType.SelectedIndex = -1;
            txtRate.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
            DiscountID = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtCode)) { return; }
            if (systemHelper.ObjectIsEmpty(txtDescription)) { return; }
            if (systemHelper.ObjectIsEmpty(cbDiscountType)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRate)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectDiscounts = new TSPOS_Discounts();
                objectDiscounts.DiscountID = DiscountID;
                objectDiscounts.DiscountCode = txtCode.Text.Trim();
                objectDiscounts.Description = txtDescription.Text.Trim();
                objectDiscounts.DiscountTypeID = Convert.ToInt32(cbDiscountType.SelectedValue);
                objectDiscounts.Rate = Convert.ToDecimal(txtRate.Text.Trim());
                objectDiscounts.Remarks = txtRemarks.Text.Trim();
                objectDiscounts.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectDiscounts.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectDiscounts.CreatedBy = SystemHelper.CurrentUserID;

                    DiscountsBLL = new Discounts_BLL();
                    DiscountsBLL.InsertDiscounts(objectDiscounts);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectDiscounts.ModifiedBy = SystemHelper.CurrentUserID;

                    DiscountsBLL = new Discounts_BLL();
                    DiscountsBLL.UpdateDiscounts(objectDiscounts);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllDiscount();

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
