using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using ElectronicLibrary.Models;

namespace ElectronicLibrary.Services;

public class LibraryService : ILibraryService
{
    private readonly string filePath;
    private readonly object sync = new();
    private readonly Func<DateTime> today;
    private readonly JsonSerializerOptions jsonOptions = new() { WriteIndented = true };
    private LibraryData data;

    public LibraryService(string filePath, Func<DateTime>? today = null)
    {
        this.filePath = filePath;
        this.today = today ?? (() => DateTime.Today);
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(filePath))!);
        data = File.Exists(filePath)
            ? JsonSerializer.Deserialize<LibraryData>(File.ReadAllText(filePath))
                ?? throw new InvalidDataException("Файл библиотеки пуст или повреждён.")
            : CreateDemoData(this.today());
        if (!File.Exists(filePath)) WriteFile(data);
    }

    public LibraryData GetData()
    {
        lock (sync) return Copy(data);
    }

    public void SaveAuthor(Author author) => Change(next =>
    {
        var item = Copy(author);
        item.FullName = item.FullName.Trim();
        Validate(item);
        if (next.Authors.Any(a => a.Id != item.Id &&
            string.Equals(a.FullName, item.FullName, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Такой автор уже добавлен.");
        if (item.Id == 0) { item.Id = NextId(next.Authors.Select(a => a.Id)); next.Authors.Add(item); }
        else next.Authors[FindIndex(next.Authors, a => a.Id == item.Id)] = item;
    });

    public void SaveBook(Book book) => Change(next =>
    {
        var item = Copy(book);
        item.Title = item.Title.Trim();
        item.Genre = item.Genre.Trim();
        Validate(item);
        if (!next.Authors.Any(a => a.Id == item.AuthorId))
            throw new InvalidOperationException("Автор не найден.");
        if (item.TotalCopies < next.Loans.Count(l => l.BookId == item.Id && l.ReturnedAt == null))
            throw new InvalidOperationException("Количество экземпляров меньше числа выданных книг.");
        if (item.Id == 0) { item.Id = NextId(next.Books.Select(b => b.Id)); next.Books.Add(item); }
        else next.Books[FindIndex(next.Books, b => b.Id == item.Id)] = item;
    });

    public void SaveUser(LibraryUser user) => Change(next =>
    {
        var item = Copy(user);
        item.FullName = item.FullName.Trim();
        item.CardNumber = item.CardNumber.Trim();
        item.Email = string.IsNullOrWhiteSpace(item.Email) ? null : item.Email.Trim();
        Validate(item);
        if (next.Users.Any(u => u.Id != item.Id &&
            string.Equals(u.CardNumber, item.CardNumber, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Этот читательский билет уже зарегистрирован.");
        if (item.Id == 0) { item.Id = NextId(next.Users.Select(u => u.Id)); next.Users.Add(item); }
        else next.Users[FindIndex(next.Users, u => u.Id == item.Id)] = item;
    });

    public void DeleteBook(int id) => Change(next =>
    {
        if (next.Loans.Any(l => l.BookId == id))
            throw new InvalidOperationException("Книгу с историей выдач удалить нельзя.");
        next.Books.RemoveAt(FindIndex(next.Books, b => b.Id == id));
    });

    public void IssueBook(int bookId, int userId, DateTime dueDate) => Change(next =>
    {
        var date = today().Date;
        if (!next.Books.Any(b => b.Id == bookId) || !next.Users.Any(u => u.Id == userId))
            throw new InvalidOperationException("Выберите книгу и читателя.");
        if (dueDate.Date < date)
            throw new InvalidOperationException("Срок возврата не может быть в прошлом.");
        if (next.AvailableCopies(bookId) <= 0)
            throw new InvalidOperationException("Свободных экземпляров нет.");
        if (next.Loans.Any(l => l.BookId == bookId && l.UserId == userId && l.ReturnedAt == null))
            throw new InvalidOperationException("У читателя уже есть эта книга.");
        next.Loans.Add(new Loan { Id = NextId(next.Loans.Select(l => l.Id)),
            BookId = bookId, UserId = userId, IssuedAt = date, DueDate = dueDate.Date });
    });

    public void ReturnBook(int loanId) => Change(next =>
    {
        var loan = next.Loans.FirstOrDefault(l => l.Id == loanId)
            ?? throw new InvalidOperationException("Выдача не найдена.");
        if (loan.ReturnedAt != null) throw new InvalidOperationException("Книга уже возвращена.");
        loan.ReturnedAt = today().Date;
    });

    private void Change(Action<LibraryData> action)
    {
        lock (sync)
        {
            var next = Copy(data);
            action(next);
            WriteFile(next);
            data = next;
        }
    }

    private void WriteFile(LibraryData value)
    {
        var temporaryPath = filePath + ".tmp";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(value, jsonOptions));
        File.Move(temporaryPath, filePath, overwrite: true);
    }

    private static T Copy<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value))!;
    private static int NextId(IEnumerable<int> ids) => ids.DefaultIfEmpty(0).Max() + 1;
    private static void Validate(object value) => Validator.ValidateObject(value, new ValidationContext(value), true);
    private static int FindIndex<T>(List<T> items, Predicate<T> predicate)
    {
        var index = items.FindIndex(predicate);
        return index >= 0 ? index : throw new InvalidOperationException("Запись не найдена. Обновите страницу.");
    }

    private static LibraryData CreateDemoData(DateTime date) => new()
    {
        Authors = new() { new() { Id = 1, FullName = "Александр Пушкин" },
            new() { Id = 2, FullName = "Лев Толстой" }, new() { Id = 3, FullName = "Михаил Булгаков" } },
        Books = new() { new() { Id = 1, Title = "Капитанская дочка", AuthorId = 1, Genre = "Роман", Year = 1836, TotalCopies = 3 },
            new() { Id = 2, Title = "Война и мир", AuthorId = 2, Genre = "Роман", Year = 1869, TotalCopies = 2 },
            new() { Id = 3, Title = "Мастер и Маргарита", AuthorId = 3, Genre = "Роман", Year = 1967, TotalCopies = 1 } },
        Users = new() { new() { Id = 1, FullName = "Анна Иванова (пример)", CardNumber = "DEMO-001" },
            new() { Id = 2, FullName = "Иван Петров (пример)", CardNumber = "DEMO-002" } },
        Loans = new() { new() { Id = 1, BookId = 2, UserId = 1,
            IssuedAt = date.Date.AddDays(-21), DueDate = date.Date.AddDays(-7) } }
    };
}
