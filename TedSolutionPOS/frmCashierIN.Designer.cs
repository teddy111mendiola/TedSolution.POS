namespace TedSolutionPOS
{
    partial class frmCashierIN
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
            this.gbCashDenomination = new System.Windows.Forms.GroupBox();
            this.Label18 = new System.Windows.Forms.Label();
            this.txtTotalCash = new System.Windows.Forms.TextBox();
            this.GroupBox4 = new System.Windows.Forms.GroupBox();
            this.gelBtnClear = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn0 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtnNext = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn3 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn2 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn1 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn6 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn5 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn4 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtb9 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn8 = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtn7 = new TedSolutionPOS.Buttons.GelButton();
            this.GroupAssignCashier = new System.Windows.Forms.GroupBox();
            this.txtCashierName = new System.Windows.Forms.TextBox();
            this.Label5 = new System.Windows.Forms.Label();
            this.txtCashierCode = new System.Windows.Forms.TextBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.txtInitialCash = new System.Windows.Forms.TextBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.txtDateTimeIN = new System.Windows.Forms.TextBox();
            this.gbTotalBreakDown = new System.Windows.Forms.GroupBox();
            this.gelBtnCancel = new TedSolutionPOS.Buttons.GelButton();
            this.gelBtnSave = new TedSolutionPOS.Buttons.GelButton();
            this.GroupBox4.SuspendLayout();
            this.GroupAssignCashier.SuspendLayout();
            this.gbTotalBreakDown.SuspendLayout();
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
            this.Label1.Size = new System.Drawing.Size(548, 40);
            this.Label1.TabIndex = 55;
            this.Label1.Text = "Cashier IN";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gbCashDenomination
            // 
            this.gbCashDenomination.AccessibleDescription = "";
            this.gbCashDenomination.AutoSize = true;
            this.gbCashDenomination.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbCashDenomination.Location = new System.Drawing.Point(11, 43);
            this.gbCashDenomination.Name = "gbCashDenomination";
            this.gbCashDenomination.Size = new System.Drawing.Size(221, 63);
            this.gbCashDenomination.TabIndex = 56;
            this.gbCashDenomination.TabStop = false;
            this.gbCashDenomination.Text = "Cash Breakdown";
            // 
            // Label18
            // 
            this.Label18.AutoSize = true;
            this.Label18.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label18.Location = new System.Drawing.Point(14, 27);
            this.Label18.Name = "Label18";
            this.Label18.Size = new System.Drawing.Size(73, 13);
            this.Label18.TabIndex = 145;
            this.Label18.Text = "Total Cash:";
            // 
            // txtTotalCash
            // 
            this.txtTotalCash.BackColor = System.Drawing.Color.AliceBlue;
            this.txtTotalCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTotalCash.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalCash.Location = new System.Drawing.Point(89, 23);
            this.txtTotalCash.Name = "txtTotalCash";
            this.txtTotalCash.ReadOnly = true;
            this.txtTotalCash.Size = new System.Drawing.Size(126, 21);
            this.txtTotalCash.TabIndex = 144;
            this.txtTotalCash.Text = "0.00";
            this.txtTotalCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // GroupBox4
            // 
            this.GroupBox4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.GroupBox4.Controls.Add(this.gelBtnClear);
            this.GroupBox4.Controls.Add(this.gelBtn0);
            this.GroupBox4.Controls.Add(this.gelBtnNext);
            this.GroupBox4.Controls.Add(this.gelBtn3);
            this.GroupBox4.Controls.Add(this.gelBtn2);
            this.GroupBox4.Controls.Add(this.gelBtn1);
            this.GroupBox4.Controls.Add(this.gelBtn6);
            this.GroupBox4.Controls.Add(this.gelBtn5);
            this.GroupBox4.Controls.Add(this.gelBtn4);
            this.GroupBox4.Controls.Add(this.gelBtb9);
            this.GroupBox4.Controls.Add(this.gelBtn8);
            this.GroupBox4.Controls.Add(this.gelBtn7);
            this.GroupBox4.Location = new System.Drawing.Point(238, 43);
            this.GroupBox4.Name = "GroupBox4";
            this.GroupBox4.Size = new System.Drawing.Size(258, 226);
            this.GroupBox4.TabIndex = 136;
            this.GroupBox4.TabStop = false;
            // 
            // gelBtnClear
            // 
            this.gelBtnClear.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtnClear.ForeColor = System.Drawing.Color.White;
            this.gelBtnClear.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(113)))), ((int)(((byte)(3)))));
            this.gelBtnClear.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(113)))), ((int)(((byte)(3)))));
            this.gelBtnClear.Location = new System.Drawing.Point(7, 166);
            this.gelBtnClear.Name = "gelBtnClear";
            this.gelBtnClear.Size = new System.Drawing.Size(80, 50);
            this.gelBtnClear.TabIndex = 85;
            this.gelBtnClear.Text = "Clear";
            this.gelBtnClear.UseVisualStyleBackColor = true;
            this.gelBtnClear.Click += new System.EventHandler(this.gelBtnClear_Click);
            // 
            // gelBtn0
            // 
            this.gelBtn0.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtn0.ForeColor = System.Drawing.Color.White;
            this.gelBtn0.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn0.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn0.Location = new System.Drawing.Point(88, 166);
            this.gelBtn0.Name = "gelBtn0";
            this.gelBtn0.Size = new System.Drawing.Size(80, 50);
            this.gelBtn0.TabIndex = 84;
            this.gelBtn0.Text = "0";
            this.gelBtn0.UseVisualStyleBackColor = true;
            this.gelBtn0.Click += new System.EventHandler(this.gelBtn0_Click);
            // 
            // gelBtnNext
            // 
            this.gelBtnNext.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtnNext.ForeColor = System.Drawing.Color.White;
            this.gelBtnNext.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtnNext.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtnNext.Location = new System.Drawing.Point(169, 166);
            this.gelBtnNext.Name = "gelBtnNext";
            this.gelBtnNext.Size = new System.Drawing.Size(80, 50);
            this.gelBtnNext.TabIndex = 83;
            this.gelBtnNext.Text = "Next";
            this.gelBtnNext.UseVisualStyleBackColor = true;
            this.gelBtnNext.Click += new System.EventHandler(this.gelBtnNext_Click);
            // 
            // gelBtn3
            // 
            this.gelBtn3.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtn3.ForeColor = System.Drawing.Color.White;
            this.gelBtn3.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn3.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(94)))), ((int)(((byte)(186)))));
            this.gelBtn3.Location = new System.Drawing.Point(169, 115);
            this.gelBtn3.Name = "gelBtn3";
            this.gelBtn3.Size = new System.Drawing.Size(80, 50);
            this.gelBtn3.TabIndex = 82;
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
            this.gelBtn2.Location = new System.Drawing.Point(88, 115);
            this.gelBtn2.Name = "gelBtn2";
            this.gelBtn2.Size = new System.Drawing.Size(80, 50);
            this.gelBtn2.TabIndex = 81;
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
            this.gelBtn1.Location = new System.Drawing.Point(7, 115);
            this.gelBtn1.Name = "gelBtn1";
            this.gelBtn1.Size = new System.Drawing.Size(80, 50);
            this.gelBtn1.TabIndex = 80;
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
            this.gelBtn6.Location = new System.Drawing.Point(169, 64);
            this.gelBtn6.Name = "gelBtn6";
            this.gelBtn6.Size = new System.Drawing.Size(80, 50);
            this.gelBtn6.TabIndex = 79;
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
            this.gelBtn5.Location = new System.Drawing.Point(88, 64);
            this.gelBtn5.Name = "gelBtn5";
            this.gelBtn5.Size = new System.Drawing.Size(80, 50);
            this.gelBtn5.TabIndex = 78;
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
            this.gelBtn4.Location = new System.Drawing.Point(7, 64);
            this.gelBtn4.Name = "gelBtn4";
            this.gelBtn4.Size = new System.Drawing.Size(80, 50);
            this.gelBtn4.TabIndex = 77;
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
            this.gelBtb9.Location = new System.Drawing.Point(169, 13);
            this.gelBtb9.Name = "gelBtb9";
            this.gelBtb9.Size = new System.Drawing.Size(80, 50);
            this.gelBtb9.TabIndex = 76;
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
            this.gelBtn8.Location = new System.Drawing.Point(88, 13);
            this.gelBtn8.Name = "gelBtn8";
            this.gelBtn8.Size = new System.Drawing.Size(80, 50);
            this.gelBtn8.TabIndex = 75;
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
            this.gelBtn7.Location = new System.Drawing.Point(7, 13);
            this.gelBtn7.Name = "gelBtn7";
            this.gelBtn7.Size = new System.Drawing.Size(80, 50);
            this.gelBtn7.TabIndex = 74;
            this.gelBtn7.Text = "7";
            this.gelBtn7.UseVisualStyleBackColor = true;
            this.gelBtn7.Click += new System.EventHandler(this.gelBtn7_Click);
            // 
            // GroupAssignCashier
            // 
            this.GroupAssignCashier.Controls.Add(this.txtCashierName);
            this.GroupAssignCashier.Controls.Add(this.Label5);
            this.GroupAssignCashier.Controls.Add(this.txtCashierCode);
            this.GroupAssignCashier.Controls.Add(this.Label4);
            this.GroupAssignCashier.Controls.Add(this.txtInitialCash);
            this.GroupAssignCashier.Controls.Add(this.Label3);
            this.GroupAssignCashier.Controls.Add(this.Label2);
            this.GroupAssignCashier.Controls.Add(this.txtDateTimeIN);
            this.GroupAssignCashier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GroupAssignCashier.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GroupAssignCashier.Location = new System.Drawing.Point(238, 275);
            this.GroupAssignCashier.Name = "GroupAssignCashier";
            this.GroupAssignCashier.Size = new System.Drawing.Size(296, 133);
            this.GroupAssignCashier.TabIndex = 135;
            this.GroupAssignCashier.TabStop = false;
            this.GroupAssignCashier.Text = "Cashier Info";
            // 
            // txtCashierName
            // 
            this.txtCashierName.BackColor = System.Drawing.Color.White;
            this.txtCashierName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCashierName.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCashierName.Location = new System.Drawing.Point(105, 50);
            this.txtCashierName.Name = "txtCashierName";
            this.txtCashierName.ReadOnly = true;
            this.txtCashierName.Size = new System.Drawing.Size(177, 21);
            this.txtCashierName.TabIndex = 82;
            this.txtCashierName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label5.ForeColor = System.Drawing.Color.Black;
            this.Label5.Location = new System.Drawing.Point(6, 27);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(90, 13);
            this.Label5.TabIndex = 82;
            this.Label5.Text = "Cashier Code:";
            // 
            // txtCashierCode
            // 
            this.txtCashierCode.BackColor = System.Drawing.Color.White;
            this.txtCashierCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCashierCode.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCashierCode.Location = new System.Drawing.Point(105, 22);
            this.txtCashierCode.Name = "txtCashierCode";
            this.txtCashierCode.ReadOnly = true;
            this.txtCashierCode.Size = new System.Drawing.Size(177, 21);
            this.txtCashierCode.TabIndex = 81;
            this.txtCashierCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label4.ForeColor = System.Drawing.Color.Black;
            this.Label4.Location = new System.Drawing.Point(6, 109);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(77, 13);
            this.Label4.TabIndex = 77;
            this.Label4.Text = "Initial Cash:";
            // 
            // txtInitialCash
            // 
            this.txtInitialCash.BackColor = System.Drawing.Color.AliceBlue;
            this.txtInitialCash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtInitialCash.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInitialCash.Location = new System.Drawing.Point(105, 104);
            this.txtInitialCash.MaxLength = 12;
            this.txtInitialCash.Name = "txtInitialCash";
            this.txtInitialCash.ReadOnly = true;
            this.txtInitialCash.Size = new System.Drawing.Size(177, 21);
            this.txtInitialCash.TabIndex = 85;
            this.txtInitialCash.Text = "0.00";
            this.txtInitialCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.Color.Black;
            this.Label3.Location = new System.Drawing.Point(6, 83);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(89, 13);
            this.Label3.TabIndex = 74;
            this.Label3.Text = "Date/Time IN:";
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.Color.Black;
            this.Label2.Location = new System.Drawing.Point(6, 55);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(93, 13);
            this.Label2.TabIndex = 73;
            this.Label2.Text = "Cashier Name:";
            // 
            // txtDateTimeIN
            // 
            this.txtDateTimeIN.BackColor = System.Drawing.Color.White;
            this.txtDateTimeIN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDateTimeIN.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDateTimeIN.Location = new System.Drawing.Point(105, 78);
            this.txtDateTimeIN.Name = "txtDateTimeIN";
            this.txtDateTimeIN.ReadOnly = true;
            this.txtDateTimeIN.Size = new System.Drawing.Size(177, 21);
            this.txtDateTimeIN.TabIndex = 84;
            this.txtDateTimeIN.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // gbTotalBreakDown
            // 
            this.gbTotalBreakDown.AccessibleDescription = "";
            this.gbTotalBreakDown.AutoSize = true;
            this.gbTotalBreakDown.Controls.Add(this.txtTotalCash);
            this.gbTotalBreakDown.Controls.Add(this.Label18);
            this.gbTotalBreakDown.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbTotalBreakDown.Location = new System.Drawing.Point(11, 344);
            this.gbTotalBreakDown.Name = "gbTotalBreakDown";
            this.gbTotalBreakDown.Size = new System.Drawing.Size(221, 64);
            this.gbTotalBreakDown.TabIndex = 146;
            this.gbTotalBreakDown.TabStop = false;
            // 
            // gelBtnCancel
            // 
            this.gelBtnCancel.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gelBtnCancel.ForeColor = System.Drawing.Color.White;
            this.gelBtnCancel.GradientBottom = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(49)))), ((int)(((byte)(68)))));
            this.gelBtnCancel.GradientTop = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(49)))), ((int)(((byte)(68)))));
            this.gelBtnCancel.Location = new System.Drawing.Point(11, 414);
            this.gelBtnCancel.Name = "gelBtnCancel";
            this.gelBtnCancel.Size = new System.Drawing.Size(80, 50);
            this.gelBtnCancel.TabIndex = 148;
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
            this.gelBtnSave.Location = new System.Drawing.Point(456, 414);
            this.gelBtnSave.Name = "gelBtnSave";
            this.gelBtnSave.Size = new System.Drawing.Size(80, 50);
            this.gelBtnSave.TabIndex = 147;
            this.gelBtnSave.Text = "Save";
            this.gelBtnSave.UseVisualStyleBackColor = true;
            this.gelBtnSave.Click += new System.EventHandler(this.gelBtnSave_Click);
            // 
            // frmCashierIN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(548, 472);
            this.ControlBox = false;
            this.Controls.Add(this.gelBtnCancel);
            this.Controls.Add(this.gelBtnSave);
            this.Controls.Add(this.gbTotalBreakDown);
            this.Controls.Add(this.GroupBox4);
            this.Controls.Add(this.GroupAssignCashier);
            this.Controls.Add(this.gbCashDenomination);
            this.Controls.Add(this.Label1);
            this.Name = "frmCashierIN";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cashier IN";
            this.Load += new System.EventHandler(this.frmCashierIN_Load);
            this.GroupBox4.ResumeLayout(false);
            this.GroupAssignCashier.ResumeLayout(false);
            this.GroupAssignCashier.PerformLayout();
            this.gbTotalBreakDown.ResumeLayout(false);
            this.gbTotalBreakDown.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.GroupBox gbCashDenomination;
        internal System.Windows.Forms.Label Label18;
        internal System.Windows.Forms.TextBox txtTotalCash;
        internal System.Windows.Forms.GroupBox GroupBox4;
        internal System.Windows.Forms.GroupBox GroupAssignCashier;
        internal System.Windows.Forms.TextBox txtCashierName;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.TextBox txtCashierCode;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.TextBox txtInitialCash;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.TextBox txtDateTimeIN;
        private Buttons.GelButton gelBtnClear;
        private Buttons.GelButton gelBtn0;
        private Buttons.GelButton gelBtnNext;
        private Buttons.GelButton gelBtn3;
        private Buttons.GelButton gelBtn2;
        private Buttons.GelButton gelBtn1;
        private Buttons.GelButton gelBtn6;
        private Buttons.GelButton gelBtn5;
        private Buttons.GelButton gelBtn4;
        private Buttons.GelButton gelBtb9;
        private Buttons.GelButton gelBtn8;
        private Buttons.GelButton gelBtn7;
        internal System.Windows.Forms.GroupBox gbTotalBreakDown;
        private Buttons.GelButton gelBtnSave;
        private Buttons.GelButton gelBtnCancel;
    }
}