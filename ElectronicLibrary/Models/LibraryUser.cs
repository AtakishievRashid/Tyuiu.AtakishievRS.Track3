using System.ComponentModel.DataAnnotations;

namespace ElectronicLibrary.Models;

public class LibraryUser
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Укажите ФИО читателя."), StringLength(150)]
    public string FullName { get; set; } = "";
    [Required(ErrorMessage = "Укажите номер читательского билета."), StringLength(30)]
    public string CardNumber { get; set; } = "";
    [EmailAddress(ErrorMessage = "Проверьте адрес электронной почты."), StringLength(150)]
    public string? Email { get; set; }
}
