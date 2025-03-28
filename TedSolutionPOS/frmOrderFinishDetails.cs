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
    public partial class frmOrderFinishDetails : Form
    {
        public frmOrderFinishDetails()
        {
            InitializeComponent();
        }

        private void frmOrderFinishDetails_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void gelBtnDone_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }

        private void gelBtnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Close? ", "TedSolutions POS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { this.Close(); this.Dispose(); }
        }
    }
}
