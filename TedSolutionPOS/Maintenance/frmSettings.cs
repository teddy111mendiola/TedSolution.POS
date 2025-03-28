using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TedSolutionPOS
{
    public partial class frmSettings : Form
    {
        public frmSettings()
        {
            InitializeComponent();
        }

        private void tsbtnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Exit this application? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Close(); this.Dispose(); }
        }

        private void frmSettings_Load(object sender, EventArgs e)
        {

        }

        private void FormClose(string formName)
        {
            Form[] forms = Application.OpenForms.Cast<Form>().ToArray();
            foreach (Form thisForm in forms)
            {
                if (thisForm.Name == "frmSettings" || thisForm.Name == "frmMain" || thisForm.Name == formName) { }
                else { thisForm.Close(); }
            }
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void userRolesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void tableSetsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void menuCategoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void menuItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void menuNotesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void customersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void departmentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDepartments frm = new frmDepartments();
            FormClose("frmDepartments");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void positionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPositions frm = new frmPositions();
            FormClose("frmPositions");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void tableSetTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void advertisementsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdvertisements frm = new frmAdvertisements();
            FormClose("frmAdvertisements");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void cashDenominationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void discountsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void promosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPromos frm = new frmPromos();
            FormClose("frmPromos");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void serviceChargesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void taxesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void taxTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void receiptsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void storeSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void storeStationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStoreStations frm = new frmStoreStations();
            FormClose("frmStoreStations");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void tableSetTypeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmTableSetTypes frm = new frmTableSetTypes();
            FormClose("frmTableSetTypes");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void menuCategoriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMenuCategories frm = new frmMenuCategories();
            FormClose("frmMenuCategories");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void menuItemsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmMenuItems frm = new frmMenuItems();
            FormClose("frmMenuItems");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void menuNotesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmMenuNotes frm = new frmMenuNotes();
            FormClose("frmMenuNotes");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void taxesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmTaxes frm = new frmTaxes();
            FormClose("frmTaxes");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void taxTypeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmTaxType frm = new frmTaxType();
            FormClose("frmTaxType");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void storeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStore frm = new frmStore();
            FormClose("frmStore");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void receiptsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmReceipts frm = new frmReceipts();
            FormClose("frmReceipts");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void receiptTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReceiptTypes frm = new frmReceiptTypes();
            FormClose("frmReceiptTypes");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void userRolesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmUserRoles frm = new frmUserRoles();
            FormClose("frmUserRoles");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void usersToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmUsers frm = new frmUsers();
            FormClose("frmUsers");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void terminalsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTerminals frm = new frmTerminals();
            FormClose("frmTerminals");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void storeTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStoreTypes frm = new frmStoreTypes();
            FormClose("frmStoreTypes");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void serviceChargesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmServiceCharges frm = new frmServiceCharges();
            FormClose("frmServiceCharges");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void serviceChargeTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmServiceChargeTypes frm = new frmServiceChargeTypes();
            FormClose("frmServiceChargeTypes");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void paymentTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPaymentTypes frm = new frmPaymentTypes();
            FormClose("frmPaymentTypes");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void discountsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmDiscounts frm = new frmDiscounts();
            FormClose("frmDiscounts");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void discountTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDiscountTypes frm = new frmDiscountTypes();
            FormClose("frmDiscountTypes");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void customersToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmCustomers frm = new frmCustomers();
            FormClose("frmCustomers");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void customerTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCustomerTypes frm = new frmCustomerTypes();
            FormClose("frmCustomerTypes");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void cashDenominationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCashDenominations frm = new frmCashDenominations();
            FormClose("frmCashDenominations");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void cashDenominationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCashDenominationTypes frm = new frmCashDenominationTypes();
            FormClose("frmCashDenominationTypes");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }

        private void tableSetsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmTableSets frm = new frmTableSets();
            FormClose("frmTableSets");
            frm.TopLevel = false;
            PanelFormHolder.Controls.Add(frm);
            if (frm.Visible == false)
            {
                frm.Show();
            }
            else
            {
                frm.WindowState = FormWindowState.Maximized;
                frm.BringToFront();
            }
        }
    }
}
