namespace TedSolutionPOS
{
    partial class frmPrintReceipt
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
            this.RTBReceipt = new System.Windows.Forms.RichTextBox();
            this.gelBtnExport = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtnPrint = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtnCancel = new TedSolutionPOS.Buttons.GelButton();
            this.PDocReceipt = new System.Drawing.Printing.PrintDocument();
            this.PDialogReceipt = new System.Windows.Forms.PrintDialog();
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
            this.Label1.Size = new System.Drawing.Size(417, 40);
            this.Label1.TabIndex = 30;
            this.Label1.Text = "Receipt Details";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // RTBReceipt
            // 
            this.RTBReceipt.BackColor = System.Drawing.Color.White;
            this.RTBReceipt.Dock = System.Windows.Forms.DockStyle.Left;
            this.RTBReceipt.Font = new System.Drawing.Font("Lucida Console", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RTBReceipt.Location = new System.Drawing.Point(0, 40);
            this.RTBReceipt.Name = "RTBReceipt";
            this.RTBReceipt.ReadOnly = true;
            this.RTBReceipt.Size = new System.Drawing.Size(317, 454);
            this.RTBReceipt.TabIndex = 54;
            this.RTBReceipt.Text = "";
            // 
            // gelBtnExport
            // 
            this.gelBtnExport.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtnExport.ForeColor = System.Drawing.Color.White;
            this.gelBtnExport.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtnExport.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtnExport.Location = new System.Drawing.Point(329, 99);
            this.gelBtnExport.Name = "gelBtnExport";
            this.gelBtnExport.Size = new System.Drawing.Size(80, 50);
            this.gelBtnExport.TabIndex = 75;
            this.gelBtnExport.Text = "Export";
            this.gelBtnExport.UseVisualStyleBackColor = true;
            this.gelBtnExport.Visible = false;
            // 
            // gelBtnPrint
            // 
            this.gelBtnPrint.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtnPrint.ForeColor = System.Drawing.Color.White;
            this.gelBtnPrint.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(174)))), ((int)(((byte)(79)))));
            this.gelBtnPrint.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(174)))), ((int)(((byte)(79)))));
            this.gelBtnPrint.Location = new System.Drawing.Point(329, 43);
            this.gelBtnPrint.Name = "gelBtnPrint";
            this.gelBtnPrint.Size = new System.Drawing.Size(80, 50);
            this.gelBtnPrint.TabIndex = 154;
            this.gelBtnPrint.Text = "Print";
            this.gelBtnPrint.UseVisualStyleBackColor = true;
            this.gelBtnPrint.Click += new System.EventHandler(this.gelBtnPrint_Click);
            // 
            // gelBtnCancel
            // 
            this.gelBtnCancel.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtnCancel.ForeColor = System.Drawing.Color.White;
            this.gelBtnCancel.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(15)))), ((int)(((byte)(43)))));
            this.gelBtnCancel.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(161)))), ((int)(((byte)(15)))), ((int)(((byte)(43)))));
            this.gelBtnCancel.Location = new System.Drawing.Point(329, 432);
            this.gelBtnCancel.Name = "gelBtnCancel";
            this.gelBtnCancel.Size = new System.Drawing.Size(80, 50);
            this.gelBtnCancel.TabIndex = 155;
            this.gelBtnCancel.Text = "Close";
            this.gelBtnCancel.UseVisualStyleBackColor = true;
            this.gelBtnCancel.Click += new System.EventHandler(this.gelBtnCancel_Click);
            // 
            // PDocReceipt
            // 
            this.PDocReceipt.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.PDocReceipt_PrintPage);
            // 
            // PDialogReceipt
            // 
            this.PDialogReceipt.UseEXDialog = true;
            // 
            // frmPrintReceipt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(417, 494);
            this.ControlBox = false;
            this.Controls.Add(this.gelBtnCancel);
            this.Controls.Add(this.gelBtnPrint);
            this.Controls.Add(this.gelBtnExport);
            this.Controls.Add(this.RTBReceipt);
            this.Controls.Add(this.Label1);
            this.Name = "frmPrintReceipt";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Print Receipt";
            this.Load += new System.EventHandler(this.frmPrintReceipt_Load);
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.RichTextBox RTBReceipt;
        private Buttons.GelButton gelBtnExport;
        private Buttons.GelButton gelBtnPrint;
        private Buttons.GelButton gelBtnCancel;
        internal System.Drawing.Printing.PrintDocument PDocReceipt;
        internal System.Windows.Forms.PrintDialog PDialogReceipt;
    }
}