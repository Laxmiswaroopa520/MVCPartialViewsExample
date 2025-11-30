using LibraryApiDemoIActionResultApi.Data;
using LibraryApiDemoIActionResultApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApiDemoIActionResultApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        // GET: api/books
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(BookRepository.Books);
        }

        // GET: api/books/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = BookRepository.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();
            return Ok(book);        //200
        }

        // POST: api/books
        [HttpPost]
        public IActionResult Create([FromBody] Book book)
        {
            if (book == null || string.IsNullOrEmpty(book.Title))
                return BadRequest("Book data is invalid.");

            book.Id = BookRepository.Books.Max(b => b.Id) + 1;
            BookRepository.Books.Add(book);

            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);        //201
        }

        // PUT: api/books/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Book updatedBook)
        {
            var book = BookRepository.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();          //404

            if (updatedBook == null || string.IsNullOrEmpty(updatedBook.Title))
                return BadRequest("Book data is invalid.");

            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.Year = updatedBook.Year;

            return NoContent();
        }

        // DELETE: api/books/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var book = BookRepository.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();

            BookRepository.Books.Remove(book);
            return NoContent();
        }

        // GET: api/books/download
        [HttpGet("download")]
        public IActionResult Download()
        {
            var csv = "Id,Title,Author,Year\n" +
                      string.Join("\n", BookRepository.Books.Select(b => $"{b.Id},{b.Title},{b.Author},{b.Year}"));

            var bytes = System.Text.Encoding.UTF8.GetBytes(csv);
            return File(bytes, "text/csv", "books.csv");
        }
    }
}
