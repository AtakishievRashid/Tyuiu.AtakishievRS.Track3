using ElectronicLibrary.Models;

namespace ElectronicLibrary.Services;

public interface ILibraryService
{
    LibraryData GetData();
    void SaveAuthor(Author author);
    void SaveBook(Book book);
    void SaveUser(LibraryUser user);
    void DeleteBook(int id);
    void IssueBook(int bookId, int userId, DateTime dueDate);
    void ReturnBook(int loanId);
}
