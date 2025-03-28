namespace TedSolutionPOS
{
    partial class frmAccessCode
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
            this.gbNumbers = new System.Windows.Forms.GroupBox();
            this.txtAccessCode = new System.Windows.Forms.TextBox();
            this.gelBtnCancel = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn0 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtnOK = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn3 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn2 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn1 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn6 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn5 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn4 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtb9 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn8 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn7 = new TedSolutionPOS.Buttons.GelButton();
            this.Label1 = new System.Windows.Forms.Label();
            this.gbNumbers.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbNumbers
            // 
            this.gbNumbers.BackColor = System.Drawing.Color.White;
            this.gbNumbers.Controls.Add(this.txtAccessCode);
            this.gbNumbers.Controls.Add(this.gelBtnCancel);
            this.gbNumbers.Controls.Add(this.gelBtn0);
            this.gbNumbers.Controls.Add(this.gelBtnOK);
            this.gbNumbers.Controls.Add(this.gelBtn3);
            this.gbNumbers.Controls.Add(this.gelBtn2);
            this.gbNumbers.Controls.Add(this.gelBtn1);
            this.gbNumbers.Controls.Add(this.gelBtn6);
            this.gbNumbers.Controls.Add(this.gelBtn5);
            this.gbNumbers.Controls.Add(this.gelBtn4);
            this.gbNumbers.Controls.Add(this.gelBtb9);
            this.gbNumbers.Controls.Add(this.gelBtn8);
            this.gbNumbers.Controls.Add(this.gelBtn7);
            this.gbNumbers.Location = new System.Drawing.Point(5, 17);
            this.gbNumbers.Name = "gbNumbers";
            this.gbNumbers.Size = new System.Drawing.Size(254, 253);
            this.gbNumbers.TabIndex = 66;
            this.gbNumbers.TabStop = false;
            // 
            // txtAccessCode
            // 
            this.txtAccessCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAccessCode.Font = new System.Drawing.Font("Webdings", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.txtAccessCode.Location = new System.Drawing.Point(7, 10);
            this.txtAccessCode.MaxLength = 20;
            this.txtAccessCode.Multiline = true;
            this.txtAccessCode.Name = "txtAccessCode";
            this.txtAccessCode.PasswordChar = '=';
            this.txtAccessCode.Size = new System.Drawing.Size(241, 26);
            this.txtAccessCode.TabIndex = 1;
            this.txtAccessCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAccessCode.Enter += new System.EventHandler(this.txtAccessCode_Enter);
            this.txtAccessCode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAccessCode_KeyPress);
            // 
            // gelBtnCancel
            // 
            this.gelBtnCancel.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtnCancel.ForeColor = System.Drawing.Color.White;
            this.gelBtnCancel.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(49)))), ((int)(((byte)(68)))));
            this.gelBtnCancel.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(49)))), ((int)(((byte)(68)))));
            this.gelBtnCancel.Location = new System.Drawing.Point(7, 191);
            this.gelBtnCancel.Name = "gelBtnCancel";
            this.gelBtnCancel.Size = new System.Drawing.Size(80, 50);
            this.gelBtnCancel.TabIndex = 76;
            this.gelBtnCancel.Text = "Cancel";
            this.gelBtnCancel.UseVisualStyleBackColor = true;
            this.gelBtnCancel.Click += new System.EventHandler(this.gelBtnCancel_Click);
            // 
            // gelBtn0
            // 
            this.gelBtn0.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtn0.ForeColor = System.Drawing.Color.White;
            this.gelBtn0.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn0.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn0.Location = new System.Drawing.Point(88, 191);
            this.gelBtn0.Name = "gelBtn0";
            this.gelBtn0.Size = new System.Drawing.Size(80, 50);
            this.gelBtn0.TabIndex = 75;
            this.gelBtn0.Text = "0";
            this.gelBtn0.UseVisualStyleBackColor = true;
            this.gelBtn0.Click += new System.EventHandler(this.gelBtn0_Click);
            // 
            // gelBtnOK
            // 
            this.gelBtnOK.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtnOK.ForeColor = System.Drawing.Color.White;
            this.gelBtnOK.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(174)))), ((int)(((byte)(79)))));
            this.gelBtnOK.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(174)))), ((int)(((byte)(79)))));
            this.gelBtnOK.Location = new System.Drawing.Point(169, 191);
            this.gelBtnOK.Name = "gelBtnOK";
            this.gelBtnOK.Size = new System.Drawing.Size(80, 50);
            this.gelBtnOK.TabIndex = 74;
            this.gelBtnOK.Text = "OK";
            this.gelBtnOK.UseVisualStyleBackColor = true;
            this.gelBtnOK.Click += new System.EventHandler(this.gelBtnOK_Click);
            // 
            // gelBtn3
            // 
            this.gelBtn3.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtn3.ForeColor = System.Drawing.Color.White;
            this.gelBtn3.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn3.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn3.Location = new System.Drawing.Point(168, 140);
            this.gelBtn3.Name = "gelBtn3";
            this.gelBtn3.Size = new System.Drawing.Size(80, 50);
            this.gelBtn3.TabIndex = 73;
            this.gelBtn3.Text = "3";
            this.gelBtn3.UseVisualStyleBackColor = true;
            this.gelBtn3.Click += new System.EventHandler(this.gelBtn3_Click);
            // 
            // gelBtn2
            // 
            this.gelBtn2.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtn2.ForeColor = System.Drawing.Color.White;
            this.gelBtn2.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn2.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn2.Location = new System.Drawing.Point(87, 140);
            this.gelBtn2.Name = "gelBtn2";
            this.gelBtn2.Size = new System.Drawing.Size(80, 50);
            this.gelBtn2.TabIndex = 72;
            this.gelBtn2.Text = "2";
            this.gelBtn2.UseVisualStyleBackColor = true;
            this.gelBtn2.Click += new System.EventHandler(this.gelBtn2_Click);
            // 
            // gelBtn1
            // 
            this.gelBtn1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtn1.ForeColor = System.Drawing.Color.White;
            this.gelBtn1.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn1.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn1.Location = new System.Drawing.Point(6, 140);
            this.gelBtn1.Name = "gelBtn1";
            this.gelBtn1.Size = new System.Drawing.Size(80, 50);
            this.gelBtn1.TabIndex = 71;
            this.gelBtn1.Text = "1";
            this.gelBtn1.UseVisualStyleBackColor = true;
            this.gelBtn1.Click += new System.EventHandler(this.gelBtn1_Click);
            // 
            // gelBtn6
            // 
            this.gelBtn6.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtn6.ForeColor = System.Drawing.Color.White;
            this.gelBtn6.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn6.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn6.Location = new System.Drawing.Point(168, 89);
            this.gelBtn6.Name = "gelBtn6";
            this.gelBtn6.Size = new System.Drawing.Size(80, 50);
            this.gelBtn6.TabIndex = 70;
            this.gelBtn6.Text = "6";
            this.gelBtn6.UseVisualStyleBackColor = true;
            this.gelBtn6.Click += new System.EventHandler(this.gelBtn6_Click);
            // 
            // gelBtn5
            // 
            this.gelBtn5.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtn5.ForeColor = System.Drawing.Color.White;
            this.gelBtn5.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn5.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn5.Location = new System.Drawing.Point(87, 89);
            this.gelBtn5.Name = "gelBtn5";
            this.gelBtn5.Size = new System.Drawing.Size(80, 50);
            this.gelBtn5.TabIndex = 69;
            this.gelBtn5.Text = "5";
            this.gelBtn5.UseVisualStyleBackColor = true;
            this.gelBtn5.Click += new System.EventHandler(this.gelBtn5_Click);
            // 
            // gelBtn4
            // 
            this.gelBtn4.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtn4.ForeColor = System.Drawing.Color.White;
            this.gelBtn4.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn4.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn4.Location = new System.Drawing.Point(6, 89);
            this.gelBtn4.Name = "gelBtn4";
            this.gelBtn4.Size = new System.Drawing.Size(80, 50);
            this.gelBtn4.TabIndex = 68;
            this.gelBtn4.Text = "4";
            this.gelBtn4.UseVisualStyleBackColor = true;
            this.gelBtn4.Click += new System.EventHandler(this.gelBtn4_Click);
            // 
            // gelBtb9
            // 
            this.gelBtb9.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtb9.ForeColor = System.Drawing.Color.White;
            this.gelBtb9.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtb9.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtb9.Location = new System.Drawing.Point(168, 38);
            this.gelBtb9.Name = "gelBtb9";
            this.gelBtb9.Size = new System.Drawing.Size(80, 50);
            this.gelBtb9.TabIndex = 67;
            this.gelBtb9.Text = "9";
            this.gelBtb9.UseVisualStyleBackColor = true;
            this.gelBtb9.Click += new System.EventHandler(this.gelBtb9_Click);
            // 
            // gelBtn8
            // 
            this.gelBtn8.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtn8.ForeColor = System.Drawing.Color.White;
            this.gelBtn8.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn8.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn8.Location = new System.Drawing.Point(87, 38);
            this.gelBtn8.Name = "gelBtn8";
            this.gelBtn8.Size = new System.Drawing.Size(80, 50);
            this.gelBtn8.TabIndex = 66;
            this.gelBtn8.Text = "8";
            this.gelBtn8.UseVisualStyleBackColor = true;
            this.gelBtn8.Click += new System.EventHandler(this.gelBtn8_Click);
            // 
            // gelBtn7
            // 
            this.gelBtn7.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtn7.ForeColor = System.Drawing.Color.White;
            this.gelBtn7.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn7.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn7.Location = new System.Drawing.Point(6, 38);
            this.gelBtn7.Name = "gelBtn7";
            this.gelBtn7.Size = new System.Drawing.Size(80, 50);
            this.gelBtn7.TabIndex = 65;
            this.gelBtn7.Text = "7";
            this.gelBtn7.UseVisualStyleBackColor = true;
            this.gelBtn7.Click += new System.EventHandler(this.gelBtn7_Click);
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.Label1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.White;
            this.Label1.Location = new System.Drawing.Point(0, 0);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(265, 20);
            this.Label1.TabIndex = 67;
            this.Label1.Text = "Enter Access Code";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmAccessCode
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(265, 273);
            this.ControlBox = false;
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.gbNumbers);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "frmAccessCode";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Access Code";
            this.Load += new System.EventHandler(this.frmAccessCode_Load);
            this.gbNumbers.ResumeLayout(false);
            this.gbNumbers.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbNumbers;
        internal System.Windows.Forms.TextBox txtAccessCode;
        private Buttons.GelButton gelBtnCancel;
        private Buttons.GelButton gelBtn0;
        private Buttons.GelButton gelBtnOK;
        private Buttons.GelButton gelBtn3;
        private Buttons.GelButton gelBtn2;
        private Buttons.GelButton gelBtn1;
        private Buttons.GelButton gelBtn6;
        private Buttons.GelButton gelBtn5;
        private Buttons.GelButton gelBtn4;
        private Buttons.GelButton gelBtb9;
        private Buttons.GelButton gelBtn8;
        private Buttons.GelButton gelBtn7;
        internal System.Windows.Forms.Label Label1;
    }
}