namespace lab6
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
            btnFetchBooks = new Button();
            listBoxBooks = new ListBox();
            txtAuthorName = new TextBox();
            txtBookTitle = new TextBox();
            btnAddBook = new Button();
            txtBookID = new TextBox();
            progressBar1 = new ProgressBar();
            btnDeleteBook = new Button();
            btnUpdateBook = new Button();
            btnSearch = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // btnFetchBooks
            // 
            btnFetchBooks.Location = new Point(28, 33);
            btnFetchBooks.Name = "btnFetchBooks";
            btnFetchBooks.Size = new Size(90, 31);
            btnFetchBooks.TabIndex = 0;
            btnFetchBooks.Text = "FETCH";
            btnFetchBooks.UseVisualStyleBackColor = true;
            btnFetchBooks.Click += btnFetchBooks_Click;
            // 
            // listBoxBooks
            // 
            listBoxBooks.FormattingEnabled = true;
            listBoxBooks.ItemHeight = 15;
            listBoxBooks.Location = new Point(28, 81);
            listBoxBooks.Name = "listBoxBooks";
            listBoxBooks.Size = new Size(223, 349);
            listBoxBooks.TabIndex = 1;
            // 
            // txtAuthorName
            // 
            txtAuthorName.Location = new Point(388, 81);
            txtAuthorName.Name = "txtAuthorName";
            txtAuthorName.Size = new Size(206, 23);
            txtAuthorName.TabIndex = 2;
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(388, 110);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.Size = new Size(206, 23);
            txtBookTitle.TabIndex = 3;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(388, 172);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(95, 23);
            btnAddBook.TabIndex = 4;
            btnAddBook.Text = "ADD";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(388, 143);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(206, 23);
            txtBookID.TabIndex = 5;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(388, 270);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(206, 23);
            progressBar1.TabIndex = 6;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.Location = new Point(388, 201);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(95, 23);
            btnDeleteBook.TabIndex = 7;
            btnDeleteBook.Text = "DELETE";
            btnDeleteBook.UseVisualStyleBackColor = true;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.Location = new Point(388, 230);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(95, 23);
            btnUpdateBook.TabIndex = 8;
            btnUpdateBook.Text = "UPDATE";
            btnUpdateBook.UseVisualStyleBackColor = true;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(499, 172);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(95, 23);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(329, 84);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 10;
            label1.Text = "Author";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(329, 113);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 11;
            label2.Text = "Book";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(329, 146);
            label3.Name = "label3";
            label3.Size = new Size(18, 15);
            label3.TabIndex = 12;
            label3.Text = "ID";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(329, 278);
            label4.Name = "label4";
            label4.Size = new Size(52, 15);
            label4.TabIndex = 13;
            label4.Text = "Progress";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSearch);
            Controls.Add(btnUpdateBook);
            Controls.Add(btnDeleteBook);
            Controls.Add(progressBar1);
            Controls.Add(txtBookID);
            Controls.Add(btnAddBook);
            Controls.Add(txtBookTitle);
            Controls.Add(txtAuthorName);
            Controls.Add(listBoxBooks);
            Controls.Add(btnFetchBooks);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnFetchBooks;
        private ListBox listBoxBooks;
        private TextBox txtAuthorName;
        private TextBox txtBookTitle;
        private Button btnAddBook;
        private TextBox txtBookID;
        private ProgressBar progressBar1;
        private Button btnDeleteBook;
        private Button btnUpdateBook;
        private Button btnSearch;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
