using Microsoft.AspNetCore.HttpLogging;
internal class Program //класс доступен внутри сборки
{
    private static void Main(string[] args)   //статический метод который ничего не возвращает
    {
        var builder = WebApplication.CreateBuilder(args);   //неопред тип переменной, переменная = веб-прил-е, создаем создатель

        builder.Services.AddHttpLogging(log => 
        {
            log.LoggingFields = HttpLoggingFields.RequestPropertiesAndHeaders |
            HttpLoggingFields.ResponsePropertiesAndHeaders;
        });

        var app = builder.Build();        //создаем прил-е, присваиваем переменной значение приложения

        app.UseHttpLogging();

        app.MapGet("/", () => "Моё первое ASPA");  //выводим строку

        app.Run();  // выполяем приложение
    }
}