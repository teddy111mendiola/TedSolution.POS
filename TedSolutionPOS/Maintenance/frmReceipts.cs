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
    public partial class frmReceipts : Form
    {
        Receipts_BLL ReceiptsBLL;
        TSPOS_Receipts objectReceipts;
        long ReceiptID = 0;

        SystemHelper systemHelper;
        DataTable _dtResult;

        readonly string AllowedKeys = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-+<.>/?";
        readonly string AllowedKeysNumber = "0123456789";

        public frmReceipts()
        {
            InitializeComponent();
        }
        private void RefreshField()
        {
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = true;

            txtCode.ReadOnly = true;
            cbReceiptFontType.Enabled = false;
            txtReceiptHeaderDetails.ReadOnly = true;
            cbReceiptHeaderFontSize.Enabled = false;
            txtReceiptFooterDetails.ReadOnly = true;
            cbReceiptFooterFontSize.Enabled = false;
            txtReceiptLogo.ReadOnly = false;
            btnReceiptLogo.Enabled = false;
            cbReceiptBodyFontSize.Enabled = false;
            cbReceiptType.Enabled = false;
            cbPromo.Enabled = false;
            cbAdvertisement.Enabled = false;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            txtCode.Clear();
            cbReceiptFontType.SelectedIndex = -1;
            txtReceiptHeaderDetails.Clear();
            cbReceiptHeaderFontSize.SelectedIndex = -1;
            txtReceiptFooterDetails.Clear();
            cbReceiptFooterFontSize.SelectedIndex = -1;
            txtReceiptLogo.Clear();
            cbReceiptBodyFontSize.SelectedIndex = -1;
            cbReceiptType.SelectedIndex = -1;
            cbPromo.SelectedIndex = -1;
            cbAdvertisement.SelectedIndex = -1;
            txtRemarks.Clear();
            chkIsActive.Checked = false;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
        }

        private void GetAllReceipts()
        {
            objectReceipts = new TSPOS_Receipts();
            objectReceipts.IsActive = 1;
            objectReceipts.IsDeleted = 0;
            ReceiptsBLL = new Receipts_BLL();
            dgvList.DataSource = null;
            dgvList.DataSource = ReceiptsBLL.GetAllReceipts(objectReceipts);
            if (dgvList.Rows.Count > 0)
                dgvList.Columns[0].Visible = false;
        }

        private void GetAllReceiptTypes()
        {
            TSPOS_ReceiptTypes objectReceiptTypes = new TSPOS_ReceiptTypes();
            objectReceiptTypes.IsActive = 1;
            objectReceiptTypes.IsDeleted = 0;

            ReceiptTypes_BLL ReceiptTypesBLL = new ReceiptTypes_BLL();
            DataTable dtList = new DataTable();
            dtList = ReceiptTypesBLL.GetAllReceiptTypes(objectReceiptTypes);
            if (dtList.Rows.Count > 0)
            {
                cbReceiptType.DataSource = dtList;
                cbReceiptType.DisplayMember = "Description";
                cbReceiptType.ValueMember = "ReceiptTypeID";
                cbReceiptType.SelectedIndex = -1;
            }
        }

        private void GetAllPromos()
        {
            TSPOS_Promos objectPromos = new TSPOS_Promos();
            objectPromos.IsActive = 1;
            objectPromos.IsDeleted = 0;

            Promos_BLL PromosBLL = new Promos_BLL();
            DataTable dtList = new DataTable();
            dtList = PromosBLL.GetAllPromos(objectPromos);
            if (dtList.Rows.Count > 0)
            {
                cbPromo.DataSource = dtList;
                cbPromo.DisplayMember = "Description";
                cbPromo.ValueMember = "PromoID";
                cbPromo.SelectedIndex = -1;
            }
        }

        private void GetAllAdvertisements()
        {
            TSPOS_Advertisements objectAdvertisements = new TSPOS_Advertisements();
            objectAdvertisements.IsActive = 1;
            objectAdvertisements.IsDeleted = 0;

            Advertisements_BLL AdvertisementsBLL = new Advertisements_BLL();
            DataTable dtList = new DataTable();
            dtList = AdvertisementsBLL.GetAllAdvertisements(objectAdvertisements);
            if (dtList.Rows.Count > 0)
            {
                cbPromo.DataSource = dtList;
                cbPromo.DisplayMember = "Description";
                cbPromo.ValueMember = "AdvertisementID";
                cbPromo.SelectedIndex = -1;
            }
        }

        private void frmReceipts_Load(object sender, EventArgs e)
        {
            RefreshField();
            GetAllReceipts();
            GetAllReceiptTypes();
            GetAllPromos();
            GetAllAdvertisements();
        }

        private void dgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCode.ReadOnly = true;
            cbReceiptFontType.Enabled = false;
            txtReceiptHeaderDetails.ReadOnly = true;
            cbReceiptHeaderFontSize.Enabled = false;
            txtReceiptFooterDetails.ReadOnly = true;
            cbReceiptFooterFontSize.Enabled = false;
            txtReceiptLogo.ReadOnly = false;
            btnReceiptLogo.Enabled = false;
            cbReceiptBodyFontSize.Enabled = false;
            cbReceiptType.Enabled = false;
            cbPromo.Enabled = false;
            cbAdvertisement.Enabled = false;
            txtRemarks.ReadOnly = true;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;

            int i = dgvList.CurrentRow.Index;
            ReceiptID = Convert.ToInt32(dgvList.Rows[i].Cells["ReceiptID"].Value.ToString());
            txtCode.Text = dgvList.Rows[i].Cells["ReceiptCode"].Value.ToString();
            txtReceiptLogo.Text = dgvList.Rows[i].Cells["ReceiptLogo"].Value.ToString();
            cbReceiptFontType.Text = dgvList.Rows[i].Cells["ReceiptFontType"].Value.ToString();
            txtReceiptHeaderDetails.Text = dgvList.Rows[i].Cells["ReceiptHeader"].Value.ToString();
            cbReceiptHeaderFontSize.Text = dgvList.Rows[i].Cells["ReceiptHeaderFontSize"].Value.ToString();
            cbReceiptBodyFontSize.Text = dgvList.Rows[i].Cells["ReceiptBodyFontSize"].Value.ToString();
            txtReceiptFooterDetails.Text = dgvList.Rows[i].Cells["ReceiptFooter"].Value.ToString();
            cbReceiptFooterFontSize.Text = dgvList.Rows[i].Cells["ReceiptFooterFontSize"].Value.ToString();
            cbReceiptType.SelectedValue = dgvList.Rows[i].Cells["ReceiptTypeID"].Value.ToString();
            cbPromo.SelectedValue = dgvList.Rows[i].Cells["PromoID"].Value.ToString();
            cbAdvertisement.SelectedValue = dgvList.Rows[i].Cells["AdvertisementID"].Value.ToString();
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
                cbReceiptFontType.Enabled = true;
                txtReceiptHeaderDetails.ReadOnly = false;
                cbReceiptHeaderFontSize.Enabled = true;
                txtReceiptFooterDetails.ReadOnly = false;
                cbReceiptFooterFontSize.Enabled = true;
                txtReceiptLogo.ReadOnly = false;
                btnReceiptLogo.Enabled = true;
                cbReceiptBodyFontSize.Enabled = true;
                cbReceiptType.Enabled = true;
                cbPromo.Enabled = true;
                cbAdvertisement.Enabled = true;
                txtRemarks.ReadOnly = false;
                chkIsActive.Enabled = true;
                chkIsDeleted.Enabled = true;

                btnSave.Text = "Update";

                //getAllMenuCategories();

                int i = dgvList.CurrentRow.Index;
                ReceiptID = Convert.ToInt32(dgvList.Rows[i].Cells["ReceiptID"].Value.ToString());
                txtCode.Text = dgvList.Rows[i].Cells["ReceiptCode"].Value.ToString();
                txtReceiptLogo.Text = dgvList.Rows[i].Cells["ReceiptLogo"].Value.ToString();
                cbReceiptFontType.Text = dgvList.Rows[i].Cells["ReceiptFontType"].Value.ToString();
                txtReceiptHeaderDetails.Text = dgvList.Rows[i].Cells["ReceiptHeader"].Value.ToString();
                cbReceiptHeaderFontSize.Text = dgvList.Rows[i].Cells["ReceiptHeaderFontSize"].Value.ToString();
                cbReceiptBodyFontSize.Text = dgvList.Rows[i].Cells["ReceiptBodyFontSize"].Value.ToString();
                txtReceiptFooterDetails.Text = dgvList.Rows[i].Cells["ReceiptFooter"].Value.ToString();
                cbReceiptFooterFontSize.Text = dgvList.Rows[i].Cells["ReceiptFooterFontSize"].Value.ToString();
                cbReceiptType.SelectedValue = dgvList.Rows[i].Cells["ReceiptTypeID"].Value.ToString();
                cbPromo.SelectedValue = dgvList.Rows[i].Cells["PromoID"].Value.ToString();
                cbAdvertisement.SelectedValue = dgvList.Rows[i].Cells["AdvertisementID"].Value.ToString();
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
            cbReceiptFontType.Enabled = true;
            txtReceiptHeaderDetails.ReadOnly = false;
            cbReceiptHeaderFontSize.Enabled = true;
            txtReceiptFooterDetails.ReadOnly = false;
            cbReceiptFooterFontSize.Enabled = true;
            txtReceiptLogo.ReadOnly = false;
            btnReceiptLogo.Enabled = true;
            cbReceiptBodyFontSize.Enabled = true;
            cbReceiptType.Enabled = true;
            cbPromo.Enabled = true;
            cbAdvertisement.Enabled = true;
            txtRemarks.ReadOnly = false;
            chkIsActive.Enabled = false;
            chkIsDeleted.Enabled = false;



            txtCode.Clear();
            cbReceiptFontType.SelectedIndex = -1;
            txtReceiptHeaderDetails.Clear();
            cbReceiptHeaderFontSize.SelectedIndex = -1;
            txtReceiptFooterDetails.Clear();
            cbReceiptFooterFontSize.SelectedIndex = -1;
            txtReceiptLogo.Clear();
            cbReceiptBodyFontSize.SelectedIndex = -1;
            cbReceiptType.SelectedIndex = -1;
            cbPromo.SelectedIndex = -1;
            cbAdvertisement.SelectedIndex = -1;
            txtRemarks.Clear();

            chkIsActive.Checked = true;
            chkIsDeleted.Checked = false;

            btnSave.Text = "Save";
            ReceiptID = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            systemHelper = new SystemHelper();
            
            if (systemHelper.ObjectIsEmpty(txtCode)) { return; }
            if (systemHelper.ObjectIsEmpty(cbReceiptFontType)) { return; }
            if (systemHelper.ObjectIsEmpty(txtReceiptHeaderDetails)) { return; }
            if (systemHelper.ObjectIsEmpty(cbReceiptHeaderFontSize)) { return; }
            if (systemHelper.ObjectIsEmpty(txtReceiptFooterDetails)) { return; }
            if (systemHelper.ObjectIsEmpty(cbReceiptFooterFontSize)) { return; }
            if (systemHelper.ObjectIsEmpty(txtReceiptLogo)) { return; }
            if (systemHelper.ObjectIsEmpty(cbReceiptBodyFontSize)) { return; }

            if (systemHelper.ObjectIsEmpty(cbReceiptType)) { return; }
            //if (systemHelper.ObjectIsEmpty(cbPromo)) { return; }
            //if (systemHelper.ObjectIsEmpty(cboAdvertisement)) { return; }
            if (systemHelper.ObjectIsEmpty(txtRemarks)) { return; }


            if (MessageBox.Show("Are you sure you want to " + btnSave.Text + " this record? ", "TedSolutions POS - Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objectReceipts = new TSPOS_Receipts();

                objectReceipts.ReceiptID = ReceiptID;
                objectReceipts.ReceiptCode = txtCode.Text.Trim();
                objectReceipts.ReceiptLogo = txtReceiptLogo.Text.Trim();
                objectReceipts.ReceiptFontType = cbReceiptFontType.Text.Trim();
                objectReceipts.ReceiptHeader = txtReceiptHeaderDetails.Text.Trim();
                objectReceipts.ReceiptHeaderFontSize = cbReceiptHeaderFontSize.Text.Trim();
                objectReceipts.ReceiptBodyFontSize = cbReceiptBodyFontSize.Text.Trim();
                objectReceipts.ReceiptFooter =  txtReceiptFooterDetails.Text.Trim();
                objectReceipts.ReceiptFooterFontSize = cbReceiptFooterFontSize.Text.Trim();
                objectReceipts.ReceiptTypeID  = Convert.ToInt32(cbReceiptType.SelectedValue);
                objectReceipts.PromoID  = Convert.ToInt32(cbPromo.SelectedValue);
                objectReceipts.AdvertisementID = Convert.ToInt32(cbAdvertisement.SelectedValue);
                objectReceipts.Remarks = txtRemarks.Text.Trim();
                objectReceipts.IsActive = chkIsActive.Checked == true ? 1 : 0;
                objectReceipts.IsDeleted = chkIsDeleted.Checked == true ? 1 : 0;
                if (btnSave.Text == "Save")
                {
                    objectReceipts.CreatedBy = SystemHelper.CurrentUserID;

                    ReceiptsBLL = new Receipts_BLL();
                    ReceiptsBLL.InsertReceipts(objectReceipts);
                    systemHelper.InformationMessage("Successfully Saved!");

                }
                else
                {
                    objectReceipts.ModifiedBy = SystemHelper.CurrentUserID;

                    ReceiptsBLL = new Receipts_BLL();
                    ReceiptsBLL.UpdateReceipts(objectReceipts);
                    systemHelper.InformationMessage("Successfully Updated!");

                }

                RefreshField();
                GetAllReceipts();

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

        private void btnReceiptLogo_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog
            {
                InitialDirectory = @"D:\",
                Title = "Browse Image Files",

                CheckFileExists = true,
                CheckPathExists = true,

                DefaultExt = "txt",
                Filter = "Images (*.BMP;*.JPG;*.GIF,*.PNG,*.TIFF)|*.BMP;*.JPG;*.GIF;*.PNG;*.TIFF|All files (*.*)|*.*",
                FilterIndex = 2,
                RestoreDirectory = true,

                ReadOnlyChecked = true,
                ShowReadOnly = true
            };

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtReceiptLogo.Text = openFileDialog1.FileName;
            }  
        }
      
    }
}
