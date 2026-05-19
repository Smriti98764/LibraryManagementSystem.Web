using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Web.Models;
using LibraryManagementSystem.Web.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagementSystem.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BookController : Controller
    {
        private readonly IBookRepository _bookRepository;

        public BookController(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _bookRepository.GetAllBooksAsync();
            return View(books);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Authors = await _bookRepository.GetAllAuthorsAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Book book)
        {
            if (ModelState.IsValid)
            {
                book.AvailableQuantity = book.Quantity;
                await _bookRepository.AddBookAsync(book);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Authors = await _bookRepository.GetAllAuthorsAsync();
            return View(book);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _bookRepository.GetBookByIdAsync(id);
            if (book == null) return NotFound();
            ViewBag.Authors = await _bookRepository.GetAllAuthorsAsync();
            return View(book);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Book book)
        {
            if (ModelState.IsValid)
            {
                await _bookRepository.UpdateBookAsync(book);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Authors = await _bookRepository.GetAllAuthorsAsync();
            return View(book);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _bookRepository.DeleteBookAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
