namespace TedSolutionPOS
{
    partial class frmReceipts
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReceipts));
            this.label3 = new System.Windows.Forms.Label();
            this.tsButtons = new System.Windows.Forms.ToolStrip();
            this.btnNew = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.btnCancel = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.btnClose = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.cbAdvertisement = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cbPromo = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cbReceiptType = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtReceiptFooterDetails = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtReceiptHeaderDetails = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnReceiptLogo = new System.Windows.Forms.Button();
            this.txtReceiptLogo = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.chkIsDeleted = new System.Windows.Forms.CheckBox();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.chkIsActive = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvList = new System.Windows.Forms.DataGridView();
            this.cbReceiptFontType = new System.Windows.Forms.ComboBox();
            this.cbReceiptHeaderFontSize = new System.Windows.Forms.ComboBox();
            this.cbReceiptFooterFontSize = new System.Windows.Forms.ComboBox();
            this.cbReceiptBodyFontSize = new System.Windows.Forms.ComboBox();
            this.tsButtons.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvList)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Dock = System.Windows.Forms.DockStyle.Top;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(784, 40);
            this.label3.TabIndex = 38;
            this.label3.Text = "Receipt";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tsButtons
            // 
            this.tsButtons.BackColor = System.Drawing.Color.Gainsboro;
            this.tsButtons.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsButtons.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.tsButtons.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnNew,
            this.toolStripSeparator1,
            this.btnSave,
            this.toolStripSeparator3,
            this.btnCancel,
            this.toolStripSeparator2,
            this.btnClose,
            this.toolStripSeparator4});
            this.tsButtons.Location = new System.Drawing.Point(0, 40);
            this.tsButtons.Name = "tsButtons";
            this.tsButtons.Size = new System.Drawing.Size(784, 31);
            this.tsButtons.TabIndex = 39;
            this.tsButtons.Text = "toolStrip1";
            // 
            // btnNew
            // 
            this.btnNew.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNew.ForeColor = System.Drawing.Color.Black;
            this.btnNew.Image = ((System.Drawing.Image)(resources.GetObject("btnNew.Image")));
            this.btnNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(59, 28);
            this.btnNew.Text = "&New";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 31);
            // 
            // btnSave
            // 
            this.btnSave.Enabled = false;
            this.btnSave.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(64, 28);
            this.btnSave.Text = "&Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 31);
            // 
            // btnCancel
            // 
            this.btnCancel.Enabled = false;
            this.btnCancel.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.Image = ((System.Drawing.Image)(resources.GetObject("btnCancel.Image")));
            this.btnCancel.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(74, 28);
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 31);
            // 
            // btnClose
            // 
            this.btnClose.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(67, 28);
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 31);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.cbReceiptBodyFontSize);
            this.panel3.Controls.Add(this.cbReceiptFooterFontSize);
            this.panel3.Controls.Add(this.cbReceiptHeaderFontSize);
            this.panel3.Controls.Add(this.cbReceiptFontType);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.label12);
            this.panel3.Controls.Add(this.cbAdvertisement);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.cbPromo);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.cbReceiptType);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.txtReceiptFooterDetails);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.txtReceiptHeaderDetails);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.btnReceiptLogo);
            this.panel3.Controls.Add(this.txtReceiptLogo);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.txtRemarks);
            this.panel3.Controls.Add(this.label16);
            this.panel3.Controls.Add(this.chkIsDeleted);
            this.panel3.Controls.Add(this.txtCode);
            this.panel3.Controls.Add(this.chkIsActive);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 71);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(784, 288);
            this.panel3.TabIndex = 40;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(410, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 13);
            this.label1.TabIndex = 77;
            this.label1.Text = "Body Font Size :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(414, 123);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(99, 13);
            this.label12.TabIndex = 76;
            this.label12.Text = "Advertisement :";
            // 
            // cbAdvertisement
            // 
            this.cbAdvertisement.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAdvertisement.Enabled = false;
            this.cbAdvertisement.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbAdvertisement.FormattingEnabled = true;
            this.cbAdvertisement.Location = new System.Drawing.Point(513, 121);
            this.cbAdvertisement.Name = "cbAdvertisement";
            this.cbAdvertisement.Size = new System.Drawing.Size(248, 21);
            this.cbAdvertisement.TabIndex = 11;
            this.cbAdvertisement.Tag = "Advertisement";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(458, 96);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(53, 13);
            this.label11.TabIndex = 74;
            this.label11.Text = "Promo :";
            // 
            // cbPromo
            // 
            this.cbPromo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPromo.Enabled = false;
            this.cbPromo.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbPromo.FormattingEnabled = true;
            this.cbPromo.Location = new System.Drawing.Point(513, 94);
            this.cbPromo.Name = "cbPromo";
            this.cbPromo.Size = new System.Drawing.Size(248, 21);
            this.cbPromo.TabIndex = 10;
            this.cbPromo.Tag = "Promo";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(421, 69);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(90, 13);
            this.label10.TabIndex = 72;
            this.label10.Text = "Receipt Type :";
            // 
            // cbReceiptType
            // 
            this.cbReceiptType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbReceiptType.Enabled = false;
            this.cbReceiptType.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbReceiptType.FormattingEnabled = true;
            this.cbReceiptType.Items.AddRange(new object[] {
            "Admin",
            "User"});
            this.cbReceiptType.Location = new System.Drawing.Point(513, 67);
            this.cbReceiptType.Name = "cbReceiptType";
            this.cbReceiptType.Size = new System.Drawing.Size(248, 21);
            this.cbReceiptType.TabIndex = 9;
            this.cbReceiptType.Tag = "Receipt Type";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(36, 257);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(108, 13);
            this.label9.TabIndex = 68;
            this.label9.Text = "Footer Font Size :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(31, 148);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(113, 13);
            this.label8.TabIndex = 65;
            this.label8.Text = "Header Font Size :";
            // 
            // txtReceiptFooterDetails
            // 
            this.txtReceiptFooterDetails.BackColor = System.Drawing.Color.LightYellow;
            this.txtReceiptFooterDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReceiptFooterDetails.Location = new System.Drawing.Point(145, 172);
            this.txtReceiptFooterDetails.MaxLength = 100;
            this.txtReceiptFooterDetails.Multiline = true;
            this.txtReceiptFooterDetails.Name = "txtReceiptFooterDetails";
            this.txtReceiptFooterDetails.Size = new System.Drawing.Size(248, 77);
            this.txtReceiptFooterDetails.TabIndex = 5;
            this.txtReceiptFooterDetails.Tag = "Receipt Footer Details";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(4, 176);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(141, 13);
            this.label6.TabIndex = 63;
            this.label6.Text = "Receipt Footer Details :";
            // 
            // txtReceiptHeaderDetails
            // 
            this.txtReceiptHeaderDetails.BackColor = System.Drawing.Color.LightYellow;
            this.txtReceiptHeaderDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReceiptHeaderDetails.Location = new System.Drawing.Point(145, 63);
            this.txtReceiptHeaderDetails.MaxLength = 500;
            this.txtReceiptHeaderDetails.Multiline = true;
            this.txtReceiptHeaderDetails.Name = "txtReceiptHeaderDetails";
            this.txtReceiptHeaderDetails.Size = new System.Drawing.Size(248, 77);
            this.txtReceiptHeaderDetails.TabIndex = 3;
            this.txtReceiptHeaderDetails.Tag = "Receipt Header Details";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(1, 67);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(146, 13);
            this.label5.TabIndex = 61;
            this.label5.Text = "Receipt Header Details :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(27, 41);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(118, 13);
            this.label4.TabIndex = 58;
            this.label4.Text = "Receipt Font Type :";
            // 
            // btnReceiptLogo
            // 
            this.btnReceiptLogo.Location = new System.Drawing.Point(726, 13);
            this.btnReceiptLogo.Name = "btnReceiptLogo";
            this.btnReceiptLogo.Size = new System.Drawing.Size(35, 23);
            this.btnReceiptLogo.TabIndex = 57;
            this.btnReceiptLogo.Text = "...";
            this.btnReceiptLogo.UseVisualStyleBackColor = true;
            this.btnReceiptLogo.Click += new System.EventHandler(this.btnReceiptLogo_Click);
            // 
            // txtReceiptLogo
            // 
            this.txtReceiptLogo.BackColor = System.Drawing.Color.LightYellow;
            this.txtReceiptLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReceiptLogo.Location = new System.Drawing.Point(513, 16);
            this.txtReceiptLogo.MaxLength = 500;
            this.txtReceiptLogo.Name = "txtReceiptLogo";
            this.txtReceiptLogo.Size = new System.Drawing.Size(210, 20);
            this.txtReceiptLogo.TabIndex = 7;
            this.txtReceiptLogo.Tag = "Receipt Logo";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(422, 14);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 13);
            this.label7.TabIndex = 55;
            this.label7.Text = "Receipt Logo :";
            // 
            // txtRemarks
            // 
            this.txtRemarks.BackColor = System.Drawing.Color.LightYellow;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRemarks.Location = new System.Drawing.Point(513, 148);
            this.txtRemarks.MaxLength = 500;
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(248, 66);
            this.txtRemarks.TabIndex = 12;
            this.txtRemarks.Tag = "Remarks";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.Black;
            this.label16.Location = new System.Drawing.Point(446, 149);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(67, 13);
            this.label16.TabIndex = 53;
            this.label16.Text = "Remarks :";
            // 
            // chkIsDeleted
            // 
            this.chkIsDeleted.AutoSize = true;
            this.chkIsDeleted.Checked = true;
            this.chkIsDeleted.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsDeleted.Enabled = false;
            this.chkIsDeleted.Location = new System.Drawing.Point(684, 220);
            this.chkIsDeleted.Name = "chkIsDeleted";
            this.chkIsDeleted.Size = new System.Drawing.Size(77, 17);
            this.chkIsDeleted.TabIndex = 38;
            this.chkIsDeleted.Text = "Is_Deleted";
            this.chkIsDeleted.UseVisualStyleBackColor = true;
            // 
            // txtCode
            // 
            this.txtCode.BackColor = System.Drawing.Color.LightYellow;
            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCode.Location = new System.Drawing.Point(145, 14);
            this.txtCode.MaxLength = 50;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(248, 20);
            this.txtCode.TabIndex = 1;
            this.txtCode.Tag = "Receipt Type Code";
            // 
            // chkIsActive
            // 
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.Checked = true;
            this.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsActive.Enabled = false;
            this.chkIsActive.Location = new System.Drawing.Point(513, 220);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(70, 17);
            this.chkIsActive.TabIndex = 24;
            this.chkIsActive.Text = "Is_Active";
            this.chkIsActive.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(22, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Receipt Type Code :";
            // 
            // dgvList
            // 
            this.dgvList.AllowUserToAddRows = false;
            this.dgvList.BackgroundColor = System.Drawing.Color.Silver;
            this.dgvList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvList.Location = new System.Drawing.Point(0, 359);
            this.dgvList.Name = "dgvList";
            this.dgvList.ReadOnly = true;
            this.dgvList.RowHeadersVisible = false;
            this.dgvList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvList.Size = new System.Drawing.Size(784, 225);
            this.dgvList.TabIndex = 41;
            this.dgvList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvList_CellClick);
            this.dgvList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvList_CellDoubleClick);
            // 
            // cbReceiptFontType
            // 
            this.cbReceiptFontType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbReceiptFontType.Enabled = false;
            this.cbReceiptFontType.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbReceiptFontType.FormattingEnabled = true;
            this.cbReceiptFontType.Items.AddRange(new object[] {
            "Arial",
            "Calibri",
            "Courier New",
            "Consolas",
            "Verdana"});
            this.cbReceiptFontType.Location = new System.Drawing.Point(145, 36);
            this.cbReceiptFontType.Name = "cbReceiptFontType";
            this.cbReceiptFontType.Size = new System.Drawing.Size(248, 21);
            this.cbReceiptFontType.TabIndex = 2;
            this.cbReceiptFontType.Tag = "Receipt Font Type";
            // 
            // cbReceiptHeaderFontSize
            // 
            this.cbReceiptHeaderFontSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbReceiptHeaderFontSize.Enabled = false;
            this.cbReceiptHeaderFontSize.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbReceiptHeaderFontSize.FormattingEnabled = true;
            this.cbReceiptHeaderFontSize.Items.AddRange(new object[] {
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.cbReceiptHeaderFontSize.Location = new System.Drawing.Point(145, 145);
            this.cbReceiptHeaderFontSize.Name = "cbReceiptHeaderFontSize";
            this.cbReceiptHeaderFontSize.Size = new System.Drawing.Size(248, 21);
            this.cbReceiptHeaderFontSize.TabIndex = 4;
            this.cbReceiptHeaderFontSize.Tag = "Header Font Size";
            // 
            // cbReceiptFooterFontSize
            // 
            this.cbReceiptFooterFontSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbReceiptFooterFontSize.Enabled = false;
            this.cbReceiptFooterFontSize.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbReceiptFooterFontSize.FormattingEnabled = true;
            this.cbReceiptFooterFontSize.Items.AddRange(new object[] {
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.cbReceiptFooterFontSize.Location = new System.Drawing.Point(145, 254);
            this.cbReceiptFooterFontSize.Name = "cbReceiptFooterFontSize";
            this.cbReceiptFooterFontSize.Size = new System.Drawing.Size(248, 21);
            this.cbReceiptFooterFontSize.TabIndex = 6;
            this.cbReceiptFooterFontSize.Tag = "Footer Font Size";
            // 
            // cbReceiptBodyFontSize
            // 
            this.cbReceiptBodyFontSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbReceiptBodyFontSize.Enabled = false;
            this.cbReceiptBodyFontSize.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbReceiptBodyFontSize.FormattingEnabled = true;
            this.cbReceiptBodyFontSize.Items.AddRange(new object[] {
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.cbReceiptBodyFontSize.Location = new System.Drawing.Point(513, 40);
            this.cbReceiptBodyFontSize.Name = "cbReceiptBodyFontSize";
            this.cbReceiptBodyFontSize.Size = new System.Drawing.Size(248, 21);
            this.cbReceiptBodyFontSize.TabIndex = 8;
            this.cbReceiptBodyFontSize.Tag = "Body Font Size";
            // 
            // frmReceipts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 584);
            this.ControlBox = false;
            this.Controls.Add(this.dgvList);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.tsButtons);
            this.Controls.Add(this.label3);
            this.Name = "frmReceipts";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmReceipts_Load);
            this.tsButtons.ResumeLayout(false);
            this.tsButtons.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label label3;
        private System.Windows.Forms.ToolStrip tsButtons;
        private System.Windows.Forms.ToolStripButton btnNew;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton btnSave;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton btnCancel;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton btnClose;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.CheckBox chkIsDeleted;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvList;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtReceiptFooterDetails;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtReceiptHeaderDetails;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnReceiptLogo;
        private System.Windows.Forms.TextBox txtReceiptLogo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cbAdvertisement;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cbPromo;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbReceiptType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbReceiptFontType;
        private System.Windows.Forms.ComboBox cbReceiptBodyFontSize;
        private System.Windows.Forms.ComboBox cbReceiptFooterFontSize;
        private System.Windows.Forms.ComboBox cbReceiptHeaderFontSize;
    }
}