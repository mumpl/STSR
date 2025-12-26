var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/", () => "Hello, Lisa!");

app.MapGet("/aspnetcore", () => "Hello world");

app.Run();
