using DAL003;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

using (IRepository repository = Repository.Create("Celebrities"))
{
    app.MapGet("/Celebrities", () => repository.getAllCelebrities());
    app.MapGet("/Celebrities/{id}", (int id) => repository.getAllCelebrityBuId(id));         //{id} - параметр маршрута
    app.MapGet("/Celebrities/BySurname/{surname}", (string surname) => repository.getAllCelebritiesBySurname(surname));
    app.MapGet("/Celebrities/PhotoPathById/{id}", (int id) => repository.getPhotoPathById(id));
    app.MapGet("/", () => "Hello World!");

    //4
    var photoDir = Path.Combine(AppContext.BaseDirectory, "Celebrities");
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(photoDir),
        RequestPath = "/Celebrities/Photo"
    });

    //5
    app.UseDirectoryBrowser(new DirectoryBrowserOptions   //middleware для просмотра содержимого
    {
        FileProvider = new PhysicalFileProvider(photoDir),
        RequestPath = "/download"
    });

    //5 download
    app.MapGet("/Celebrities/download/{filename}", (string filename) =>
    {                      //объединение путей
        var filePath = Path.Combine(photoDir, filename);
        var fs = File.OpenRead(filePath);
        return Results.File(fs, "application/octet-stream", fileDownloadName: filename);
    }); //поток с данными, MIME-type дя бинарных, имя при скачивании

    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(photoDir),
        RequestPath = "/download",
        //событие, вызываемое при подготовке ответа
        OnPrepareResponse = ctx =>
        {
            var filename = Path.GetFileName(ctx.File.PhysicalPath);
            ctx.Context.Response.Headers.Append("Content-Disposition", $"attachment; filename={filename}");
        } //коллекция HTTP-заголовков ответа, добавление заголовка
    });

    app.Run();
}

