using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// 1. Настройка стартовой страницы Neumann.html
var options = new DefaultFilesOptions();
options.DefaultFileNames.Clear();
options.DefaultFileNames.Add("Neumann.html");
app.UseDefaultFiles(options);

// Стандартная папка wwwroot
app.UseStaticFiles();

// 2. Middleware для конечной точки "/static"
app.UseStaticFiles(new StaticFileOptions
{
    RequestPath = "/static",
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "wwwroot"))
});

// 3. Дополнительный директорий Picture
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "wwwroot", "Picture")),
    RequestPath = "/Picture"
});

app.MapGet("/aspnetcore", () => "Hello world");

app.Run();
