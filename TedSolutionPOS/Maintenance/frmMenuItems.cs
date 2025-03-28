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
    public partial class frmMenuItems : Form
    {
        MenuItems_BLL MenuItemsBLL;
        TSPOS_MenuItems objectMenuItems;
        long MenuItemID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";

        public frmMenuItems()
        {
            InitializeComponent();
        }

        private void RefreshField()
        {
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = true;

            cbMenuCategory.Enabled = false;
            txtCode.ReadOnly = true;
            txtDescription.ReadOnly = true;
            txtPrice.ReadOnly = true;
            txtXLocation.ReadOnly = true;
            txtYLocation.ReadOnly = true;
            txtSystemColor.ReadOnly = true;
            txtImageSource.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;
            chkIsTopLevel.Enabled = false;

            cbMenuCategory.SelectedIndex = -1;
            txtCode.Clear();
            txtDescription.Clear();
            txtPrice.Clear();
            txtXLocation.Clear();
            txtYLocation.Clear();
            txtSystemColor.Clear();
            txtImageSource.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;
            chkIsTopLevel.Checked = false;
            btnSave.Text = "Save";
        }

        private void getAllMenuitems()
        {
            objectMenuItems = new TSPOS_MenuItems();
            objectMenuItems.IsActive = 1;
            objectMenuItems.IsDeleted = 0;
            MenuItemsBLL = new MenuItems_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = MenuItemsBLL.GetAllMenuItems(objectMenuItems);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void getAllMenuCategories()
        {
            TSPOS_MenuCategories objectMenuCategeries = new TSPOS_MenuCategories();
            objectMenuCategeries.IsActive = 1;
            objectMenuCategeries.IsDeleted = 0;

            MenuCategories_BLL MenuCategoriesBLL = new MenuCategories_BLL();
            DataTable dtList = new DataTable();
            dtList = MenuCategoriesBLL.GetAllMenuCategories(objectMenuCategeries);
            if (dtList.Rows.Count > 0)
            {
                cbMenuCategory.DataSource = dtList;
                cbMenuCategory.DisplayMember = "Description";
                cbMenuCategory.ValueMember = "MenuCategoryID";
                cbMenuCategory.SelectedIndex = -1;
            }
        }

        private void frmMenuItems_Load(object sender, EventArgs e)
        {
            RefreshField();
            getAllMenuitems();
            getAllMenuCategories();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            RefreshField();

            cbMenuCategory.Enabled = false;
            txtCode.ReadOnly = true;
            txtDescription.ReadOnly = true;
            txtPrice.ReadOnly = true;
            txtXLocation.ReadOnly = true;
            txtYLocation.ReadOnly = true;
            txtSystemColor.ReadOnly = true;
            txtImageSource.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;
            chkIsTopLevel.Enabled = false;

            int i = dgvList.CurrentRow.Index;
            MenuItemID = Convert.ToInt32(dgvList.Rows[i].Cells["MenuItemID"].Value.ToString());
            cbMenuCategory.SelectedValue = dgvList.Rows[i].Cells["MenuCategoryID"].Value.ToString();
            txtCode.Text = dgvList.Rows[i].Cells["MenuItemCode"].Value.ToString();
            txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
            txtPrice.Text = dgvList.Rows[i].Cells["Price"].Value.ToString();
            txtXLocation.Text = dgvList.Rows[i].Cells["XLocation"].Value.ToString();
            txtYLocation.Text = dgvList.Rows[i].Cells["YLocation"].Value.ToString();
            txtSystemColor.Text = dgvList.Rows[i].Cells["SystemFontColor"].Value.ToString();
            txtImageSource.Text = dgvList.Rows[i].Cells["ImageSource"].Value.ToString();
            txtRemarks.Text = dgvList.Rows[i].Cells["Remarks"].Value.ToString();
            chkIsActive.Checked = dgvList.Rows[i].Cells["IsActive"].Value.ToString() == "1" ? true : false;
            chkIsDeleted.Checked = dgvList.Rows[i].Cells["IsDeleted"].Value.ToString() == "1" ? true : false;
            chkIsTopLevel.Checked = dgvList.Rows[i].Cells["IsTopLevel"].Value.ToString() == "1" ? true : false;
        }

        private void dgvList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Edit this Record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                btnNew.Enabled = false;
                btnSave.Enabled = true;
                btnCancel.Enabled = true;

                cbMenuCategory.Enabled = true;
                txtCode.ReadOnly = false;
                txtDescription.ReadOnly = false;
                txtPrice.ReadOnly = false;
                txtXLocation.ReadOnly = false;
                txtYLocation.ReadOnly = false;
                txtSystemColor.ReadOnly = false;
                txtImageSource.ReadOnly = false;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;
                chkIsTopLevel.Enabled = true;
                btnSave.Text = "Update";

                //getAllMenuCategories();

                int i = dgvList.CurrentRow.Index;
                MenuItemID = Convert.ToInt32(dgvList.Rows[i].Cells["MenuItemID"].Value.ToString());
                cbMenuCategory.SelectedValue = dgvList.Rows[i].Cells["MenuCategoryID"].Value.ToString();
                txtCode.Text = dgvList.Rows[i].Cells["MenuItemCode"].Value.ToString();
                txtDescription.Text = dgvList.Rows[i].Cells["Description"].Value.ToString();
                txtPrice.Text = dgvList.Rows[i].Cells["Price"].Value.ToString();
                txtXLocation.Text = dgvList.Rows[i].Cells["XLocation"].Value.ToString();
                txtYLocation.Text = dgvList.Rows[i].Cells["YLocation"].Value.ToString();
                txtSystemColor.Text = dgvList.Rows[i].Cells["SystemFontColor"].Value.ToString();
                txtImageSource.Text = dgvList.Rows[i].Cells["ImageSource"].Value.ToString();
                txtRemarks.Text = dgvList.Rows[i].Cells["Remarks"].Value.ToString();
                chkIsActive.Checked = dgvList.Rows[i].Cells["IsActive"].Value.ToString() == "1" ? true : false;
                chkIsDeleted.Checked = dgvList.Rows[i].Cells["IsDeleted"].Value.ToString() == "1" ? true : false;
                chkIsTopLevel.Checked = dgvList.Rows[i].Cells["IsTopLevel"].Value.ToString() == "1" ? true : false;
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            btnNew.Enabled = false;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;

            cbMenuCategory.Enabled = true;
            txtCode.ReadOnly = false;
            txtDescription.ReadOnly = false;
            txtPrice.ReadOnly = false;
            txtXLocation.ReadOnly = false;
            txtYLocation.ReadOnly = false;
            txtSystemColor.ReadOnly = false;
            txtImageSource.ReadOnly = false;
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;
            chkIsTopLevel.Enabled = true;


            cbMenuCategory.SelectedIndex = -1;
            txtCode.Clear();
            txtDescription.Clear();
            txtPrice.Clear();
            txtXLocation.Clear();
            txtYLocation.Clear();
            txtSystemColor.Clear();
            txtImageSource.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;
            chkIsTopLevel.Checked = false;

            btnSave.Text = "Save";
            MenuItemID = 0;

            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(cbMenuCategory)) { return; }
            if (systemHelper.ObjectIsEmpty(txtCode)) { return; }
            if (systemHelper.ObjectIsEmpty(txtDescription)) { return; }
            if (systemHelper.ObjectIsEmpty(txtPrice)) { return; }
            if (systemHelper.ObjectIsEmpty(txtXLocation)) { return; }
            if (systemHelper.ObjectIsEmpty(txtYLocation)) { return; }
            if (systemHelper.ObjectIsEmpty(txtSystemColor)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectMenuItems = new TSPOS_MenuItems();
                objectMenuItems.MenuItemID = MenuItemID;
                objectMenuItems.MenuCategoryID = Convert.ToInt32(cbMenuCategory.SelectedValue);
                objectMenuItems.MenuItemCode = txtCode.Text.Trim();
                objectMenuItems.Description = txtDescription.Text.Trim();
                objectMenuItems.Price = Convert.ToDecimal(txtPrice.Text.Trim());
                objectMenuItems.IsTopLevel = chkIsTopLevel.Checked == true ? 1 : 0;
                objectMenuItems.XLocation = txtXLocation.Text.Trim();
                objectMenuItems.YLocation = txtYLocation.Text.Trim();
                objectMenuItems.SystemFontColor = txtSystemColor.Text.Trim();
                objectMenuItems.ImageSource = txtImageSource.Text.Trim();
                objectMenuItems.Remarks = txtRemarks.Text.Trim();
                objectMenuItems.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectMenuItems.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectMenuItems.CreatedBy = SystemHelper.CurrentUserID;

                    MenuItemsBLL = new MenuItems_BLL();
                    MenuItemsBLL.InsertMenuItems(objectMenuItems);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectMenuItems.ModifiedBy = SystemHelper.CurrentUserID;

                    MenuItemsBLL = new MenuItems_BLL();
                    MenuItemsBLL.UpdateMenuItems(objectMenuItems);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                getAllMenuitems();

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
