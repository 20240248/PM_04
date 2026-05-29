namespace PM_04
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnCalcNetPay = new Button();
            btnReset = new Button();
            btnExit = new Button();
            txtName = new TextBox();
            txtHoursWorked = new TextBox();
            txtNumOfDependants = new TextBox();
            txtGrossPay = new TextBox();
            label5 = new Label();
            label6 = new Label();
            txtNetPay = new TextBox();
            label7 = new Label();
            txtTtoalDeductions = new TextBox();
            label8 = new Label();
            txtMembershipFee = new TextBox();
            label9 = new Label();
            txtUifDeduction = new TextBox();
            label10 = new Label();
            txtPayeDeduction = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(144, 28);
            label1.Name = "label1";
            label1.Size = new Size(276, 31);
            label1.TabIndex = 0;
            label1.Text = "Mzanzi Tech Contractors";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(86, 84);
            label2.Name = "label2";
            label2.Size = new Size(155, 25);
            label2.TabIndex = 1;
            label2.Text = "Contractor Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(109, 121);
            label3.Name = "label3";
            label3.Size = new Size(132, 25);
            label3.TabIndex = 2;
            label3.Text = "Hours Worked";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(29, 158);
            label4.Name = "label4";
            label4.Size = new Size(212, 25);
            label4.TabIndex = 3;
            label4.Text = "Number Of Dependants";
            // 
            // btnCalcNetPay
            // 
            btnCalcNetPay.Location = new Point(29, 241);
            btnCalcNetPay.Name = "btnCalcNetPay";
            btnCalcNetPay.Size = new Size(156, 39);
            btnCalcNetPay.TabIndex = 4;
            btnCalcNetPay.Text = "Calculate Net Pay";
            btnCalcNetPay.UseVisualStyleBackColor = true;
            btnCalcNetPay.Click += btnCalcNetPay_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(191, 241);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(156, 39);
            btnReset.TabIndex = 5;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(353, 241);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(156, 39);
            btnExit.TabIndex = 6;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(295, 81);
            txtName.Name = "txtName";
            txtName.Size = new Size(214, 31);
            txtName.TabIndex = 7;
            // 
            // txtHoursWorked
            // 
            txtHoursWorked.Location = new Point(295, 118);
            txtHoursWorked.Name = "txtHoursWorked";
            txtHoursWorked.Size = new Size(214, 31);
            txtHoursWorked.TabIndex = 8;
            // 
            // txtNumOfDependants
            // 
            txtNumOfDependants.Location = new Point(295, 155);
            txtNumOfDependants.Name = "txtNumOfDependants";
            txtNumOfDependants.Size = new Size(214, 31);
            txtNumOfDependants.TabIndex = 9;
            // 
            // txtGrossPay
            // 
            txtGrossPay.Location = new Point(759, 64);
            txtGrossPay.Name = "txtGrossPay";
            txtGrossPay.Size = new Size(168, 31);
            txtGrossPay.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(598, 67);
            label5.Name = "label5";
            label5.Size = new Size(96, 25);
            label5.TabIndex = 11;
            label5.Text = "Gross Pay:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(598, 252);
            label6.Name = "label6";
            label6.Size = new Size(80, 25);
            label6.TabIndex = 13;
            label6.Text = "Net Pay:";
            // 
            // txtNetPay
            // 
            txtNetPay.Location = new Point(759, 249);
            txtNetPay.Name = "txtNetPay";
            txtNetPay.Size = new Size(168, 31);
            txtNetPay.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ControlLightLight;
            label7.Location = new Point(598, 215);
            label7.Name = "label7";
            label7.Size = new Size(156, 25);
            label7.TabIndex = 15;
            label7.Text = "Total Deductions:";
            // 
            // txtTtoalDeductions
            // 
            txtTtoalDeductions.Location = new Point(759, 212);
            txtTtoalDeductions.Name = "txtTtoalDeductions";
            txtTtoalDeductions.Size = new Size(168, 31);
            txtTtoalDeductions.TabIndex = 14;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ControlLightLight;
            label8.Location = new Point(598, 178);
            label8.Name = "label8";
            label8.Size = new Size(152, 25);
            label8.TabIndex = 17;
            label8.Text = "Membership fee:";
            // 
            // txtMembershipFee
            // 
            txtMembershipFee.Location = new Point(759, 175);
            txtMembershipFee.Name = "txtMembershipFee";
            txtMembershipFee.Size = new Size(168, 31);
            txtMembershipFee.TabIndex = 16;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ControlLightLight;
            label9.Location = new Point(598, 141);
            label9.Name = "label9";
            label9.Size = new Size(135, 25);
            label9.TabIndex = 19;
            label9.Text = "UIF Deduction:";
            // 
            // txtUifDeduction
            // 
            txtUifDeduction.Location = new Point(759, 138);
            txtUifDeduction.Name = "txtUifDeduction";
            txtUifDeduction.Size = new Size(168, 31);
            txtUifDeduction.TabIndex = 18;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ControlLightLight;
            label10.Location = new Point(598, 104);
            label10.Name = "label10";
            label10.Size = new Size(148, 25);
            label10.TabIndex = 21;
            label10.Text = "PAYE Deduction:";
            // 
            // txtPayeDeduction
            // 
            txtPayeDeduction.Location = new Point(759, 101);
            txtPayeDeduction.Name = "txtPayeDeduction";
            txtPayeDeduction.Size = new Size(168, 31);
            txtPayeDeduction.TabIndex = 20;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Blue;
            ClientSize = new Size(993, 363);
            Controls.Add(label10);
            Controls.Add(txtPayeDeduction);
            Controls.Add(label9);
            Controls.Add(txtUifDeduction);
            Controls.Add(label8);
            Controls.Add(txtMembershipFee);
            Controls.Add(label7);
            Controls.Add(txtTtoalDeductions);
            Controls.Add(label6);
            Controls.Add(txtNetPay);
            Controls.Add(label5);
            Controls.Add(txtGrossPay);
            Controls.Add(txtNumOfDependants);
            Controls.Add(txtHoursWorked);
            Controls.Add(txtName);
            Controls.Add(btnExit);
            Controls.Add(btnReset);
            Controls.Add(btnCalcNetPay);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnCalcNetPay;
        private Button btnReset;
        private Button btnExit;
        private TextBox txtName;
        private TextBox txtHoursWorked;
        private TextBox txtNumOfDependants;
        private TextBox txtGrossPay;
        private Label label5;
        private Label label6;
        private TextBox txtNetPay;
        private Label label7;
        private TextBox txtTtoalDeductions;
        private Label label8;
        private TextBox txtMembershipFee;
        private Label label9;
        private TextBox txtUifDeduction;
        private Label label10;
        private TextBox txtPayeDeduction;
    }
}
