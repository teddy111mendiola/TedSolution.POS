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
    public partial class frmAdvertisements : Form
    {
        Advertisements_BLL AdvertisementsBLL;
        TSPOS_Advertisements objectAdvertisements;
        long AdvertisementID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";

        public frmAdvertisements()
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

        private void GetAllAdvertisements()
        {
            objectAdvertisements = new TSPOS_Advertisements();
            objectAdvertisements.IsActive = 1;
            objectAdvertisements.IsDeleted = 0;
            AdvertisementsBLL = new Advertisements_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = AdvertisementsBLL.GetAllAdvertisements(objectAdvertisements);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void frmAdvertisements_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllAdvertisements();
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
            AdvertisementID = Convert.ToInt32(dgvList.Rows[i].Cells["AdvertisementID"].Value.ToString());
            txtCode.Text = dgvList.Rows[i].Cells["AdvertisementCode"].Value.ToString();
            txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
            dtpDateFrom.Value = Convert.ToDateTime(dgvList.Rows[i].Cells["DateFrom"].Value.ToString());
            dtpDateTo.Value = Convert.ToDateTime(dgvList.Rows[i].Cells["DateTo"].Value.ToString());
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
                AdvertisementID = Convert.ToInt32(dgvList.Rows[i].Cells["AdvertisementID"].Value.ToString());
                txtCode.Text = dgvList.Rows[i].Cells["AdvertisementCode"].Value.ToString();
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
            AdvertisementID = 0;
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
                objectAdvertisements = new TSPOS_Advertisements();
                objectAdvertisements.AdvertisementID = AdvertisementID;
                objectAdvertisements.AdvertisementCode = txtCode.Text.Trim();
                objectAdvertisements.Description = txtDescription.Text.Trim();
                objectAdvertisements.DateFrom = dtpDateFrom.Value;
                objectAdvertisements.DateTo = dtpDateTo.Value;
                objectAdvertisements.Remarks = txtRemarks.Text.Trim();
                objectAdvertisements.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectAdvertisements.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectAdvertisements.CreatedBy = SystemHelper.CurrentUserID;

                    AdvertisementsBLL = new Advertisements_BLL();
                    AdvertisementsBLL.InsertAdvertisements(objectAdvertisements);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectAdvertisements.ModifiedBy = SystemHelper.CurrentUserID;

                    AdvertisementsBLL = new Advertisements_BLL();
                    AdvertisementsBLL.UpdateAdvertisements(objectAdvertisements);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllAdvertisements();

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
