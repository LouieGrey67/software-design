using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static lab6.BookDbContext;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public async Task<List<string>> GetBooksAsync(IProgress<int> progress)
        {
            using (var context = new BookstoreContext())
            {

                progress?.Report(20);
                await Task.Delay(400);

                progress?.Report(50);
                var books = await context.Books
                    .Include(b => b.Author)
                    .Select(b => $"{b.BookID}: {b.Title} by {b.Author.Name}")
                    .ToListAsync();

                await Task.Delay(400);
                progress?.Report(100);

                return books;
            }
        }

        private async void btnFetchBooks_Click(object sender, EventArgs e)
        {
            progressBar1.Value = 0;


            var progress = new Progress<int>(value => progressBar1.Value = value);

            var books = await GetBooksAsync(progress);

            listBoxBooks.DataSource = null;
            listBoxBooks.DataSource = books;
        }
        public async Task SaveBookAsync(string bookTitle, string authorName)
        {
            using (var context = new BookstoreContext())
            {
                var author = new Author { Name = authorName };
                var book = new Book { Title = bookTitle, Author = author };

                context.Authors.Add(author);
                context.Books.Add(book);


                await context.SaveChangesAsync();
            }
        }

        private async void btnAddBook_Click(object sender, EventArgs e)
        {
            string authorName = txtAuthorName.Text;
            string bookTitle = txtBookTitle.Text;

            if (string.IsNullOrWhiteSpace(authorName) || string.IsNullOrWhiteSpace(bookTitle))
            {
                MessageBox.Show("Please fill out both Title and Author fields.");
                return;
            }

            await SaveBookAsync(bookTitle, authorName);
            MessageBox.Show("Book and Author saved successfully asynchronously!");

            txtAuthorName.Clear();
            txtBookTitle.Clear();
            btnFetchBooks_Click(sender, e);
        }

        public async Task UpdateBookAsync(int bookId, string newTitle, string newAuthorName)
        {
            using (var context = new BookstoreContext())
            {
                var book = await context.Books
                    .Include(b => b.Author)
                    .FirstOrDefaultAsync(b => b.BookID == bookId);

                if (book != null)
                {
                    book.Title = newTitle;
                    book.Author.Name = newAuthorName;
                    await context.SaveChangesAsync();
                    MessageBox.Show("Book updated successfully!");
                }
                else
                {
                    MessageBox.Show("Book ID not found.");
                }
            }
        }

        private async void btnUpdateBook_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtBookID.Text, out int bookId))
            {
                await UpdateBookAsync(bookId, txtBookTitle.Text, txtAuthorName.Text);
                btnFetchBooks_Click(sender, e);
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric Book ID.");
            }
        }

        public async Task DeleteBookAsync(int bookId)
        {
            using (var context = new BookstoreContext())
            {
                var book = await context.Books.FirstOrDefaultAsync(b => b.BookID == bookId);
                if (book != null)
                {
                    context.Books.Remove(book);
                    await context.SaveChangesAsync();
                    MessageBox.Show("Book deleted successfully!");
                }
                else
                {
                    MessageBox.Show("Book ID not found.");
                }
            }
        }

        private async void btnDeleteBook_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtBookID.Text, out int bookId))
            {
                await DeleteBookAsync(bookId);
                btnFetchBooks_Click(sender, e);
            }
            else
            {
                MessageBox.Show("Please provide a valid numeric Book ID to delete.");
            }
        }

        public async Task<List<string>> SearchBooksAsync(string titleQuery)
        {
            using (var context = new BookstoreContext())
            {
                return await context.Books
                    .Include(b => b.Author)
                    .Where(b => b.Title.Contains(titleQuery))
                    .Select(b => $"{b.BookID}: {b.Title} by {b.Author.Name}")
                    .ToListAsync();
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {

            string query = txtBookTitle.Text;
            if (!string.IsNullOrWhiteSpace(query))
            {
                var results = await SearchBooksAsync(query);
                listBoxBooks.DataSource = null;
                listBoxBooks.DataSource = results;
            }
            else
            {
                MessageBox.Show("Please enter a book title keyword to search.");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}