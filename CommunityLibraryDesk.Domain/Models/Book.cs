namespace CommunityLibraryDesk.Domain.Models;

public class Book {
    public int Id { get; set; }

    public string Title { get; set; } = "";

    public string Author { get; set; } = "";

    // Note: didnt know what that was so looked it up, I think it can be an int but just to be safe keeping it as a string
    public string Isbn { get; set; } = "";
    
    // Enum?
    public string Category { get; set; } = "";

    public bool IsAvailable { get; set; } = true;
    
    public List<Loan> Loans { get; set; } = new();
}