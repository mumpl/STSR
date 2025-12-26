using ASPA007_1.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using DAL_Celebrity_MSSQL;

//класс модели
namespace ASPA007_1.Pages
{
    public class CelebritiesModel(IRepository Repository, IOptions<CelebritiesConfig> config) : PageModel
    {
        public List<Celebrity> Celebrities { get; set; } = new List<Celebrity>();

        public string PhotosRequestPath { get; set; } = config.Value.PhotosRequestPath;
        public IActionResult OnGet()
        {
            Celebrities = Repository.GetAllCelebrities().ToList();
            return Page();
        }
    }
}
