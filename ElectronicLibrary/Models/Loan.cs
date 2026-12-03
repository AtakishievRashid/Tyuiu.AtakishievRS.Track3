namespace ElectronicLibrary.Models;

public class Loan
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int UserId { get; set; }
    public DateTime IssuedAt { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedAt { get; set; }

    public int GetOverdueDays(DateTime today) => ReturnedAt.HasValue
        ? 0 : Math.Max(0, (today.Date - DueDate.Date).Days);
}
