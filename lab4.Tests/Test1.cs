using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using lab4;

namespace lab4.Tests
{
    [TestClass]
    public class BookstoreTests
    {
        
        [TestMethod]
        public void TestPolymorphism_GetInfo_Method()
        {
           
            Book[] books = new Book[]
            {
                new Book { Title = "Generic Book", Author = "John Smith" },
                new Magazine { Title = "Tech Weekly", Author = "Jane Doe", IssueNumber = 12 },
                new Ebook { Title = "Learn C#", Author = "Mark Jones", FileSizeMB = 5 }
            };

            Assert.AreEqual("Generic Book by John Smith", books[0].GetInfo());
            Assert.AreEqual("Tech Weekly - Issue: 12", books[1].GetInfo());
            Assert.AreEqual("Learn C# (Ebook, 5MB)", books[2].GetInfo());
        }

        [TestMethod]
        public void TestInvalidMagazineCreation()
        {
            try
            {
                
                Magazine magazine = new Magazine { Title = "Invalid", Author = "Jane Doe", IssueNumber = -1 };

               
                Assert.Fail("An ArgumentException should have been thrown for a negative issue number.");
            }
            catch (ArgumentException)
            {
                
            }
        }

      

        [TestMethod]
        public void TestBookCreation_EmptyTitle_ThrowsException()
        {
            try
            {
              
                Book book = new Book { Title = "", Author = "Anonymous" };

                Assert.Fail("An ArgumentException should have been thrown for an empty title.");
            }
            catch (ArgumentException)
            {
                
            }
        }

        [TestMethod]
        public void TestTextbook_EmptySubject_ThrowsException()
        {
            try
            {
                
                Textbook textbook = new Textbook { Title = "Physics 101", Author = "Dr. Alice", Subject = "   " };

                Assert.Fail("An ArgumentException should have been thrown for an empty subject.");
            }
            catch (ArgumentException)
            {
                
            }
        }
    }
}