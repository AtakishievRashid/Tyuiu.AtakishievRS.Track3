using System.ComponentModel.DataAnnotations;

namespace ElectronicLibrary.Models;

public class Book
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Укажите название книги."), StringLength(200)]
    public string Title { get; set; } = "";
    [Range(1, int.MaxValue, ErrorMessage = "Выберите автора.")]
    public int AuthorId { get; set; }
    [Required(ErrorMessage = "Укажите жанр."), StringLength(80)]
    public string Genre { get; set; } = "";
    [Range(1, 2100, ErrorMessage = "Год должен быть от 1 до 2100.")]
    public int Year { get; set; } = DateTime.Today.Year;
    [Range(1, 10000, ErrorMessage = "Число экземпляров должно быть от 1 до 10000.")]
    public int TotalCopies { get; set; } = 1;
}
