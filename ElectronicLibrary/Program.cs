using ElectronicLibrary.Components;
using ElectronicLibrary.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddSingleton<ILibraryService>(_ => new LibraryService(
    Path.Combine(builder.Environment.ContentRootPath, "App_Data", "library.json")));
var app = builder.Build();
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/error");
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
