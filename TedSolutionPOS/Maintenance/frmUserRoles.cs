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
    public partial class frmUserRoles : Form
    {
        TSPOS_UserRoles objectUserRoles;
        UserRoles_BLL UserRolesBLL;
        long UserRoleID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        public frmUserRoles()
        {
            InitializeComponent();
        }

        private void RefreshField()
        {
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = true;

            cbUser.Enabled = false;
            cbRole.Enabled = false;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            cbUser.SelectedIndex = -1;
            cbRole.SelectedIndex = -1;
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;
            btnSave.Text = "Save";

            UserRoleID = 0;
        }

        private void GetAllUserRoles()
        {
            objectUserRoles = new TSPOS_UserRoles();
            objectUserRoles.IsActive = 1;
            objectUserRoles.IsDeleted = 0;
            UserRolesBLL = new UserRoles_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = UserRolesBLL.GetAllUserRoles(objectUserRoles);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void GetAllUsers()
        {
            TSPOS_Users objectUsers = new TSPOS_Users();
            objectUsers.IsActive = 1;
            objectUsers.IsDeleted = 0;

            Users_BLL UsersBLL = new Users_BLL();
            DataTable dtList = new DataTable();
            dtList = UsersBLL.GetAllUsers(objectUsers);
            if (dtList.Rows.Count > 0)
            {
                cbUser.DataSource = dtList;
                cbUser.DisplayMember = "UserCode";
                cbUser.ValueMember = "UserID";
                cbUser.SelectedIndex = -1;
            }
        }
       
        private void GetAllRoles()
        {
            TSPOS_Roles objectRoles = new TSPOS_Roles();
            objectRoles.IsActive = 1;
            objectRoles.IsDeleted = 0;

            Roles_BLL RolesBLL = new Roles_BLL();
            DataTable dtList = new DataTable();
            dtList = RolesBLL.GetAllRoles(objectRoles);
            if (dtList.Rows.Count > 0)
            {
                cbRole.DataSource = dtList;
                cbRole.DisplayMember = "Description";
                cbRole.ValueMember = "RoleID";
                cbRole.SelectedIndex = -1;
            }
        }

        private void frmUserRoles_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllUserRoles();
            GetAllUsers();
            GetAllRoles();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            cbUser.Enabled = false;
            cbRole.Enabled = false;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;
            //btnSave.Text = "Update";

            int i = dgvList.CurrentRow.Index;
            UserRoleID = Convert.ToInt32(dgvList.Rows[i].Cells["UserRoleID"].Value.ToString());
            cbUser.SelectedValue = dgvList.Rows[i].Cells["UserID"].Value.ToString();
            cbRole.SelectedValue = dgvList.Rows[i].Cells["RoleID"].Value.ToString();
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

                cbUser.Enabled = true;
                cbRole.Enabled = true;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";

                int i = dgvList.CurrentRow.Index;
                UserRoleID = Convert.ToInt32(dgvList.Rows[i].Cells["UserRoleID"].Value.ToString());
                cbUser.SelectedValue = dgvList.Rows[i].Cells["UserID"].Value.ToString();
                cbRole.SelectedValue = dgvList.Rows[i].Cells["RoleID"].Value.ToString();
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

            cbUser.Enabled = true;
            cbRole.Enabled = true;
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            cbUser.SelectedIndex = -1;
            cbRole.SelectedIndex = -1;
            txtRemarks.Clear();
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
            UserRoleID = 0;

            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to close this Form? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Dispose(); this.Close(); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(cbUser)) { return; }
            if (systemHelper.ObjectIsEmpty(cbRole)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectUserRoles = new TSPOS_UserRoles();
                objectUserRoles.UserRoleID = UserRoleID;
                objectUserRoles.UserID = Convert.ToInt32(cbUser.SelectedValue);
                objectUserRoles.RoleID = Convert.ToInt32(cbRole.SelectedValue);
                objectUserRoles.Remarks = txtRemarks.Text.Trim();
                objectUserRoles.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectUserRoles.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectUserRoles.CreatedBy = SystemHelper.CurrentUserID;

                    UserRolesBLL = new UserRoles_BLL();
                    UserRolesBLL.InsertUserRoles(objectUserRoles);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectUserRoles.ModifiedBy = SystemHelper.CurrentUserID;

                    UserRolesBLL = new UserRoles_BLL();
                    UserRolesBLL.UpdateUserRoles(objectUserRoles);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllUserRoles();

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            RefreshField();
        }

    }
}
