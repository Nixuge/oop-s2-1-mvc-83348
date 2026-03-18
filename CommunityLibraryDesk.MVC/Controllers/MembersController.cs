using CommunityLibraryDesk.MVC.Data;
using CommunityLibraryDesk.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CommunityLibraryDesk.MVC.Controllers;

public class MembersController : Controller {
    private readonly AppDbContext _db;

    public MembersController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index() {
        return View(await _db.Members.ToListAsync());
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Member member) {
        if (ModelState.IsValid) {
            _db.Members.Add(member);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        return View(member);
    }
    
    public async Task<IActionResult> Edit(int? id) {
        if (id == null) return NotFound();

        var member = await _db.Members.FindAsync(id);
        if (member == null) return NotFound();

        return View(member);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Member member) {
        if (id != member.Id) return NotFound();

        if (ModelState.IsValid) {
            try {
                _db.Update(member);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException) { } // Same as in the books lman

            return RedirectToAction("Index");
        }
        return View(member);
    }
    
    public async Task<IActionResult> Delete(int? id) {
        var item = await _db.Members.FindAsync(id);
        if (item == null)
            return RedirectToAction("Index");
        
        _db.Members.Remove(item);
        await _db.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id) {
        var member = await _db.Members.FindAsync(id);
        if (member != null) {
            _db.Members.Remove(member);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }
}