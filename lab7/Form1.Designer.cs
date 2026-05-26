namespace lab7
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
            txtAuthorName = new TextBox();
            txtBookTitle = new TextBox();
            button1 = new Button();
            button2 = new Button();
            listBoxBooks = new ListBox();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            label1 = new Label();
            label2 = new Label();
            lblPageNumber = new Label();
            SuspendLayout();
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(12, 37);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.Size = new Size(279, 23);
            txtAuthorName.TabIndex = 0;
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(334, 37);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.Size = new Size(269, 23);
            txtBookTitle.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(637, 37);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnAddBook_Click;
            // 
            // button2
            // 
            button2.Location = new Point(718, 37);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 3;
            button2.Text = "Search";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnSearch_Click;
            // 
            // listBoxBooks
            // 
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.ItemHeight = 15;
            listBoxBooks.Location = new Point(26, 94);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(747, 274);
            listBoxBooks.TabIndex = 4;
            // 
            // button3
            // 
            button3.Location = new Point(26, 396);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 5;
            button3.TabStop = false;
            button3.Text = "Prev. Page";
            button3.UseVisualStyleBackColor = true;
            button3.Click += btnPreviousPage_Click;
            // 
            // button4
            // 
            button4.Location = new Point(112, 396);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 6;
            button4.Text = "Next Page";
            button4.UseVisualStyleBackColor = true;
            button4.Click += btnNextPage_Click;
            // 
            // button5
            // 
            button5.Location = new Point(612, 396);
            button5.Name = "button5";
            button5.Size = new Size(75, 23);
            button5.TabIndex = 7;
            button5.Text = "Import";
            button5.UseVisualStyleBackColor = true;
            button5.Click += btnImportBooks_Click;
            // 
            // button6
            // 
            button6.Location = new Point(698, 396);
            button6.Name = "button6";
            button6.Size = new Size(75, 23);
            button6.TabIndex = 8;
            button6.Text = "Export";
            button6.UseVisualStyleBackColor = true;
            button6.Click += btnExportBooks_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(79, 15);
            label1.TabIndex = 9;
            label1.Text = "Author Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(334, 9);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 10;
            label2.Text = "Book Title";
            // 
            // lblPageNumber
            // 
            lblPageNumber.AutoSize = true;
            lblPageNumber.Location = new Point(387, 400);
            lblPageNumber.Name = "lblPageNumber";
            lblPageNumber.Size = new Size(42, 15);
            lblPageNumber.TabIndex = 11;
            lblPageNumber.Text = "Page 1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(lblPageNumber);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(listBoxBooks);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtBookTitle);
            Controls.Add(txtAuthorName);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAuthorName;
        private TextBox txtBookTitle;
        private Button button1;
        private Button button2;
        private ListBox listBoxBooks;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Label label1;
        private Label label2;
        private Label lblPageNumber;
    }
}
