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
    public partial class frmPromos : Form
    {
        Promos_BLL PromosBLL;
        TSPOS_Promos objectPromos;
        long PromoID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";

        public frmPromos()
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
            dtpDateFrom.Enabled = false;
            dtpDateTo.Enabled = false;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            dtpDateFrom.Value = DateTime.Now;
            dtpDateTo.Value = DateTime.Now;
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
        }

        private void GetAllPromos()
        {
            objectPromos = new TSPOS_Promos();
            objectPromos.IsActive = 1;
            objectPromos.IsDeleted = 0;
            PromosBLL = new Promos_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = PromosBLL.GetAllPromos(objectPromos);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void frmPromos_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllPromos();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCode.ReadOnly = true;
            txtDescription.ReadOnly = true;
            dtpDateFrom.Enabled = false;
            dtpDateTo.Enabled = false;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            int i = dgvList.CurrentRow.Index;
            PromoID = Convert.ToInt32(dgvList.Rows[i].Cells["PromoID"].Value.ToString());
            txtCode.Text = dgvList.Rows[i].Cells["PromoCode"].Value.ToString();
            txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
            dtpDateFrom.Value = Convert.ToDateTime(dgvList.Rows[i].Cells["DateFrom"].Value.ToString());
            dtpDateTo.Value= Convert.ToDateTime(dgvList.Rows[i].Cells["DateTo"].Value.ToString());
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
                dtpDateFrom.Enabled = true;
                dtpDateTo.Enabled = true;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";


                int i = dgvList.CurrentRow.Index;
                PromoID = Convert.ToInt32(dgvList.Rows[i].Cells["PromoID"].Value.ToString());
                txtCode.Text = dgvList.Rows[i].Cells["PromoCode"].Value.ToString();
                txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
                dtpDateFrom.Value = Convert.ToDateTime(dgvList.Rows[i].Cells["DateFrom"].Value.ToString());
                dtpDateTo.Value = Convert.ToDateTime(dgvList.Rows[i].Cells["DateTo"].Value.ToString());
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
            dtpDateFrom.Enabled = true;
            dtpDateTo.Enabled = true;
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtDescription.Clear();
            dtpDateFrom.Value = DateTime.Now;
            dtpDateTo.Value = DateTime.Now;
            txtRemarks.Clear();
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
            PromoID = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtCode)) { return; }
            if (systemHelper.ObjectIsEmpty(txtDescription)) { return; }
            if (systemHelper.ObjectIsEmpty(dtpDateFrom)) { return; }
            if (systemHelper.ObjectIsEmpty(dtpDateTo)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectPromos = new TSPOS_Promos();
                objectPromos.PromoID = PromoID;
                objectPromos.PromoCode = txtCode.Text.Trim();
                objectPromos.Description = txtDescription.Text.Trim();
                objectPromos.DateFrom = dtpDateFrom.Value;
                objectPromos.DateTo = dtpDateTo.Value;
                objectPromos.Remarks = txtRemarks.Text.Trim();
                objectPromos.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectPromos.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectPromos.CreatedBy = SystemHelper.CurrentUserID;

                    PromosBLL = new Promos_BLL();
                    PromosBLL.InsertPromos(objectPromos);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectPromos.ModifiedBy = SystemHelper.CurrentUserID;

                    PromosBLL = new Promos_BLL();
                    PromosBLL.UpdatePromos(objectPromos);
                    systemHelper.InformationMessage("objectPromos Updated!");

                }

                RefreshField();
                GetAllPromos();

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
