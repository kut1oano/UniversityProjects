using Microsoft.AspNetCore.Mvc;
using u24892272_INF272_Prac6.Models;
using System.Linq;

namespace u24892272_INF272_Prac6.Controllers
{
    public class BookController : Controller
    {
        private List<Book> GetBooks()
        {
            return new List<Book>()
            {
                new Book()
                {
                    BookID = 101,
                    Title = "Harry Potter and the Philosopher's Stone",
                    Author = "J.K Rowling",
                    Genre = "Fantasy",
                    Rating = 4.9
                },
                
                new Book()
                {
                    BookID = 102,
                    Title = "The Alchemist",
                    Author = "Paulo Coelho",
                    Genre = "Fiction",
                    Rating = 4.7
                },
                
                new Book()
                {
                    BookID = 103,
                    Title = "The Hobbit",
                    Author = "J.R.R. Tolkein",
                    Genre = "Fantasy",
                    Rating = 4.9
                },

                new Book()
                {
                    BookID = 104,
                    Title = "To Kill A Mockingbird",
                    Author = "Harper Lee",
                    Genre = "Classic",
                    Rating = 4.8
                },

                new Book()
                {
                    BookID = 105,
                    Title = "The Fault in Our Stars",
                    Author = "John Green",
                    Genre = "Romance",
                    Rating = 4.5
                },
                new Book()
                {
                    BookID = 106,
                    Title = "Atomic Habits",
                    Author = "James Clear",
                    Genre = "Self-Help",
                    Rating = 4.8
                }
            };
        }

        public IActionResult Index()
        {
            var books = GetBooks();
            
            return View(books);
        }

        public IActionResult Fantasy()
        {
            var books = GetBooks()
                        .Where(b => b.Genre == "Fantasy")
                        .ToList();

            return View(books);
        }

        public IActionResult Rating()
        {
            var books = GetBooks()
                        .OrderByDescending(b => b.Rating)
                        .ToList();

            return View(books);
        }

        public IActionResult Summary()
        {
            var books = GetBooks();

            ViewBag.TotalBooks = books.Count;
            ViewBag.HighestRating = books.Max(b => b.Rating);

            return View();
        }
    }
}
