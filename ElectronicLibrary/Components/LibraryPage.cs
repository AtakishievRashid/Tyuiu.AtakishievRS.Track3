using System.ComponentModel.DataAnnotations;
using ElectronicLibrary.Models;
using ElectronicLibrary.Services;
using Microsoft.AspNetCore.Components;

namespace ElectronicLibrary.Components;

public class LibraryPage : ComponentBase
{
    [Inject] protected ILibraryService Library { get; set; } = default!;
    [Inject] protected ILogger<LibraryPage> Logger { get; set; } = default!;
    protected LibraryData Data = new();
    protected string? Message;
    protected bool IsError;
    protected override void OnInitialized() => Refresh();
    protected void Refresh() => Data = Library.GetData();

    protected bool Execute(Action action, string success)
    {
        try
        {
            action();
            Refresh();
            Message = success;
            IsError = false;
            return true;
        }
        catch (Exception ex) when (ex is InvalidOperationException or ValidationException)
        {
            Message = ex.Message;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Logger.LogError(ex, "Не удалось сохранить данные библиотеки");
            Message = "Не удалось сохранить данные. Проверьте доступ к папке App_Data и свободное место.";
        }
        IsError = true;
        Refresh();
        return false;
    }
}
