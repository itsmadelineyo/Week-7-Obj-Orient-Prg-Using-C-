namespace Week_7_Project
{
    partial class frmRealID
    {
        // ... (existing code)

        private void InitializeComponent()
        {
            txtLeftOperand = new TextBox();
            txtRightOperand = new TextBox();
            lblResult = new Label();
            btnAdd = new Button();
            btnSubtract = new Button();
            btnMultiply = new Button();
            btnExit = new Button();
            btnDivide = new Button();
            btnModulus = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // txtLeftOperand
            // 
            txtLeftOperand.BackColor = Color.LightYellow;
            txtLeftOperand.Location = new Point(55, 98);
            txtLeftOperand.Name = "txtLeftOperand";
            txtLeftOperand.Size = new Size(240, 30);
            txtLeftOperand.TabIndex = 1;
            txtLeftOperand.TextAlign = HorizontalAlignment.Center;
            // 
            // txtRightOperand
            // 
            txtRightOperand.BackColor = Color.LightYellow;
            txtRightOperand.Location = new Point(544, 98);
            txtRightOperand.Name = "txtRightOperand";
            txtRightOperand.Size = new Size(240, 30);
            txtRightOperand.TabIndex = 2;
            txtRightOperand.TextAlign = HorizontalAlignment.Center;
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.LightYellow;
            lblResult.Location = new Point(296, 137);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(241, 109);
            lblResult.TabIndex = 2;
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(55, 268);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(123, 30);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "&Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSubtract
            // 
            btnSubtract.Location = new Point(267, 268);
            btnSubtract.Name = "btnSubtract";
            btnSubtract.Size = new Size(123, 30);
            btnSubtract.TabIndex = 4;
            btnSubtract.Text = "&Subtract";
            btnSubtract.UseVisualStyleBackColor = true;
            btnSubtract.Click += btnSubtract_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.Location = new Point(462, 268);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(123, 30);
            btnMultiply.TabIndex = 5;
            btnMultiply.Text = "&Multiply";
            btnMultiply.UseVisualStyleBackColor = true;
            btnMultiply.Click += btnMultiply_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(544, 346);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(123, 30);
            btnExit.TabIndex = 9;
            btnExit.Text = "&Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnDivide
            // 
            btnDivide.Location = new Point(661, 268);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(123, 30);
            btnDivide.TabIndex = 6;
            btnDivide.Text = "&Divide";
            btnDivide.UseVisualStyleBackColor = true;
            btnDivide.Click += btnDivide_Click;
            // 
            // btnModulus
            // 
            btnModulus.Location = new Point(172, 346);
            btnModulus.Name = "btnModulus";
            btnModulus.Size = new Size(123, 30);
            btnModulus.TabIndex = 7;
            btnModulus.Text = "M&odulus";
            btnModulus.UseVisualStyleBackColor = true;
            btnModulus.Click += btnModulus_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(359, 346);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(123, 30);
            btnClear.TabIndex = 8;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // frmRealID
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGoldenrod;
            ClientSize = new Size(887, 532);
            Controls.Add(btnClear);
            Controls.Add(btnModulus);
            Controls.Add(btnDivide);
            Controls.Add(btnExit);
            Controls.Add(btnMultiply);
            Controls.Add(btnSubtract);
            Controls.Add(btnAdd);
            Controls.Add(lblResult);
            Controls.Add(txtRightOperand);
            Controls.Add(txtLeftOperand);
            Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "frmRealID";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Valid ID Required";
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox txtLeftOperand;
        private System.Windows.Forms.TextBox txtRightOperand;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSubtract;
        private System.Windows.Forms.Button btnMultiply;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnDivide;
        private System.Windows.Forms.Button btnModulus;
        private System.Windows.Forms.Button btnClear;
    }
}