using System;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace lab4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
    }

    public class Book
    {
        private string _title;
        public string Author { get; set; }

        public string Title
        {
            get => _title;
            set
            {
                // Task 3
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title cannot be empty.");
                _title = value;
            }
        }
        public virtual string GetInfo()
        {
            return $"{Title} by {Author}";
        }
    }

    public class Magazine : Book
    {
        private int _issueNumber;

        public int IssueNumber
        {
            get => _issueNumber;
            set
            {
                // Task 2 & 3
                if (value < 0)
                    throw new ArgumentException("Issue number cannot be negative.");
                _issueNumber = value;
            }
        }

        public override string GetInfo()
        {
            return $"{Title} - Issue: {IssueNumber}";
        }
    }

    public class Ebook : Book
    {
        public double FileSizeMB { get; set; }

        public override string GetInfo()
        {
            
            return $"{Title} (Ebook, {FileSizeMB}MB)";
        }
    }

    public class Textbook : Book
    {
        private string _subject;

        public string Subject
        {
            get => _subject;
            set
            {
                // Task 3
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Subject cannot be empty.");
                _subject = value;
            }
        }

        public override string GetInfo()
        {
            return $"{Title} (Textbook) - Subject: {Subject} by {Author}";
        }
    }

    public class AudioBook : Book
    {
        public string Narrator { get; set; }
        public int DurationHours { get; set; }

        public override string GetInfo()
        {
            return $"{Title} (AudioBook) narrated by {Narrator} [Duration: {DurationHours} hrs] - Author: {Author}";
        }
    }
}