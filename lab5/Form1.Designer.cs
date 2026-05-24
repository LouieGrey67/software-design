namespace lab5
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
            listBoxBooks = new ListBox();
            txtAuthorName = new TextBox();
            txtBookTitle = new TextBox();
            button1 = new Button();
            button2 = new Button();
            txtBookID = new TextBox();
            button3 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button4 = new Button();
            button5 = new Button();
            SuspendLayout();
            // 
            // listBoxBooks
            // 
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.ItemHeight = 15;
            listBoxBooks.Location = new Point(23, 158);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(765, 259);
            listBoxBooks.TabIndex = 0;
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(87, 26);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.Size = new Size(324, 23);
            txtAuthorName.TabIndex = 1;
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(87, 55);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.Size = new Size(324, 23);
            txtBookTitle.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(23, 129);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 3;
            button1.Text = "SHOW";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnShowBooks_Click;
            // 
            // button2
            // 
            button2.Location = new Point(441, 29);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 4;
            button2.Text = "ADD";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnAddBook_Click;
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(87, 84);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(324, 23);
            txtBookID.TabIndex = 5;
            // 
            // button3
            // 
            button3.Location = new Point(104, 129);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 6;
            button3.Text = "UPDATE";
            button3.UseVisualStyleBackColor = true;
            button3.Click += btnUpdateBook_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(4, 58);
            label1.Name = "label1";
            label1.Size = new Size(72, 15);
            label1.TabIndex = 7;
            label1.Text = "Book Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(4, 29);
            label2.Name = "label2";
            label2.Size = new Size(77, 15);
            label2.TabIndex = 8;
            label2.Text = "Book Author:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(4, 87);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 9;
            label3.Text = "Book ID:";
            // 
            // button4
            // 
            button4.Location = new Point(441, 58);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 10;
            button4.Text = "DELETE";
            button4.UseVisualStyleBackColor = true;
            button4.Click += btnDeleteBook_Click;
            // 
            // button5
            // 
            button5.Location = new Point(441, 87);
            button5.Name = "button5";
            button5.Size = new Size(75, 23);
            button5.TabIndex = 11;
            button5.Text = "SEARCH";
            button5.UseVisualStyleBackColor = true;
            button5.Click += btnSearch_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(txtBookID);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtBookTitle);
            Controls.Add(txtAuthorName);
            Controls.Add(listBoxBooks);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxBooks;
        private TextBox txtAuthorName;
        private TextBox txtBookTitle;
        private Button button1;
        private Button button2;
        private TextBox txtBookID;
        private Button button3;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button4;
        private Button button5;
    }
}
