using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        public class Author
        {
            public int AuthorID { get; set; }
            public string Name { get; set; }
            public virtual ICollection<Book> Books { get; set; }
        }

        public class Book
        {
            public int BookID { get; set; }
            public string Title { get; set; }
            public int AuthorID { get; set; }
            public virtual Author Author { get; set; }
        }

        public void AddAuthorwithBook(string authorName, string bookTitle)
        {
            using (var context = new BookstoreContext())
            {
                var author = new Author { Name = authorName };
                var book = new Book { Title = bookTitle, Author = author };

                context.Authors.Add(author);
                context.Books.Add(book);
                context.SaveChanges();
            }
        }


        public List<string> GetBooksWithAuthors()
        {
            using (var context = new BookstoreContext())
            {
                var booksWithAuthors = context.Books
                    .Include(b => b.Author)
                    .Select(b => $"{b.BookID}: {b.Title} by {b.Author.Name}")
                    .ToList();

                return booksWithAuthors;
            }
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAuthorName.Text) || string.IsNullOrWhiteSpace(txtBookTitle.Text))
            {
                MessageBox.Show("Please provide both an author name and a book title.");
                return;
            }

            AddAuthorwithBook(txtAuthorName.Text, txtBookTitle.Text);
            MessageBox.Show("Author and Book added successfully!");

            txtAuthorName.Clear();
            txtBookTitle.Clear();
        }

        private void btnShowBooks_Click(object sender, EventArgs e)
        {
            var booksList = GetBooksWithAuthors();

            listBoxBooks.DataSource = null;
            listBoxBooks.DataSource = booksList;
        }

        //Task6
        public void UpdateBookAndAuthor(int bookId, string newTitle, string newAuthorName)
        {
            using (var context = new BookstoreContext())
            {
                var book = context.Books
                    .Include(b => b.Author)
                    .FirstOrDefault(b => b.BookID == bookId);

                if (book != null)
                {
                    book.Title = newTitle;
                    book.Author.Name = newAuthorName;

                    context.SaveChanges();
                }
                else
                {
                    MessageBox.Show("Book ID not found in the database.");
                }
            }
        }

        //Task7
        public void DeleteBook(int bookId)
        {
            using (var context = new BookstoreContext())
            {
                var book = context.Books.FirstOrDefault(b => b.BookID == bookId);

                if (book != null)
                {
                    context.Books.Remove(book);
                    context.SaveChanges();
                    MessageBox.Show("Book deleted successfully!");
                }
                else
                {
                    MessageBox.Show("Book ID not found in database.");
                }
            }
        }

        //Task7
        public List<string> SearchBooksByAuthor(string authorName)
        {
            using (var context = new BookstoreContext())
            {
                return context.Books
                    .Include(b => b.Author)
                    .Where(b => b.Author.Name.Contains(authorName))
                    .Select(b => $"{b.BookID}: {b.Title} by {b.Author.Name}")
                    .ToList();
            }
        }

        //Task6
        private void btnUpdateBook_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtBookID.Text, out int bookId))
            {
                UpdateBookAndAuthor(bookId, txtBookTitle.Text, txtAuthorName.Text);
                MessageBox.Show("Book and Author updated successfully!");


                btnShowBooks_Click(sender, e);
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric Book ID to execute an update.");
            }
        }

        //Task 7
        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtBookID.Text, out int bookId))
            {
                DeleteBook(bookId);
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric Book ID to delete.");
            }
        }

        //Task7
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string query = txtAuthorName.Text;
            if (!string.IsNullOrWhiteSpace(query))
            {
                var results = SearchBooksByAuthor(query);
                listBoxBooks.DataSource = null;
                listBoxBooks.DataSource = results;
            }
            else
            {
                MessageBox.Show("Please enter an author name to search.");
            }
        }
    }
}