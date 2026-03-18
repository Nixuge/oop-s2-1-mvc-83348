using CommunityLibraryDesk.MVC.Data;
using CommunityLibraryDesk.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CommunityLibraryDesk.MVC.Controllers;

public class LoansController : Controller {
    private readonly AppDbContext _db;

    public LoansController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index() {
        var loans = await _db.Loans
            .Include(l => l.Book)
            .Include(l => l.Member)
            .ToListAsync();
        return View(loans);
    }

    public async Task<IActionResult> Create() {
        var availableBooks = await _db.Books.Where(b => b.IsAvailable).ToListAsync();
        var members = await _db.Members.ToListAsync();

        ViewBag.BookId = new SelectList(availableBooks, "Id", "Title");
        ViewBag.MemberId = new SelectList(members, "Id", "FullName");
        
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Loan loan) {
        await Console.Out.WriteLineAsync("Pitié");
        
        var isBookActive = await _db.Loans.AnyAsync(l => l.BookId == loan.BookId && l.ReturnedDate == null);
        if (isBookActive) {
            ModelState.AddModelError("", "This book is loaned");
            ViewBag.BookId = new SelectList(_db.Books.Where(b=>b.IsAvailable), "Id", "Title", loan.BookId);
            ViewBag.MemberId = new SelectList(_db.Members, "Id", "FullName", loan.MemberId);
            return View(loan);
        }

        loan.LoanDate = DateTime.Now;
        loan.DueDate = DateTime.Now.AddDays(31);
        loan.ReturnedDate = null;

        _db.Loans.Add(loan);

        var book = await _db.Books.FindAsync(loan.BookId);
        if (book != null) book.IsAvailable = false;

        await _db.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int id) {
        var loan = await _db.Loans.FindAsync(id);
        if (loan == null || loan.ReturnedDate != null) return NotFound();

        loan.ReturnedDate = DateTime.Now;

        var book = await _db.Books.FindAsync(loan.BookId);
        if (book != null) book.IsAvailable = true;

        await _db.SaveChangesAsync();
        return RedirectToAction("Index");
    }
}