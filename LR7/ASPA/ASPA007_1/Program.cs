using ASPA007_1;
using ASPA007_1.Configuration;
using ASPA007_1.Middlewares;
using DAL_Celebrity_MSSQL;
using Microsoft.Extensions.FileProviders;

public class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        //builder.Configuration.AddJsonFile("config.json", optional: false, reloadOnChange: true);

        builder.Services.AddRazorPages();
        builder.AddCelebritiesConfiguration();
        builder.AddCelebritiesServices();
        builder.Services.AddRazorPages(o =>
        {
            o.Conventions.AddPageRoute("/Celebrities", "/");
            o.Conventions.AddPageRoute("/NewCelebrity", "/0");
            o.Conventions.AddPageRoute("/Celebrity", "/Celebrities/{id:int:min(1)}");
            o.Conventions.AddPageRoute("/Celebrity", "/{id:int:min(1)}");

        });

        var app = builder.Build();

        var celebOptions = builder.Configuration.GetSection("Celebrities")
            .Get<CelebritiesConfig>();

        try
        {
            var init = new Init(celebOptions.ConnectionString);
            Init.Execute(delete: false, create: true);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        app.UseStaticFiles();
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(
                celebOptions.PhotosFolder),
            RequestPath = "/Photos"
        });

        app.UseMiddleware<ExceptionHandlingMiddleware>();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
        }
        app.UseRouting();
        app.UseAuthorization();
        app.MapRazorPages();

        app.MapCelebrities();
        app.MapLifeevents();
        app.MapPhotoCelebrities();

        app.Run();
    }
}