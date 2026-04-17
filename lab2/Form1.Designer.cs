namespace lab2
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
            txtInput = new TextBox();
            button1 = new Button();
            lblResult = new Label();
            txtArrayInput = new TextBox();
            btnCalculateSum = new Button();
            lblSumResult = new Label();
            lblPowerResult = new Label();
            btnCalculateRecursivePower = new Button();
            txtBaseInput = new TextBox();
            lblFibonacciResult = new Label();
            btnCalculateFibonacciSequence = new Button();
            txtFibonacciInput = new TextBox();
            txtExponentInput = new TextBox();
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Location = new Point(170, 36);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(307, 23);
            txtInput.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(69, 35);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "Calculate";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnCalculateFactorial_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(170, 84);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(45, 15);
            lblResult.TabIndex = 2;
            lblResult.Text = "Result: ";
            // 
            // txtArrayInput
            // 
            txtArrayInput.Location = new Point(170, 139);
            txtArrayInput.Name = "txtArrayInput";
            txtArrayInput.Size = new Size(307, 23);
            txtArrayInput.TabIndex = 3;
            // 
            // btnCalculateSum
            // 
            btnCalculateSum.Location = new Point(69, 139);
            btnCalculateSum.Name = "btnCalculateSum";
            btnCalculateSum.Size = new Size(75, 23);
            btnCalculateSum.TabIndex = 4;
            btnCalculateSum.Text = "Calculate";
            btnCalculateSum.UseVisualStyleBackColor = true;
            btnCalculateSum.Click += btnCalculateSum_Click;
            // 
            // lblSumResult
            // 
            lblSumResult.AutoSize = true;
            lblSumResult.Location = new Point(170, 198);
            lblSumResult.Name = "lblSumResult";
            lblSumResult.Size = new Size(38, 15);
            lblSumResult.TabIndex = 5;
            lblSumResult.Text = "label1";
            // 
            // lblPowerResult
            // 
            lblPowerResult.AutoSize = true;
            lblPowerResult.Location = new Point(170, 412);
            lblPowerResult.Name = "lblPowerResult";
            lblPowerResult.Size = new Size(38, 15);
            lblPowerResult.TabIndex = 11;
            lblPowerResult.Text = "label1";
            // 
            // btnCalculateRecursivePower
            // 
            btnCalculateRecursivePower.Location = new Point(69, 346);
            btnCalculateRecursivePower.Name = "btnCalculateRecursivePower";
            btnCalculateRecursivePower.Size = new Size(75, 23);
            btnCalculateRecursivePower.TabIndex = 10;
            btnCalculateRecursivePower.Text = "Calculate";
            btnCalculateRecursivePower.UseVisualStyleBackColor = true;
            btnCalculateRecursivePower.Click += btnCalculateRecursivePower_Click;
            // 
            // txtBaseInput
            // 
            txtBaseInput.Location = new Point(170, 346);
            txtBaseInput.Name = "txtBaseInput";
            txtBaseInput.Size = new Size(307, 23);
            txtBaseInput.TabIndex = 9;
            // 
            // lblFibonacciResult
            // 
            lblFibonacciResult.AutoSize = true;
            lblFibonacciResult.Location = new Point(170, 291);
            lblFibonacciResult.Name = "lblFibonacciResult";
            lblFibonacciResult.Size = new Size(45, 15);
            lblFibonacciResult.TabIndex = 8;
            lblFibonacciResult.Text = "Result: ";
            // 
            // btnCalculateFibonacciSequence
            // 
            btnCalculateFibonacciSequence.Location = new Point(69, 242);
            btnCalculateFibonacciSequence.Name = "btnCalculateFibonacciSequence";
            btnCalculateFibonacciSequence.Size = new Size(75, 23);
            btnCalculateFibonacciSequence.TabIndex = 7;
            btnCalculateFibonacciSequence.Text = "Calculate";
            btnCalculateFibonacciSequence.UseVisualStyleBackColor = true;
            btnCalculateFibonacciSequence.Click += btnCalculateFibonacciSequence_Click;
            // 
            // txtFibonacciInput
            // 
            txtFibonacciInput.Location = new Point(170, 243);
            txtFibonacciInput.Name = "txtFibonacciInput";
            txtFibonacciInput.Size = new Size(307, 23);
            txtFibonacciInput.TabIndex = 6;
            // 
            // txtExponentInput
            // 
            txtExponentInput.Location = new Point(170, 375);
            txtExponentInput.Name = "txtExponentInput";
            txtExponentInput.Size = new Size(307, 23);
            txtExponentInput.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 491);
            Controls.Add(txtExponentInput);
            Controls.Add(lblPowerResult);
            Controls.Add(btnCalculateRecursivePower);
            Controls.Add(txtBaseInput);
            Controls.Add(lblFibonacciResult);
            Controls.Add(btnCalculateFibonacciSequence);
            Controls.Add(txtFibonacciInput);
            Controls.Add(lblSumResult);
            Controls.Add(btnCalculateSum);
            Controls.Add(txtArrayInput);
            Controls.Add(lblResult);
            Controls.Add(button1);
            Controls.Add(txtInput);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtInput;
        private Button button1;
        private Label lblResult;
        private TextBox txtArrayInput;
        private Button btnCalculateSum;
        private Label lblSumResult;
        private Label lblPowerResult;
        private Button btnCalculateRecursivePower;
        private TextBox txtBaseInput;
        private Label lblFibonacciResult;
        private Button btnCalculateFibonacciSequence;
        private TextBox txtFibonacciInput;
        private TextBox txtExponentInput;
    }
}
