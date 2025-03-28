using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TedSolutionBOL;
using TedSolutionBLL;
namespace TedSolutionPOS
{
    public partial class frmTableSetTypes : Form
    {
        TSPOS_TableSetTypes objectTableSetTypes;
        TableSetTypes_BLL TableSetTypesBLL;
        long TableSetTypeID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        public frmTableSetTypes()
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

            TableSetTypeID = 0;
        }
        private void GetAllTableSetTypes()
        {
            objectTableSetTypes= new TSPOS_TableSetTypes();
            objectTableSetTypes.IsActive = 1;
            objectTableSetTypes.IsDeleted = 0;
            TableSetTypesBLL = new TableSetTypes_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = TableSetTypesBLL.GetAllTableSetTypes(objectTableSetTypes);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void frmTableSetTypes_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllTableSetTypes();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtDescription.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            int i = dgvList.CurrentRow.Index;
            TableSetTypeID = Convert.ToInt32(dgvList.Rows[i].Cells["TableSetTypeID"].Value.ToString());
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
                TableSetTypeID = Convert.ToInt32(dgvList.Rows[i].Cells["TableSetTypeID"].Value.ToString());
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
            TableSetTypeID = 0;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to close this Form? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Dispose(); this.Close(); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtDescription)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectTableSetTypes = new TSPOS_TableSetTypes();
                objectTableSetTypes.TableSetTypeID = TableSetTypeID;
                objectTableSetTypes.Description = txtDescription.Text.Trim();
                objectTableSetTypes.Remarks = txtRemarks.Text.Trim();
                objectTableSetTypes.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectTableSetTypes.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectTableSetTypes.CreatedBy = SystemHelper.CurrentUserID;

                    TableSetTypesBLL = new TableSetTypes_BLL();
                    TableSetTypesBLL.InsertTableSetTypes(objectTableSetTypes);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectTableSetTypes.ModifiedBy = SystemHelper.CurrentUserID;

                    TableSetTypesBLL = new TableSetTypes_BLL();
                    TableSetTypesBLL.UpdateTableSetTypes(objectTableSetTypes);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllTableSetTypes();

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            RefreshField();
        }
    }
}
