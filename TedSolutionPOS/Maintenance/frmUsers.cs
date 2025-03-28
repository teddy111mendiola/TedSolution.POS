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
    public partial class frmUsers : Form
    {
        TSPOS_Users objectUsers;
        Users_BLL UsersBLL;
        long UserID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?|";
        readonly string AllowedKeysNumber = "0123456789";

        public frmUsers()
        {
            InitializeComponent();
        }

        private void RefreshField()
        {
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = true;

            txtUsercode.ReadOnly = true;
            txtLastname.ReadOnly = true;
            txtFirstname.ReadOnly = true;
            txtMiddlename.ReadOnly = true;
            cbUserStatus.Enabled = false;
            cbDepartment.Enabled = false;
            cbPosition.Enabled = false;
            txtAccessCode.ReadOnly = true;
            txtSwipeCode.ReadOnly = true;
            dtpBirthday.Enabled = false;
            txtAddress.ReadOnly = true;
            dtpDateHired.Enabled = false;
            txtContactNo.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtUsercode.Clear();
            txtLastname.Clear();
            txtFirstname.Clear();
            txtMiddlename.Clear();
            cbUserStatus.SelectedIndex = -1;
            cbDepartment.SelectedIndex = -1;
            cbPosition.SelectedIndex = -1;
            txtAccessCode.Clear();
            txtSwipeCode.Clear();
            dtpBirthday.Value = DateTime.Now;
            txtAddress.Clear();
            dtpDateHired.Value = DateTime.Now;
            txtContactNo.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
        }

        private void GetAllUsers()
        {
            objectUsers = new TSPOS_Users();
            objectUsers.IsActive = 1;
            objectUsers.IsDeleted = 0;

            UsersBLL = new Users_BLL();
            DataTable dtList = new DataTable();
            dtList = UsersBLL.GetAllUsers(objectUsers);
            if (dtList.Rows.Count > 0)
                dgvList.DataSource = null;
                dgvList.DataSource = dtList;
                dgvList.Columns[0].Visible = false;
        }

        private void GetAllUserStatus()
        {
            TSPOS_UserStatus objectUserStatus = new TSPOS_UserStatus();
            objectUserStatus.IsActive = 1;
            objectUserStatus.IsDeleted = 0;

            UserStatus_BLL UserStatusBLL = new UserStatus_BLL();
            DataTable dtList = new DataTable();
            dtList = UserStatusBLL.GetAllUserStatus(objectUserStatus);
            if (dtList.Rows.Count > 0)
            {
                cbUserStatus.DataSource = dtList;
                cbUserStatus.DisplayMember = "Description";
                cbUserStatus.ValueMember = "UserStatusID";
                cbUserStatus.SelectedIndex = -1;
            }
        }

        private void GetAllDepartments()
        {
            TSPOS_Departments objectDepartments = new TSPOS_Departments();
            objectDepartments.IsActive = 1;
            objectDepartments.IsDeleted = 0;

            Departments_BLL DepartmentsBLL = new Departments_BLL();
            DataTable dtList = new DataTable();
            dtList = DepartmentsBLL.GetAllDepartments(objectDepartments);
            if (dtList.Rows.Count > 0)
            {
                cbDepartment.DataSource = dtList;
                cbDepartment.DisplayMember = "Description";
                cbDepartment.ValueMember = "DepartmentID";
                cbDepartment.SelectedIndex = -1;
            }
        }

        private void GetAllPositions()
        {
            TSPOS_Positions objectPositions = new TSPOS_Positions();
            objectPositions.IsActive = 1;
            objectPositions.IsDeleted = 0;

            Positions_BLL PositionsBLL = new Positions_BLL();
            DataTable dtList = new DataTable();
            dtList = PositionsBLL.GetAllPositions(objectPositions);
            if (dtList.Rows.Count > 0)
            {
                cbPosition.DataSource = dtList;
                cbPosition.DisplayMember = "Description";
                cbPosition.ValueMember = "PositionID";
                cbPosition.SelectedIndex = -1;
            }
        }

        private void frmUsers_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllUsers();
            GetAllUserStatus();
            GetAllDepartments();
            GetAllPositions();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            txtUsercode.ReadOnly = true;
            txtLastname.ReadOnly = true;
            txtFirstname.ReadOnly = true;
            txtMiddlename.ReadOnly = true;
            cbUserStatus.Enabled = false;
            cbDepartment.Enabled = false;
            cbPosition.Enabled = false;
            txtAccessCode.ReadOnly = true;
            txtSwipeCode.ReadOnly = true;
            dtpBirthday.Enabled = false;
            txtAddress.ReadOnly = true;
            dtpDateHired.Enabled = false;
            txtContactNo.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            int i = dgvList.CurrentRow.Index;
            UserID = Convert.ToInt32(dgvList.Rows[i].Cells["UserID"].Value.ToString());
            txtUsercode.Text = dgvList.Rows[i].Cells["UserCode"].Value.ToString();
            txtLastname.Text = dgvList.Rows[i].Cells["LastName"].Value.ToString();
            txtFirstname.Text = dgvList.Rows[i].Cells["FirstName"].Value.ToString();
            txtMiddlename.Text = dgvList.Rows[i].Cells["MiddleName"].Value.ToString();
            cbUserStatus.SelectedValue = dgvList.Rows[i].Cells["UserStatusID"].Value.ToString();
            cbDepartment.SelectedValue = dgvList.Rows[i].Cells["DepartmentID"].Value.ToString();
            cbPosition.SelectedValue = dgvList.Rows[i].Cells["PositionID"].Value.ToString();
            txtAccessCode.Text = dgvList.Rows[i].Cells["AccessCode"].Value.ToString();
            txtSwipeCode.Text = dgvList.Rows[i].Cells["SwipeCode"].Value.ToString();
            dtpBirthday.Value = Convert.ToDateTime(dgvList.Rows[i].Cells["Birthday"].Value.ToString());
            txtAddress.Text = dgvList.Rows[i].Cells["Address"].Value.ToString();
            dtpDateHired.Value = Convert.ToDateTime(dgvList.Rows[i].Cells["DateHired"].Value.ToString());
            txtContactNo.Text = dgvList.Rows[i].Cells["ContactNumber"].Value.ToString();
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

                txtUsercode.ReadOnly = false;
                txtLastname.ReadOnly = false;
                txtFirstname.ReadOnly = false;
                txtMiddlename.ReadOnly = false;
                cbUserStatus.Enabled = true;
                cbDepartment.Enabled = true;
                cbPosition.Enabled = true;
                txtAccessCode.ReadOnly = false;
                txtSwipeCode.ReadOnly = false;
                dtpBirthday.Enabled = true;
                txtAddress.ReadOnly = false;
                dtpDateHired.Enabled = true;
                txtContactNo.ReadOnly = false;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";

                int i = dgvList.CurrentRow.Index;
                UserID = Convert.ToInt32(dgvList.Rows[i].Cells["UserID"].Value.ToString());
                txtUsercode.Text = dgvList.Rows[i].Cells["UserCode"].Value.ToString();
                txtLastname.Text = dgvList.Rows[i].Cells["LastName"].Value.ToString();
                txtFirstname.Text = dgvList.Rows[i].Cells["FirstName"].Value.ToString();
                txtMiddlename.Text = dgvList.Rows[i].Cells["MiddleName"].Value.ToString();
                cbUserStatus.SelectedValue = dgvList.Rows[i].Cells["UserStatusID"].Value.ToString();
                cbDepartment.SelectedValue = dgvList.Rows[i].Cells["DepartmentID"].Value.ToString();
                cbPosition.SelectedValue = dgvList.Rows[i].Cells["PositionID"].Value.ToString();

                systemHelper = new SystemHelper();
                txtAccessCode.Text = dgvList.Rows[i].Cells["AccessCode"].Value.ToString() == "" ? "" : systemHelper.IbalikAngSalita(dgvList.Rows[i].Cells["AccessCode"].Value.ToString());

                txtSwipeCode.Text = dgvList.Rows[i].Cells["SwipeCode"].Value.ToString();
                dtpBirthday.Value = Convert.ToDateTime(dgvList.Rows[i].Cells["Birthday"].Value.ToString());
                txtAddress.Text = dgvList.Rows[i].Cells["Address"].Value.ToString();
                dtpDateHired.Value = Convert.ToDateTime(dgvList.Rows[i].Cells["DateHired"].Value.ToString());
                txtContactNo.Text = dgvList.Rows[i].Cells["ContactNumber"].Value.ToString();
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

            txtUsercode.ReadOnly = false;
            txtLastname.ReadOnly = false;
            txtFirstname.ReadOnly = false;
            txtMiddlename.ReadOnly = false;
            cbUserStatus.Enabled = true;
            cbDepartment.Enabled = true;
            cbPosition.Enabled = true;
            txtAccessCode.ReadOnly = false;
            txtSwipeCode.ReadOnly = false;
            dtpBirthday.Enabled = true;
            txtAddress.ReadOnly = false;
            dtpDateHired.Enabled = true;
            txtContactNo.ReadOnly = false;
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            txtUsercode.Clear();
            txtLastname.Clear();
            txtFirstname.Clear();
            txtMiddlename.Clear();
            cbUserStatus.SelectedIndex = -1;
            cbDepartment.SelectedIndex = -1;
            cbPosition.SelectedIndex = -1;
            txtAccessCode.Clear();
            txtSwipeCode.Clear();
            dtpBirthday.Value = DateTime.Now;
            txtAddress.Clear();
            dtpDateHired.Value = DateTime.Now;
            txtContactNo.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
            UserID = 0;

        }

        

        private void btnSave_Click(object sender, EventArgs e)
        {
            try 
            {
                
                systemHelper = new SystemHelper();
                if (systemHelper.ObjectIsEmpty(txtUsercode)) { return; }
                if (systemHelper.ObjectIsEmpty(txtLastname)) { return; }
                if (systemHelper.ObjectIsEmpty(cbUserStatus)) { return; }
                if (systemHelper.ObjectIsEmpty(cbDepartment)) { return; }
                if (systemHelper.ObjectIsEmpty(cbPosition)) { return; }
                if (systemHelper.ObjectIsEmpty(txtAccessCode)) { return; }
                if (systemHelper.ObjectIsEmpty(dtpBirthday)) { return; }
                if (systemHelper.ObjectIsEmpty(txtAddress)) { return; }
                if (systemHelper.ObjectIsEmpty(dtpDateHired)) { return; }
                if (systemHelper.ObjectIsEmpty(txtContactNo)) { return; }

                if (txtAccessCode.Text.Trim().Length < 4)
                {
                    systemHelper.ValidationMessage("Invalid [Access Code].");
                    return;
                }

                if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    objectUsers = new TSPOS_Users();
                    objectUsers.UserID = UserID;
                    objectUsers.UserCode = txtUsercode.Text.Trim();
                    objectUsers.LastName = txtLastname.Text.Trim();
                    objectUsers.FirstName = txtFirstname.Text.Trim();
                    objectUsers.MiddleName = txtMiddlename.Text.Trim();
                    objectUsers.UserStatusID = Convert.ToInt32(cbUserStatus.SelectedValue);
                    objectUsers.DepartmentID = Convert.ToInt32(cbDepartment.SelectedValue);
                    objectUsers.PositionID = Convert.ToInt32(cbPosition.SelectedValue);
                    objectUsers.AccessCode = systemHelper.IbahinAngSalita(txtAccessCode.Text.Trim());
                    objectUsers.SwipeCode = txtSwipeCode.Text.Trim() == "" ? "" : systemHelper.IbahinAngSalita(txtSwipeCode.Text.Trim());

                    objectUsers.Birthday = dtpBirthday.Value;
                    objectUsers.Address = txtAddress.Text.Trim();
                    objectUsers.DateHired = dtpDateHired.Value;
                    objectUsers.ContactNumber = txtContactNo.Text.Trim();

                    objectUsers.Remarks = txtRemarks.Text.Trim();
                    objectUsers.IsActive = chkIsActive.Checked == true ? 1 : 0;
                    objectUsers.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                    if (btnSave.Text == "Save")
                    {
                        objectUsers.CreatedBy = SystemHelper.CurrentUserID;

                        if (CheckForDuplicateCodes(objectUsers))
                        {
                            UsersBLL = new Users_BLL();
                            UsersBLL.InsertUsers(objectUsers);
                            systemHelper.InformationMessage("Successfully Saved!");

                            RefreshField();
                            GetAllUsers();
                        }
                        else
                        {
                            systemHelper.ValidationMessage("[User/Access/Swipe Code] already assigned, Please use other combination!");
                        }

                    }
                    else
                    {
                        objectUsers.ModifiedBy = SystemHelper.CurrentUserID;
                        if (CheckForDuplicateCodes(objectUsers))
                        {
                            UsersBLL = new Users_BLL();
                            UsersBLL.UpdateUsers(objectUsers);
                            systemHelper.InformationMessage("Successfully Updated!");

                            RefreshField();
                            GetAllUsers();
                        }
                        else
                        {
                            systemHelper.ValidationMessage("[User/Access/Swipe Code] already assigned, Please use other combination!");
                        }

                    }

                    

                }
            }
            catch(Exception ex) 
            {
                throw ex;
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

        private bool CheckForDuplicateCodes(TSPOS_Users obj)
        {
            bool returnValue = true;

            Users_BLL UsersBLL = new Users_BLL();
            DataTable dtList = new DataTable();
            dtList = UsersBLL.GetUserWithDuplicateCodes(objectUsers);
            if (dtList.Rows.Count > 0)
                returnValue = false;

            return returnValue;
        }

        private void txtAccessCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Space))
            { e.Handled = false; }
            else if (e.KeyChar == Convert.ToChar(Keys.Back))
            { e.Handled = false; }
            else { e.Handled = !AllowedKeysNumber.Contains(e.KeyChar); }
        }

        private void txtUsercode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == Convert.ToChar(Keys.Space))
            { e.Handled = false; }
            else if (e.KeyChar == Convert.ToChar(Keys.Back))
            { e.Handled = false; }
            else { e.Handled = !AllowedKeys.Contains(e.KeyChar); }
        }
    }
}
