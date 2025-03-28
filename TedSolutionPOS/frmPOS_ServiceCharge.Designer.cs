namespace TedSolutionPOS
{
    partial class frmPOS_ServiceCharge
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
            this.panelDynamic = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtServiceCharges = new System.Windows.Forms.TextBox();
            this.txtServiceChargeID = new System.Windows.Forms.TextBox();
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
            this.Label1.Size = new System.Drawing.Size(476, 40);
            this.Label1.TabIndex = 57;
            this.Label1.Text = "Service Charge";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelDynamic
            // 
            this.panelDynamic.AutoScroll = true;
            this.panelDynamic.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelDynamic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDynamic.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelDynamic.Location = new System.Drawing.Point(7, 46);
            this.panelDynamic.Name = "panelDynamic";
            this.panelDynamic.Size = new System.Drawing.Size(266, 154);
            this.panelDynamic.TabIndex = 159;
            // 
            // groupBox1
            // 
            this.groupBox1.AccessibleDescription = "";
            this.groupBox1.AutoSize = true;
            this.groupBox1.Controls.Add(this.txtServiceCharges);
            this.groupBox1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(278, 45);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(188, 155);
            this.groupBox1.TabIndex = 160;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Selected Service Charge :";
            // 
            // txtServiceCharges
            // 
            this.txtServiceCharges.BackColor = System.Drawing.Color.AliceBlue;
            this.txtServiceCharges.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtServiceCharges.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtServiceCharges.Location = new System.Drawing.Point(15, 20);
            this.txtServiceCharges.MaxLength = 18;
            this.txtServiceCharges.Multiline = true;
            this.txtServiceCharges.Name = "txtServiceCharges";
            this.txtServiceCharges.ReadOnly = true;
            this.txtServiceCharges.Size = new System.Drawing.Size(161, 114);
            this.txtServiceCharges.TabIndex = 152;
            this.txtServiceCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtServiceChargeID
            // 
            this.txtServiceChargeID.BackColor = System.Drawing.Color.AliceBlue;
            this.txtServiceChargeID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtServiceChargeID.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtServiceChargeID.Location = new System.Drawing.Point(178, 230);
            this.txtServiceChargeID.MaxLength = 18;
            this.txtServiceChargeID.Name = "txtServiceChargeID";
            this.txtServiceChargeID.ReadOnly = true;
            this.txtServiceChargeID.Size = new System.Drawing.Size(133, 18);
            this.txtServiceChargeID.TabIndex = 163;
            this.txtServiceChargeID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtServiceChargeID.Visible = false;
            // 
            // gelBtnCancel
            // 
            this.gelBtnCancel.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtnCancel.ForeColor = System.Drawing.Color.White;
            this.gelBtnCancel.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(49)))), ((int)(((byte)(68)))));
            this.gelBtnCancel.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(49)))), ((int)(((byte)(68)))));
            this.gelBtnCancel.Location = new System.Drawing.Point(13, 212);
            this.gelBtnCancel.Name = "gelBtnCancel";
            this.gelBtnCancel.Size = new System.Drawing.Size(80, 50);
            this.gelBtnCancel.TabIndex = 162;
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
            this.gelBtnSave.Location = new System.Drawing.Point(374, 212);
            this.gelBtnSave.Name = "gelBtnSave";
            this.gelBtnSave.Size = new System.Drawing.Size(80, 50);
            this.gelBtnSave.TabIndex = 161;
            this.gelBtnSave.Text = "Done";
            this.gelBtnSave.UseVisualStyleBackColor = true;
            this.gelBtnSave.Click += new System.EventHandler(this.gelBtnSave_Click);
            // 
            // frmPOS_ServiceCharge
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(476, 276);
            this.ControlBox = false;
            this.Controls.Add(this.txtServiceChargeID);
            this.Controls.Add(this.gelBtnCancel);
            this.Controls.Add(this.gelBtnSave);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panelDynamic);
            this.Controls.Add(this.Label1);
            this.Name = "frmPOS_ServiceCharge";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Service Charge";
            this.Load += new System.EventHandler(this.frmPOS_ServiceCharge_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label Label1;
        private System.Windows.Forms.Panel panelDynamic;
        internal System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtServiceCharges;
        private System.Windows.Forms.TextBox txtServiceChargeID;
        private Buttons.GelButton gelBtnCancel;
        private Buttons.GelButton gelBtnSave;
    }
}