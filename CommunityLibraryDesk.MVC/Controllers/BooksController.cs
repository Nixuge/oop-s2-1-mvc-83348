using CommunityLibraryDesk.MVC.Data;
using CommunityLibraryDesk.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CommunityLibraryDesk.MVC.Controllers;

public class BooksController : Controller
{
    private readonly AppDbContext _db;

    public BooksController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string searchString, string categoryFilter, string availabilityFilter) {
        IQueryable<Book> query = _db.Books;

        if (!string.IsNullOrEmpty(searchString)) {
            query = query.Where(b => b.Title.Contains(searchString) || b.Author.Contains(searchString));
        }

        if (!string.IsNullOrEmpty(categoryFilter)) {
            query = query.Where(b => b.Category == categoryFilter);
        }
        
        await Console.Out.WriteLineAsync("availabilityFilter FUCK: " + availabilityFilter);
        
        if (availabilityFilter == "Available") {
            query = query.Where(b => b.IsAvailable);
        } else if (availabilityFilter == "OnLoan") {
            query = query.Where(b => !b.IsAvailable);
        }

        query = query.OrderBy(b => b.Title);

        ViewBag.Categories = new SelectList(await _db.Books.Select(b => b.Category).Distinct().ToListAsync());

        return View(await query.ToListAsync());
    }
    
    public IActionResult Create() {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book) {
        if (ModelState.IsValid) {
            book.IsAvailable = true; 
            _db.Books.Add(book);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        return View(book);
    }
    
    
    public async Task<IActionResult> Edit(int? id) {
        if (id == null) return NotFound();

        var book = await _db.Books.FindAsync(id);
        if (book == null) return NotFound();

        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book) {
        if (id != book.Id) return NotFound();

        if (ModelState.IsValid) {
            try {
                _db.Update(book);
                await _db.SaveChangesAsync();
            }catch (DbUpdateException) { } // Peak error handling

            return RedirectToAction("Index");
        }
        
        return View(book);
    }
    
    public async Task<IActionResult> Delete(int? id) {
        var item = await _db.Books.FindAsync(id);
        if (item == null)
            return RedirectToAction("Index");
        
        _db.Books.Remove(item);
        await _db.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id) {
        var book = await _db.Books.FindAsync(id);
        if (book != null) {
            _db.Books.Remove(book);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }
}