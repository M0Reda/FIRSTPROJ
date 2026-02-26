using Microsoft.AspNetCore.Mvc;
using FirstProject.Models;
using FirstProject.Interfaces;

namespace FirstProject.Controllers
{
    public class BooksController : Controller 
    {
        // We'll keep the static list for now so you don't lose data on restart,
        // but notice how we use the Interface name if we were doing real DI.
        private static List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald" },
            new Book { Id = 2, Title = "1984", Author = "George Orwell" }
        };

        // --- VIEW ENDPOINT ---
        [HttpGet("/Books")] 
        public IActionResult Index()
        {
            return View(_books); 
        }

        // --- API ENDPOINTS (Postman) ---

        [HttpGet("api/books")] 
        public IActionResult GetAll() => Ok(_books);

        [HttpGet("api/books/{id}")] 
        public IActionResult GetById(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            return book == null ? NotFound() : Ok(book);
        }

        [HttpPost("api/books")] 
        public IActionResult Create([FromBody] Book newBook)
        {
            if (newBook == null)
            {
                return BadRequest("Invalid book data.");
            }

            // Simple logic to handle ID generation if Postman sends 0
            if (newBook.Id == 0) 
            {
                newBook.Id = _books.Max(b => b.Id) + 1;
            }

            _books.Add(newBook);
            
            // For Postman, this returns the correct 201 Created status
            return CreatedAtAction(nameof(GetById), new { id = newBook.Id }, newBook);
        }
    }
}