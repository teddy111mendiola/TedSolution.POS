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
    public partial class frmTableSets : Form
    {
        TableSets_BLL TableSetsBLL;
        TSPOS_TableSets objectTableSets;
        long TableSetID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";
        public frmTableSets()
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
            cbTableSetType.Enabled = false;
            txtXLocation.ReadOnly = true;
            txtYLocation.ReadOnly = true;
            txtSystemColor.ReadOnly = true;
            txtImageSource.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            
            txtCode.Clear();
            txtDescription.Clear();
            cbTableSetType.SelectedIndex = -1;
            txtXLocation.Clear();
            txtYLocation.Clear();
            txtSystemColor.Clear();
            txtImageSource.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
        }

        private void GetAllTableSets()
        {
            objectTableSets = new TSPOS_TableSets();
            objectTableSets.IsActive = 1;
            objectTableSets.IsDeleted = 0;
            TableSetsBLL = new TableSets_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = TableSetsBLL.GetAllTableSets(objectTableSets);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void GetAllTableSetTypes()
        {
            TSPOS_TableSetTypes objectTableSetTypes = new TSPOS_TableSetTypes();
            objectTableSetTypes.IsActive = 1;
            objectTableSetTypes.IsDeleted = 0;

            TableSetTypes_BLL TableSetTypesBLL = new TableSetTypes_BLL();
            DataTable dtList = new DataTable();
            dtList = TableSetTypesBLL.GetAllTableSetTypes(objectTableSetTypes);
            if (dtList.Rows.Count > 0)
            {
                cbTableSetType.DataSource = dtList;
                cbTableSetType.DisplayMember = "Description";
                cbTableSetType.ValueMember = "TableSetTypeID";
                cbTableSetType.SelectedIndex = -1;
            }
        }

        private void frmTableSets_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllTableSets();
            GetAllTableSetTypes();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
            txtCode.ReadOnly = true;
            txtDescription.ReadOnly = true;
            cbTableSetType.Enabled = false;
            txtXLocation.ReadOnly = true;
            txtYLocation.ReadOnly = true;
            txtSystemColor.ReadOnly = true;
            txtImageSource.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            btnSave.Text = "Update";

            int i = dgvList.CurrentRow.Index;
            TableSetID = Convert.ToInt32(dgvList.Rows[i].Cells["TableSetID"].Value.ToString());
            txtCode.Text = dgvList.Rows[i].Cells["TableSetCode"].Value.ToString();
            txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
            cbTableSetType.SelectedValue = dgvList.Rows[i].Cells["TableSetTypeID"].Value.ToString();
            txtXLocation.Text = dgvList.Rows[i].Cells["XLocation"].Value.ToString();
            txtYLocation.Text = dgvList.Rows[i].Cells["YLocation"].Value.ToString();
            txtSystemColor.Text = dgvList.Rows[i].Cells["SystemFontColor"].Value.ToString();
            txtImageSource.Text = dgvList.Rows[i].Cells["ImageSource"].Value.ToString();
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
                cbTableSetType.Enabled = true;
                txtXLocation.ReadOnly = false;
                txtYLocation.ReadOnly = false;
                txtSystemColor.ReadOnly = false;
                txtImageSource.ReadOnly = false;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";


                int i = dgvList.CurrentRow.Index;
                TableSetID = Convert.ToInt32(dgvList.Rows[i].Cells["TableSetID"].Value.ToString());
                txtCode.Text = dgvList.Rows[i].Cells["TableSetCode"].Value.ToString();
                txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
                cbTableSetType.SelectedValue = dgvList.Rows[i].Cells["TableSetTypeID"].Value.ToString();
                txtXLocation.Text = dgvList.Rows[i].Cells["XLocation"].Value.ToString();
                txtYLocation.Text = dgvList.Rows[i].Cells["YLocation"].Value.ToString();
                txtSystemColor.Text = dgvList.Rows[i].Cells["SystemFontColor"].Value.ToString();
                txtImageSource.Text = dgvList.Rows[i].Cells["ImageSource"].Value.ToString();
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
            cbTableSetType.Enabled = true;
            txtXLocation.ReadOnly = false;
            txtYLocation.ReadOnly = false;
            txtSystemColor.ReadOnly = false;
            txtImageSource.ReadOnly = false;
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            
            txtCode.Clear();
            txtDescription.Clear();
            cbTableSetType.SelectedIndex = -1;
            txtXLocation.Clear();
            txtYLocation.Clear();
            txtSystemColor.Clear();
            txtImageSource.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
            TableSetID = 0;

            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to close this Form? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Dispose(); this.Close(); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtCode)) { return; }
            if (systemHelper.ObjectIsEmpty(txtDescription)) { return; }
            if (systemHelper.ObjectIsEmpty(cbTableSetType)) { return; }
            if (systemHelper.ObjectIsEmpty(txtXLocation)) { return; }
            if (systemHelper.ObjectIsEmpty(txtYLocation)) { return; }
            if (systemHelper.ObjectIsEmpty(txtSystemColor)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectTableSets = new TSPOS_TableSets();
                objectTableSets.TableSetID = TableSetID;
                objectTableSets.TableSetCode = txtCode.Text.Trim();
                objectTableSets.Description = txtDescription.Text.Trim();
                objectTableSets.TableSetTypeID = Convert.ToInt32(cbTableSetType.SelectedValue);
                objectTableSets.XLocation = txtXLocation.Text.Trim();
                objectTableSets.YLocation = txtYLocation.Text.Trim();
                objectTableSets.SystemFontColor = txtSystemColor.Text.Trim();
                objectTableSets.ImageSource = txtImageSource.Text.Trim();
                objectTableSets.Remarks = txtRemarks.Text.Trim();
                objectTableSets.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectTableSets.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectTableSets.CreatedBy = SystemHelper.CurrentUserID;

                    TableSetsBLL = new TableSets_BLL();
                    TableSetsBLL.InsertTableSetTypes(objectTableSets);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectTableSets.ModifiedBy = SystemHelper.CurrentUserID;

                    TableSetsBLL = new TableSets_BLL();
                    TableSetsBLL.UpdateTableSetTypes(objectTableSets);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllTableSets();

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            RefreshField();
        }

    }
}
