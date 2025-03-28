namespace TedSolutionPOS
{
    partial class frmPOS_TableSet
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
            this.Label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtTableSet = new System.Windows.Forms.TextBox();
            this.panelTableSet = new System.Windows.Forms.Panel();
            this.txtTableSetID = new System.Windows.Forms.TextBox();
            this.gelBtnCancel = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtnSave = new TedSolutionPOS.Buttons.GelButton();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.Label1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.White;
            this.Label1.Location = new System.Drawing.Point(0, 0);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(561, 40);
            this.Label1.TabIndex = 57;
            this.Label1.Text = "Table Set";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox1
            // 
            this.groupBox1.AccessibleDescription = "";
            this.groupBox1.AutoSize = true;
            this.groupBox1.Controls.Add(this.txtTableSet);
            this.groupBox1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(380, 52);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(162, 301);
            this.groupBox1.TabIndex = 154;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Selected Table Set :";
            // 
            // txtTableSet
            // 
            this.txtTableSet.BackColor = System.Drawing.Color.AliceBlue;
            this.txtTableSet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTableSet.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTableSet.Location = new System.Drawing.Point(15, 20);
            this.txtTableSet.MaxLength = 18;
            this.txtTableSet.Multiline = true;
            this.txtTableSet.Name = "txtTableSet";
            this.txtTableSet.ReadOnly = true;
            this.txtTableSet.Size = new System.Drawing.Size(133, 254);
            this.txtTableSet.TabIndex = 152;
            this.txtTableSet.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // panelTableSet
            // 
            this.panelTableSet.AutoScroll = true;
            this.panelTableSet.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelTableSet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTableSet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelTableSet.Location = new System.Drawing.Point(12, 52);
            this.panelTableSet.Name = "panelTableSet";
            this.panelTableSet.Size = new System.Drawing.Size(362, 301);
            this.panelTableSet.TabIndex = 157;
            // 
            // txtTableSetID
            // 
            this.txtTableSetID.BackColor = System.Drawing.Color.AliceBlue;
            this.txtTableSetID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTableSetID.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTableSetID.Location = new System.Drawing.Point(185, 387);
            this.txtTableSetID.MaxLength = 18;
            this.txtTableSetID.Name = "txtTableSetID";
            this.txtTableSetID.ReadOnly = true;
            this.txtTableSetID.Size = new System.Drawing.Size(133, 18);
            this.txtTableSetID.TabIndex = 158;
            this.txtTableSetID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTableSetID.Visible = false;
            // 
            // gelBtnCancel
            // 
            this.gelBtnCancel.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtnCancel.ForeColor = System.Drawing.Color.White;
            this.gelBtnCancel.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(49)))), ((int)(((byte)(68)))));
            this.gelBtnCancel.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(49)))), ((int)(((byte)(68)))));
            this.gelBtnCancel.Location = new System.Drawing.Point(12, 369);
            this.gelBtnCancel.Name = "gelBtnCancel";
            this.gelBtnCancel.Size = new System.Drawing.Size(80, 50);
            this.gelBtnCancel.TabIndex = 156;
            this.gelBtnCancel.Text = "Cancel";
            this.gelBtnCancel.UseVisualStyleBackColor = true;
            this.gelBtnCancel.Click += new System.EventHandler(this.gelBtnCancel_Click);
            // 
            // gelBtnSave
            // 
            this.gelBtnSave.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtnSave.ForeColor = System.Drawing.Color.White;
            this.gelBtnSave.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(174)))), ((int)(((byte)(79)))));
            this.gelBtnSave.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(174)))), ((int)(((byte)(79)))));
            this.gelBtnSave.Location = new System.Drawing.Point(448, 368);
            this.gelBtnSave.Name = "gelBtnSave";
            this.gelBtnSave.Size = new System.Drawing.Size(80, 50);
            this.gelBtnSave.TabIndex = 155;
            this.gelBtnSave.Text = "Done";
            this.gelBtnSave.UseVisualStyleBackColor = true;
            this.gelBtnSave.Click += new System.EventHandler(this.gelBtnSave_Click);
            // 
            // frmPOS_TableSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(561, 430);
            this.ControlBox = false;
            this.Controls.Add(this.txtTableSetID);
            this.Controls.Add(this.panelTableSet);
            this.Controls.Add(this.gelBtnCancel);
            this.Controls.Add(this.gelBtnSave);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.Label1);
            this.Name = "frmPOS_TableSet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Table Set";
            this.Load += new System.EventHandler(this.frmPOS_TableSet_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtTableSet;
        private Buttons.GelButton gelBtnCancel;
        private Buttons.GelButton gelBtnSave;
        private System.Windows.Forms.Panel panelTableSet;
        private System.Windows.Forms.TextBox txtTableSetID;
    }
}