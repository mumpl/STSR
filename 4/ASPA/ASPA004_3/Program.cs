using DAL004;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

using (IRepository repository = Repository.Create("Celebrities"))
{
    app.UseExceptionHandler("/Celebrities/Error");

    app.MapGet("/Celebrities", () => repository.getAllCelebrities());
    app.MapGet("/Celebrities/{id:int}", (int id) =>
    {
        Celebrity? celebrity = repository.getAllCelebrityBuId(id);
        if (celebrity == null) throw new FoundByIdException($"Celebrity Id = {id}");
        return celebrity;
    });
    app.MapDelete("/Celebrities/{id:int}", (int id) =>
    {
        if (!repository.delCelebrityById(id)) throw new DelByIdException($"DELETE /");
        return Results.Ok($"Celebrity with Id {id} deleted");
    });

    app.MapPut("/Celebrities/{id:int}", (int id, Celebrity celebrity) =>
    {
        bool? newId = repository.updCelebrityById(id, celebrity);
        if (newId == null)
            throw new UpdException($"Id = {id}");
        if (!newId.Value)
            throw new UpdException($"Update failed for id = {id}");

        return new Celebrity(id, celebrity.Firstname, celebrity.Surname, celebrity.PhotoPath);
    });

    app.MapPost("/Celebrities", ([FromBody] Celebrity celebrity) =>
    {
        int? id = repository.addCelebrity(celebrity);
        if (id == null)
            throw new AddCelebrityException("/Celebrities error, id == null");
        if (repository.SaveChanges() <= 0)
            throw new SaveException("/Celebrities error, SaveChanges() <= 0");
        return Results.Created($"/Celebrities/{id}", celebrity);
    });

    app.MapFallback((HttpContext ctx) => Results.NotFound(new { error = $"path {ctx.Request.Path} not supported" }));

    app.Map("/Celebrities/Error", (HttpContext ctx) =>
    {
        Exception? ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;
        IResult rc = Results.Problem(detail: "Panic", instance: app.Environment.EnvironmentName, title: "ASPA004", statusCode: 500);
        if (ex != null)
        {
            if (ex is FoundByIdException) rc = Results.NotFound(ex.Message);
            if (ex is BadHttpRequestException) rc = Results.BadRequest(ex.Message);
            if (ex is SaveException) rc = Results.Problem(title: "ASPA004/SaveChanges", detail: ex.Message, instance: app.Environment.EnvironmentName, statusCode: 500);
            if (ex is AddCelebrityException) rc = Results.Problem(title: "ASPA004/AddCelebrity", detail: ex.Message, instance: app.Environment.EnvironmentName, statusCode: 500);
            if (ex is DelByIdException) rc = Results.Problem(title: "ASPA004/DelById", detail: ex.Message, instance: app.Environment.EnvironmentName, statusCode: 500);
            if (ex is UpdException) rc = Results.Problem(title: "ASPA004/Update", detail: ex.Message, instance: app.Environment.EnvironmentName, statusCode: 500);
            if (ex is FileNotFoundException fileEx) rc = Results.Problem(title: "ASPA004/FileNotFound", detail: $"Could not find file: '{fileEx.FileName}'", instance: app.Environment.EnvironmentName, statusCode: 500);
        }
        return rc;
    });

    app.Run();
}
public class FoundByIdException : Exception
{
    public FoundByIdException(string msg) : base($"Found by id: {msg}") { }
};
public class SaveException : Exception
{
    public SaveException(string msg) : base($"SaveChanges error: {msg}") { }
};
public class AddCelebrityException : Exception
{
    public AddCelebrityException(string msg) : base($"AddCelebrityException error: {msg}") { }
}
public class DelByIdException : Exception
{
    public DelByIdException(string msg) : base($"AddByIdException error: {msg}") { }
}
public class UpdException : Exception
{
    public UpdException(string msg) : base($"UpdException error: {msg}") { }
}
