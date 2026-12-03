namespace ElectronicLibrary.Models;

public class LibraryData
{
    public List<Author> Authors { get; set; } = new();
    public List<Book> Books { get; set; } = new();
    public List<LibraryUser> Users { get; set; } = new();
    public List<Loan> Loans { get; set; } = new();

    public int AvailableCopies(int bookId) =>
        Books.First(b => b.Id == bookId).TotalCopies -
        Loans.Count(l => l.BookId == bookId && l.ReturnedAt == null);
    public string AuthorName(int id) => Authors.First(a => a.Id == id).FullName;
    public string BookTitle(int id) => Books.First(b => b.Id == id).Title;
    public LibraryUser Reader(int id) => Users.First(u => u.Id == id);
}
