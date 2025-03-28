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
    public partial class frmCustomers : Form
    {
        Customers_BLL CustomersBLL;
        TSPOS_Customers objectCustomers;
        long CustomerID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?|";
        readonly string AllowedKeysNumber = "0123456789";

        public frmCustomers()
        {
            InitializeComponent();
        }

        private void RefreshField()
        {
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = true;

            txtCode.ReadOnly = true;
            txtLastname.ReadOnly = true;
            txtFirstname.ReadOnly = true;
            txtMiddlename.ReadOnly = true;
            cboCustomerType.Enabled = false;
            txtAddress.ReadOnly = true;
            dtpBirthday.Enabled = false;
            txtContactNo.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            txtCode.Clear();
            txtLastname.Clear();
            txtFirstname.Clear();
            txtMiddlename.Clear();
            cboCustomerType.SelectedIndex = -1;
            txtAddress.Clear();
            dtpBirthday.Value = DateTime.Now;
            txtContactNo.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
        }

        private void GetAllCustomers()
        {
            objectCustomers = new TSPOS_Customers();
            objectCustomers.IsActive = 1;
            objectCustomers.IsDeleted = 0;

            CustomersBLL = new Customers_BLL();
            DataTable dtList = new DataTable();
            dtList = CustomersBLL.GetAllCustomers(objectCustomers);
            if (dtList.Rows.Count > 0)
            {
                dgvList.DataSource = null;
                dgvList.DataSource = dtList;
                dgvList.Columns[0].Visible = false;
            }
        }

        private void GetAllCustomerTypes()
        {
            TSPOS_CustomerTypes objectCustomerTypes = new TSPOS_CustomerTypes();
            objectCustomerTypes.IsActive = 1;
            objectCustomerTypes.IsDeleted = 0;

            CustomerTypes_BLL CustomerTypesBLL = new CustomerTypes_BLL();
            DataTable dtList = new DataTable();
            dtList = CustomerTypesBLL.GetAllCustomerTypes(objectCustomerTypes);
            if (dtList.Rows.Count > 0)
            {
                cboCustomerType.DataSource = dtList;
                cboCustomerType.DisplayMember = "Description";
                cboCustomerType.ValueMember = "CustomerTypeID";
                cboCustomerType.SelectedIndex = -1;
            }
        }

        private void frmCustomers_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllCustomers();
            GetAllCustomerTypes();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCode.ReadOnly = true;
            txtLastname.ReadOnly = true;
            txtFirstname.ReadOnly = true;
            txtMiddlename.ReadOnly = true;
            cboCustomerType.Enabled = false;
            txtAddress.ReadOnly = true;
            dtpBirthday.Enabled = false;
            txtContactNo.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;


            int i = dgvList.CurrentRow.Index;
            CustomerID = Convert.ToInt32(dgvList.Rows[i].Cells["CustomerID"].Value.ToString());
            txtCode.Text = dgvList.Rows[i].Cells["CustomerCode"].Value.ToString();
            txtLastname.Text = dgvList.Rows[i].Cells["LastName"].Value.ToString();
            txtFirstname.Text = dgvList.Rows[i].Cells["FirstName"].Value.ToString();
            txtMiddlename.Text = dgvList.Rows[i].Cells["MiddleName"].Value.ToString();
            cboCustomerType.SelectedValue = dgvList.Rows[i].Cells["CustomerTypeID"].Value.ToString();
            txtAddress.Text = dgvList.Rows[i].Cells["Address"].Value.ToString();
            dtpBirthday.Value = Convert.ToDateTime(dgvList.Rows[i].Cells["Birthday"].Value.ToString());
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

                txtCode.ReadOnly = false;
                txtLastname.ReadOnly = false;
                txtFirstname.ReadOnly = false;
                txtMiddlename.ReadOnly = false;
                cboCustomerType.Enabled = true;
                txtAddress.ReadOnly = false;
                dtpBirthday.Enabled = true;
                txtContactNo.ReadOnly = false;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";

                int i = dgvList.CurrentRow.Index;
                CustomerID = Convert.ToInt32(dgvList.Rows[i].Cells["CustomerID"].Value.ToString());
                txtCode.Text = dgvList.Rows[i].Cells["CustomerCode"].Value.ToString();
                txtLastname.Text = dgvList.Rows[i].Cells["LastName"].Value.ToString();
                txtFirstname.Text = dgvList.Rows[i].Cells["FirstName"].Value.ToString();
                txtMiddlename.Text = dgvList.Rows[i].Cells["MiddleName"].Value.ToString();
                cboCustomerType.SelectedValue = dgvList.Rows[i].Cells["CustomerTypeID"].Value.ToString();
                txtAddress.Text = dgvList.Rows[i].Cells["Address"].Value.ToString();
                dtpBirthday.Value = Convert.ToDateTime(dgvList.Rows[i].Cells["Birthday"].Value.ToString());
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

            txtCode.ReadOnly = false;
            txtLastname.ReadOnly = false;
            txtFirstname.ReadOnly = false;
            txtMiddlename.ReadOnly = false;
            cboCustomerType.Enabled = true;
            txtAddress.ReadOnly = false;
            dtpBirthday.Enabled = true;
            txtContactNo.ReadOnly = false;
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            txtCode.Clear();
            txtLastname.Clear();
            txtFirstname.Clear();
            txtMiddlename.Clear();
            cboCustomerType.SelectedIndex = -1;
            txtAddress.Clear();
            dtpBirthday.Value = DateTime.Now;
            txtContactNo.Clear();
            txtRemarks.Clear();
            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
            CustomerID = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            if (systemHelper.ObjectIsEmpty(txtCode)) { return; }
            if (systemHelper.ObjectIsEmpty(txtLastname)) { return; }
            if (systemHelper.ObjectIsEmpty(cboCustomerType)) { return; }
            if (systemHelper.ObjectIsEmpty(dtpBirthday)) { return; }
            if (systemHelper.ObjectIsEmpty(txtAddress)) { return; }
            if (systemHelper.ObjectIsEmpty(txtContactNo)) { return; }

            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectCustomers = new TSPOS_Customers();
                objectCustomers.CustomerID = CustomerID;
                objectCustomers.CustomerCode = txtCode.Text.Trim();
                objectCustomers.LastName = txtLastname.Text.Trim();
                objectCustomers.FirstName = txtFirstname.Text.Trim();
                objectCustomers.MiddleName = txtMiddlename.Text.Trim();
                objectCustomers.CustomerTypeID = Convert.ToInt32(cboCustomerType.SelectedValue);
                objectCustomers.Address = txtAddress.Text.Trim();
                objectCustomers.Birthday = dtpBirthday.Value;
                objectCustomers.ContactNumber = txtContactNo.Text.Trim();
                objectCustomers.Remarks = txtRemarks.Text.Trim();
                objectCustomers.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectCustomers.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;

                if (btnSave.Text == "Save")
                {
                    objectCustomers.CreatedBy = SystemHelper.CurrentUserID;

                    CustomersBLL = new Customers_BLL();
                    CustomersBLL.InsertCustomers(objectCustomers);
                    systemHelper.InformationMessage("Successfully Saved!");


                }
                else
                {
                    objectCustomers.ModifiedBy = SystemHelper.CurrentUserID;

                    CustomersBLL = new Customers_BLL();
                    CustomersBLL.UpdateCustomers(objectCustomers);
                    systemHelper.InformationMessage("Successfully Updated!");
                }

                RefreshField();
                GetAllCustomers();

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
