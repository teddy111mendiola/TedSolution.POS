namespace TedSolutionPOS
{
    partial class frmTableSets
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTableSets));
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
            this.btnYLocation = new System.Windows.Forms.Button();
            this.btnXLocation = new System.Windows.Forms.Button();
            this.btnImageSource = new System.Windows.Forms.Button();
            this.txtImageSource = new System.Windows.Forms.TextBox();
            this.btnSystemColor = new System.Windows.Forms.Button();
            this.txtSystemColor = new System.Windows.Forms.TextBox();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.chkIsDeleted = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtYLocation = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtXLocation = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.chkIsActive = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cbTableSetType = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvList = new System.Windows.Forms.DataGridView();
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
            this.label3.Size = new System.Drawing.Size(725, 40);
            this.label3.TabIndex = 34;
            this.label3.Text = "Table Set";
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
            this.tsButtons.Size = new System.Drawing.Size(725, 31);
            this.tsButtons.TabIndex = 35;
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
            this.panel3.Controls.Add(this.btnYLocation);
            this.panel3.Controls.Add(this.btnXLocation);
            this.panel3.Controls.Add(this.btnImageSource);
            this.panel3.Controls.Add(this.txtImageSource);
            this.panel3.Controls.Add(this.btnSystemColor);
            this.panel3.Controls.Add(this.txtSystemColor);
            this.panel3.Controls.Add(this.txtRemarks);
            this.panel3.Controls.Add(this.label16);
            this.panel3.Controls.Add(this.chkIsDeleted);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.txtYLocation);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.txtXLocation);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.txtDescription);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.txtCode);
            this.panel3.Controls.Add(this.chkIsActive);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.cbTableSetType);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 71);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(725, 174);
            this.panel3.TabIndex = 36;
            // 
            // btnYLocation
            // 
            this.btnYLocation.Location = new System.Drawing.Point(323, 117);
            this.btnYLocation.Name = "btnYLocation";
            this.btnYLocation.Size = new System.Drawing.Size(35, 23);
            this.btnYLocation.TabIndex = 58;
            this.btnYLocation.Text = "...";
            this.btnYLocation.UseVisualStyleBackColor = true;
            // 
            // btnXLocation
            // 
            this.btnXLocation.Location = new System.Drawing.Point(323, 91);
            this.btnXLocation.Name = "btnXLocation";
            this.btnXLocation.Size = new System.Drawing.Size(35, 23);
            this.btnXLocation.TabIndex = 57;
            this.btnXLocation.Text = "...";
            this.btnXLocation.UseVisualStyleBackColor = true;
            // 
            // btnImageSource
            // 
            this.btnImageSource.Location = new System.Drawing.Point(676, 36);
            this.btnImageSource.Name = "btnImageSource";
            this.btnImageSource.Size = new System.Drawing.Size(35, 23);
            this.btnImageSource.TabIndex = 56;
            this.btnImageSource.Text = "...";
            this.btnImageSource.UseVisualStyleBackColor = true;
            // 
            // txtImageSource
            // 
            this.txtImageSource.BackColor = System.Drawing.Color.LightYellow;
            this.txtImageSource.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtImageSource.Location = new System.Drawing.Point(463, 39);
            this.txtImageSource.MaxLength = 20;
            this.txtImageSource.Name = "txtImageSource";
            this.txtImageSource.Size = new System.Drawing.Size(210, 20);
            this.txtImageSource.TabIndex = 9;
            this.txtImageSource.Tag = "Image Source";
            // 
            // btnSystemColor
            // 
            this.btnSystemColor.Location = new System.Drawing.Point(676, 9);
            this.btnSystemColor.Name = "btnSystemColor";
            this.btnSystemColor.Size = new System.Drawing.Size(35, 23);
            this.btnSystemColor.TabIndex = 54;
            this.btnSystemColor.Text = "...";
            this.btnSystemColor.UseVisualStyleBackColor = true;
            // 
            // txtSystemColor
            // 
            this.txtSystemColor.BackColor = System.Drawing.Color.LightYellow;
            this.txtSystemColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSystemColor.Location = new System.Drawing.Point(463, 12);
            this.txtSystemColor.MaxLength = 20;
            this.txtSystemColor.Name = "txtSystemColor";
            this.txtSystemColor.Size = new System.Drawing.Size(210, 20);
            this.txtSystemColor.TabIndex = 8;
            this.txtSystemColor.Tag = "System Color";
            // 
            // txtRemarks
            // 
            this.txtRemarks.BackColor = System.Drawing.Color.LightYellow;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRemarks.Location = new System.Drawing.Point(463, 64);
            this.txtRemarks.MaxLength = 20;
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(248, 66);
            this.txtRemarks.TabIndex = 10;
            this.txtRemarks.Tag = "Remarks";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.Black;
            this.label16.Location = new System.Drawing.Point(391, 76);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(67, 13);
            this.label16.TabIndex = 51;
            this.label16.Text = "Remarks :";
            // 
            // chkIsDeleted
            // 
            this.chkIsDeleted.AutoSize = true;
            this.chkIsDeleted.Checked = true;
            this.chkIsDeleted.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsDeleted.Enabled = false;
            this.chkIsDeleted.Location = new System.Drawing.Point(243, 146);
            this.chkIsDeleted.Name = "chkIsDeleted";
            this.chkIsDeleted.Size = new System.Drawing.Size(77, 17);
            this.chkIsDeleted.TabIndex = 7;
            this.chkIsDeleted.Text = "Is_Deleted";
            this.chkIsDeleted.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(363, 38);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(97, 13);
            this.label8.TabIndex = 35;
            this.label8.Text = "Image Source :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(366, 11);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(94, 13);
            this.label7.TabIndex = 33;
            this.label7.Text = "System Color :";
            // 
            // txtYLocation
            // 
            this.txtYLocation.BackColor = System.Drawing.Color.LightYellow;
            this.txtYLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtYLocation.Location = new System.Drawing.Point(110, 120);
            this.txtYLocation.MaxLength = 20;
            this.txtYLocation.Name = "txtYLocation";
            this.txtYLocation.Size = new System.Drawing.Size(210, 20);
            this.txtYLocation.TabIndex = 5;
            this.txtYLocation.Tag = "Y Location";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(33, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 13);
            this.label5.TabIndex = 30;
            this.label5.Text = "Y Location :";
            // 
            // txtXLocation
            // 
            this.txtXLocation.BackColor = System.Drawing.Color.LightYellow;
            this.txtXLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtXLocation.Location = new System.Drawing.Point(110, 92);
            this.txtXLocation.MaxLength = 20;
            this.txtXLocation.Name = "txtXLocation";
            this.txtXLocation.Size = new System.Drawing.Size(210, 20);
            this.txtXLocation.TabIndex = 4;
            this.txtXLocation.Tag = "X Location";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(32, 94);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 13);
            this.label4.TabIndex = 28;
            this.label4.Text = "X Location :";
            // 
            // txtDescription
            // 
            this.txtDescription.BackColor = System.Drawing.Color.LightYellow;
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescription.Location = new System.Drawing.Point(110, 38);
            this.txtDescription.MaxLength = 20;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(248, 20);
            this.txtDescription.TabIndex = 2;
            this.txtDescription.Tag = "Description";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(27, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 26;
            this.label1.Text = "Description :";
            // 
            // txtCode
            // 
            this.txtCode.BackColor = System.Drawing.Color.LightYellow;
            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCode.Location = new System.Drawing.Point(110, 12);
            this.txtCode.MaxLength = 20;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(248, 20);
            this.txtCode.TabIndex = 1;
            this.txtCode.Tag = "Table Code";
            // 
            // chkIsActive
            // 
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.Checked = true;
            this.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsActive.Enabled = false;
            this.chkIsActive.Location = new System.Drawing.Point(110, 146);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(70, 17);
            this.chkIsActive.TabIndex = 6;
            this.chkIsActive.Text = "Is_Active";
            this.chkIsActive.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(5, 67);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 13);
            this.label6.TabIndex = 22;
            this.label6.Text = "Table Set Type :";
            // 
            // cbTableSetType
            // 
            this.cbTableSetType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTableSetType.Enabled = false;
            this.cbTableSetType.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTableSetType.FormattingEnabled = true;
            this.cbTableSetType.Location = new System.Drawing.Point(110, 64);
            this.cbTableSetType.Name = "cbTableSetType";
            this.cbTableSetType.Size = new System.Drawing.Size(248, 21);
            this.cbTableSetType.TabIndex = 3;
            this.cbTableSetType.Tag = "Table Set Type";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(26, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Table Code :";
            // 
            // dgvList
            // 
            this.dgvList.AllowUserToAddRows = false;
            this.dgvList.BackgroundColor = System.Drawing.Color.Silver;
            this.dgvList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvList.Location = new System.Drawing.Point(0, 245);
            this.dgvList.Name = "dgvList";
            this.dgvList.ReadOnly = true;
            this.dgvList.RowHeadersVisible = false;
            this.dgvList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvList.Size = new System.Drawing.Size(725, 248);
            this.dgvList.TabIndex = 37;
            this.dgvList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvList_CellClick);
            this.dgvList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvList_CellDoubleClick);
            // 
            // frmTableSets
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(725, 493);
            this.ControlBox = false;
            this.Controls.Add(this.dgvList);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.tsButtons);
            this.Controls.Add(this.label3);
            this.Name = "frmTableSets";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmTableSets_Load);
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
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtYLocation;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtXLocation;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbTableSetType;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnImageSource;
        private System.Windows.Forms.TextBox txtImageSource;
        private System.Windows.Forms.Button btnSystemColor;
        private System.Windows.Forms.TextBox txtSystemColor;
        private System.Windows.Forms.DataGridView dgvList;
        private System.Windows.Forms.Button btnYLocation;
        private System.Windows.Forms.Button btnXLocation;
    }
}