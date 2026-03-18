using Bogus;
using CommunityLibraryDesk.Domain.Models;
using CommunityLibraryDesk.MVC.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CommunityLibraryDesk.MVC.Data;

public static class DbInitializer
{
    public static async Task SeedDataAsync(AppDbContext db, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager) {
        if (!await roleManager.RoleExistsAsync("Admin"))
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        

        if (await userManager.FindByEmailAsync("admin@nixuge.me") == null) {
            var adminUser = new IdentityUser { UserName = "admin@nixuge.me", Email = "admin@nixuge.mem" };
            await userManager.CreateAsync(adminUser, "Securite2026!");
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        if (!db.Books.Any()) {
            var bookFaker = new Faker<Book>()
                .RuleFor(b => b.Title, f => f.Lorem.Sentence(3))
                .RuleFor(b => b.Author, f => f.Name.FullName())
                .RuleFor(b => b.Isbn, f => f.Commerce.Ean13())
                .RuleFor(b => b.Category, f => f.PickRandom("Fiction", "Fantasy", "Biography", "History", "Manga"))
                .RuleFor(b => b.IsAvailable, true);

            db.Books.AddRange(bookFaker.Generate(20));
            await db.SaveChangesAsync();
        }

        if (!db.Members.Any()) {
            var memberFaker = new Faker<Member>()
                .RuleFor(m => m.FullName, f => f.Name.FullName())
                .RuleFor(m => m.Email, f => f.Internet.Email())
                .RuleFor(m => m.Phone, f => f.Phone.PhoneNumber());

            db.Members.AddRange(memberFaker.Generate(10));
            await db.SaveChangesAsync();
        }

        if (!db.Loans.Any()) {
            var books = await db.Books.Take(15).ToListAsync();
            var members = await db.Members.ToListAsync();
            var random = new Random();
            var loans = new List<Loan>();

            for (int i = 0; i < 15; i++) {
                var book = books[i];
                var member = members[random.Next(members.Count)];

                var loan = new Loan { BookId = book.Id, MemberId = member.Id };

                int state = i % 3; 

                if (state == 0) { // Active
                    loan.LoanDate = DateTime.Now.AddDays(-5);
                    loan.DueDate = DateTime.Now.AddDays(9);
                    loan.ReturnedDate = null;
                    book.IsAvailable = false; 
                } else if (state == 1) {// Returned
                    loan.LoanDate = DateTime.Now.AddDays(-20);
                    loan.DueDate = DateTime.Now.AddDays(-6);
                    loan.ReturnedDate = DateTime.Now.AddDays(-10);
                    book.IsAvailable = true; 
                } else { // Overdue 
                    loan.LoanDate = DateTime.Now.AddDays(-30);
                    loan.DueDate = DateTime.Now.AddDays(-16);
                    loan.ReturnedDate = null;
                    book.IsAvailable = false; 
                }

                loans.Add(loan);
            }

            db.Loans.AddRange(loans);
            await db.SaveChangesAsync();
        }
    }
}