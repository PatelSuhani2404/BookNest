using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers
{
    public class BorrowController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public BorrowController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> BorrowBook(int bookId)
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var book = await _context.Books.FindAsync(bookId);

            if (book == null)
            {
                return NotFound();
            }

            if (book.AvailableCopies <= 0)
            {
                return RedirectToAction("Index", "Books");
            }

            // 🔴 CHECK IF USER ALREADY BORROWED THIS BOOK
            var alreadyBorrowed = await _context.Borrows
                .FirstOrDefaultAsync(b => b.BookId == bookId && b.UserId == userId);

            if (alreadyBorrowed != null)
            {
                return RedirectToAction("MyBooks");
            }

            var borrow = new Borrow
            {
                BookId = bookId,
                UserId = userId,
                BorrowDate = DateTime.Now
            };

            book.AvailableCopies--;

            _context.Borrows.Add(borrow);

            await _context.SaveChangesAsync();

            return RedirectToAction("MyBooks");
        }

        public async Task<IActionResult> MyBooks()
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var books = await _context.Borrows
                .Where(b => b.UserId == userId)
                .Include(b => b.Book)
                .ToListAsync();

            return View(books);
        }

        public async Task<IActionResult> ReturnBook(int id)
        {
            var borrow = await _context.Borrows
                .Include(b => b.Book)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (borrow == null)
            {
                return NotFound();
            }

            borrow.Book.AvailableCopies++;

            _context.Borrows.Remove(borrow);

            await _context.SaveChangesAsync();

            return RedirectToAction("MyBooks");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> BorrowRecords()
        {
            var records = await _context.Borrows
            .Include(b => b.Book)
            .ToListAsync();

            return View(records);

        }
    }
}
