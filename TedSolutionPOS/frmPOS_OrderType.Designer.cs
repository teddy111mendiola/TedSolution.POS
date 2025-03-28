namespace TedSolutionPOS
{
    partial class frmPOS_OrderType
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
            this.gelBtnCancel = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtnSave = new TedSolutionPOS.Buttons.GelButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtOrderTypes = new System.Windows.Forms.TextBox();
            this.txtOrderTypeID = new System.Windows.Forms.TextBox();
            this.panelOrderTypes = new System.Windows.Forms.Panel();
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
            this.Label1.Size = new System.Drawing.Size(449, 40);
            this.Label1.TabIndex = 56;
            this.Label1.Text = "Order Type";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gelBtnCancel
            // 
            this.gelBtnCancel.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtnCancel.ForeColor = System.Drawing.Color.White;
            this.gelBtnCancel.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(49)))), ((int)(((byte)(68)))));
            this.gelBtnCancel.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(49)))), ((int)(((byte)(68)))));
            this.gelBtnCancel.Location = new System.Drawing.Point(12, 200);
            this.gelBtnCancel.Name = "gelBtnCancel";
            this.gelBtnCancel.Size = new System.Drawing.Size(80, 50);
            this.gelBtnCancel.TabIndex = 150;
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
            this.gelBtnSave.Location = new System.Drawing.Point(360, 200);
            this.gelBtnSave.Name = "gelBtnSave";
            this.gelBtnSave.Size = new System.Drawing.Size(80, 50);
            this.gelBtnSave.TabIndex = 149;
            this.gelBtnSave.Text = "Done";
            this.gelBtnSave.UseVisualStyleBackColor = true;
            this.gelBtnSave.Click += new System.EventHandler(this.gelBtnSave_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.AccessibleDescription = "";
            this.groupBox1.AutoSize = true;
            this.groupBox1.Controls.Add(this.txtOrderTypes);
            this.groupBox1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(278, 43);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(162, 155);
            this.groupBox1.TabIndex = 153;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Selected Order Type :";
            // 
            // txtOrderTypes
            // 
            this.txtOrderTypes.BackColor = System.Drawing.Color.AliceBlue;
            this.txtOrderTypes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOrderTypes.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOrderTypes.Location = new System.Drawing.Point(15, 20);
            this.txtOrderTypes.MaxLength = 18;
            this.txtOrderTypes.Multiline = true;
            this.txtOrderTypes.Name = "txtOrderTypes";
            this.txtOrderTypes.ReadOnly = true;
            this.txtOrderTypes.Size = new System.Drawing.Size(133, 114);
            this.txtOrderTypes.TabIndex = 152;
            this.txtOrderTypes.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtOrderTypeID
            // 
            this.txtOrderTypeID.BackColor = System.Drawing.Color.AliceBlue;
            this.txtOrderTypeID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOrderTypeID.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOrderTypeID.Location = new System.Drawing.Point(156, 218);
            this.txtOrderTypeID.MaxLength = 18;
            this.txtOrderTypeID.Name = "txtOrderTypeID";
            this.txtOrderTypeID.ReadOnly = true;
            this.txtOrderTypeID.Size = new System.Drawing.Size(133, 18);
            this.txtOrderTypeID.TabIndex = 154;
            this.txtOrderTypeID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtOrderTypeID.Visible = false;
            // 
            // panelOrderTypes
            // 
            this.panelOrderTypes.AutoScroll = true;
            this.panelOrderTypes.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelOrderTypes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelOrderTypes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.panelOrderTypes.Location = new System.Drawing.Point(6, 48);
            this.panelOrderTypes.Name = "panelOrderTypes";
            this.panelOrderTypes.Size = new System.Drawing.Size(266, 146);
            this.panelOrderTypes.TabIndex = 158;
            // 
            // frmPOS_OrderType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(449, 258);
            this.ControlBox = false;
            this.Controls.Add(this.panelOrderTypes);
            this.Controls.Add(this.txtOrderTypeID);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gelBtnCancel);
            this.Controls.Add(this.gelBtnSave);
            this.Controls.Add(this.Label1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPOS_OrderType";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Order Type";
            this.Load += new System.EventHandler(this.frmOrderType_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label Label1;
        private Buttons.GelButton gelBtnCancel;
        private Buttons.GelButton gelBtnSave;
        internal System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtOrderTypes;
        private System.Windows.Forms.TextBox txtOrderTypeID;
        private System.Windows.Forms.Panel panelOrderTypes;
    }
}