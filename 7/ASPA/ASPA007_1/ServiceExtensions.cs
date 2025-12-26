using ASPA007_1.Configuration;
using DAL_Celebrity_MSSQL;
using Microsoft.Extensions.Options;

namespace ASPA007_1
{
    public static class ServiceExtensions
    {
        public static WebApplicationBuilder AddCelebritiesConfiguration(this WebApplicationBuilder builder)
        {                                                                 //обязателен     перезанружается при изменении
            builder.Configuration.AddJsonFile("Celebrities.config.json", optional: false, reloadOnChange: true);
            builder.Services.Configure<CelebritiesConfig>(builder.Configuration.GetSection("Celebrities"));
            return builder;       //привязка конв к классу             берет раздел Celebrities из конфигурации          
        }
        public static WebApplicationBuilder AddCelebritiesServices(this WebApplicationBuilder builder)
        {
            builder.Services.AddScoped<IRepository, Repository>((IServiceProvider p) =>
            {                                                                      //значение конф
                CelebritiesConfig config = p.GetRequiredService<IOptions<CelebritiesConfig>>().Value;
                return new Repository(config.ConnectionString);
            });
            return builder;
        }
    }
}
