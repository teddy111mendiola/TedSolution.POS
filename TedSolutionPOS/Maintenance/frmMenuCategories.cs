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
    public partial class frmMenuCategories : Form
    {
        MenuCategories_BLL MenuCategoriesBLL;
        TSPOS_MenuCategories objectMenuCategeries;
        long MenuCategoryID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?|";
        readonly string AllowedKeysNumber = "0123456789";

        public frmMenuCategories()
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
            txtXLocation.ReadOnly = true;
            txtYLocation.ReadOnly = true;
            txtSystemColor.ReadOnly = true;
            txtImageSource.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;
            txtCode.Clear();
            txtDescription.Clear();
            txtXLocation.Clear();
            txtYLocation.Clear();
            txtSystemColor.Clear();
            txtImageSource.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;
            btnSave.Text = "Save";
        }

        private void frmMenuCategories_Load(object sender, EventArgs e)
        {
            RefreshField();
            getAllMenuCategories();
        }

        private void getAllMenuCategories()
        {
            objectMenuCategeries = new TSPOS_MenuCategories();
            objectMenuCategeries.IsActive = 1;
            objectMenuCategeries.IsDeleted = 0;
            MenuCategoriesBLL = new MenuCategories_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = MenuCategoriesBLL.GetAllMenuCategories(objectMenuCategeries);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to close this Form? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Dispose(); this.Close(); }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            btnNew.Enabled = false;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;

            txtCode.ReadOnly = false;
            txtDescription.ReadOnly = false;
            txtXLocation.ReadOnly = false;
            txtYLocation.ReadOnly = false;
            txtSystemColor.ReadOnly = false;
            txtImageSource.ReadOnly = false;
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            btnSave.Text = "Save";
            MenuCategoryID = 0;
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtCode)) { return; }
            if (systemHelper.ObjectIsEmpty(txtDescription)) { return; }
            if (systemHelper.ObjectIsEmpty(txtXLocation)) { return; }
            if (systemHelper.ObjectIsEmpty(txtYLocation)) { return; }
            if (systemHelper.ObjectIsEmpty(txtSystemColor)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectMenuCategeries = new TSPOS_MenuCategories();
                objectMenuCategeries.MenuCategoryID = MenuCategoryID;
                objectMenuCategeries.MenuCategoryCode = txtCode.Text.Trim();
                objectMenuCategeries.Description = txtDescription.Text.Trim();
                objectMenuCategeries.XLocation = txtXLocation.Text.Trim();
                objectMenuCategeries.YLocation = txtYLocation.Text.Trim();
                objectMenuCategeries.SystemFontColor = txtSystemColor.Text.Trim();
                objectMenuCategeries.ImageSource = txtImageSource.Text.Trim();
                objectMenuCategeries.Remarks = txtRemarks.Text.Trim();
                objectMenuCategeries.IsActive = chkIsActive.Checked == true ? 1 : 0 ;
                objectMenuCategeries.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;
                
                if (btnSave.Text == "Save")
                {
                    objectMenuCategeries.CreatedBy = SystemHelper.CurrentUserID;

                    MenuCategoriesBLL = new MenuCategories_BLL();
                    MenuCategoriesBLL.InsertMenuCategories(objectMenuCategeries);
                    systemHelper.InformationMessage("Site Successfully Saved!");
                    
                }
                else
                {
                    objectMenuCategeries.ModifiedBy = SystemHelper.CurrentUserID;

                    MenuCategoriesBLL = new MenuCategories_BLL();
                    MenuCategoriesBLL.UpdateMenuCategories(objectMenuCategeries);
                    systemHelper.InformationMessage("Site Successfully Updated!");

                }

                RefreshField();
                getAllMenuCategories();

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            RefreshField();
        }

        private void dgvList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to View/Edit this Record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                btnNew.Enabled = false;
                btnSave.Enabled = true;
                btnCancel.Enabled = true;

                txtCode.ReadOnly = false;
                txtDescription.ReadOnly = false;
                txtXLocation.ReadOnly = false;
                txtYLocation.ReadOnly = false;
                txtSystemColor.ReadOnly = false;
                txtImageSource.ReadOnly = false;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";

                int i = dgvList.CurrentRow.Index;
                MenuCategoryID = Convert.ToInt32(dgvList.Rows[i].Cells["MenuCategoryID"].Value.ToString());
                txtCode.Text = dgvList.Rows[i].Cells["MenuCategoryCode"].Value.ToString();
                txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
                txtXLocation.Text = dgvList.Rows[i].Cells["XLocation"].Value.ToString();
                txtYLocation.Text = dgvList.Rows[i].Cells["YLocation"].Value.ToString();
                txtSystemColor.Text = dgvList.Rows[i].Cells["SystemFontColor"].Value.ToString();
                txtImageSource.Text = dgvList.Rows[i].Cells["ImageSource"].Value.ToString();
                txtRemarks.Text = dgvList.Rows[i].Cells["Remarks"].Value.ToString();
                chkIsActive.Checked = dgvList.Rows[i].Cells["IsActive"].Value.ToString() == "1" ? true : false;
                chkIsDeleted.Checked = dgvList.Rows[i].Cells["IsDeleted"].Value.ToString() == "1" ? true : false;
            }
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //btnNew.Enabled = false;
            //btnSave.Enabled = true;
            //btnCancel.Enabled = true;

            txtCode.ReadOnly = true;
            txtDescription.ReadOnly = true;
            txtXLocation.ReadOnly = true;
            txtYLocation.ReadOnly = true;
            txtSystemColor.ReadOnly = true;
            txtImageSource.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            //btnSave.Text = "Update";

            int i = dgvList.CurrentRow.Index;
            MenuCategoryID = Convert.ToInt32(dgvList.Rows[i].Cells["MenuCategoryID"].Value.ToString());
            txtCode.Text = dgvList.Rows[i].Cells["MenuCategoryCode"].Value.ToString();
            txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
            txtXLocation.Text = dgvList.Rows[i].Cells["XLocation"].Value.ToString();
            txtYLocation.Text = dgvList.Rows[i].Cells["YLocation"].Value.ToString();
            txtSystemColor.Text = dgvList.Rows[i].Cells["SystemFontColor"].Value.ToString();
            txtImageSource.Text = dgvList.Rows[i].Cells["ImageSource"].Value.ToString();
            txtRemarks.Text = dgvList.Rows[i].Cells["Remarks"].Value.ToString();
            chkIsActive.Checked = dgvList.Rows[i].Cells["IsActive"].Value.ToString() == "1" ? true : false;
            chkIsDeleted.Checked = dgvList.Rows[i].Cells["IsDeleted"].Value.ToString() == "1" ? true : false;
        }

        private void txtCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Space))
            { e.Handled = false; }
            else if (e.KeyChar == Convert.ToChar(Keys.Back))
            { e.Handled = false; }
            else { e.Handled = !AllowedKeys.Contains(e.KeyChar); }
        }

        private void txtDescription_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Space))
            { e.Handled = false; }
            else if (e.KeyChar == Convert.ToChar(Keys.Back))
            { e.Handled = false; }
            else { e.Handled = !AllowedKeys.Contains(e.KeyChar); }
        }

    }
}
