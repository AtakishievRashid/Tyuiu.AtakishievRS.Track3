using System.ComponentModel.DataAnnotations;

namespace ElectronicLibrary.Models;

public class Author
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Укажите имя автора."), StringLength(150)]
    public string FullName { get; set; } = "";
}
