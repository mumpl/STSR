using System.Text.Json;

namespace DAL003
{
    public interface IRepository : IDisposable
    {
        string BasePath { get; }
        Celebrity[] getAllCelebrities();
        Celebrity? getAllCelebrityBuId(int Id);
        Celebrity[] getAllCelebritiesBySurname(string Surname);
        string? getPhotoPathById(int id);
    }
    public record Celebrity  (int Id, string FirstName, string Surname, string PhotoPath );
    public class Repository : IRepository
    {
        public string BasePath { get; }
        public string JSONFileName { get; } = "Celebrities.json";
        public Repository() { }
        public Repository (string basePath)
        {
            if (string.IsNullOrWhiteSpace(basePath))
                basePath = ".";

            if (Path.IsPathRooted(basePath))
                BasePath = Path.GetFullPath(basePath);
            else
                BasePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, basePath));
        }
        public static IRepository Create(string basePath)
        {  
            return new Repository(basePath);
        }
        public Celebrity[] getAllCelebrities()
        {
            string filepath = Path.Combine(BasePath, JSONFileName);

            if (!File.Exists(filepath))
            {
                Console.WriteLine($"File not found: {filepath}");
                return Array.Empty<Celebrity>();
            }
            try
            {
                string json = File.ReadAllText(filepath);
                var celebs = JsonSerializer.Deserialize<List<Celebrity>>(json); //десериализация джсон в объект
                return celebs?.ToArray() ?? Array.Empty<Celebrity>();             //возвр левую часть если не нул, иначе правую
            }
            catch (Exception ex)
            {
                Console.WriteLine($"JSON parse error: {ex.Message}");
                return Array.Empty<Celebrity>();
            }
        }
        public Celebrity? getAllCelebrityBuId(int Id)
        {
            var celebs = getAllCelebrities();
            var result = celebs.Where(c => c.Id == Id).FirstOrDefault();

            return result;
        }
        public Celebrity[] getAllCelebritiesBySurname(string Surname)
        {
            var celebs = getAllCelebrities();
            var result = celebs.Where(c => c.Surname == Surname).ToArray();

            return result;
        }
        public string? getPhotoPathById(int id)
        {
            var celebs = getAllCelebrityBuId(id);
            return celebs?.PhotoPath;
        }
        public void Dispose() { }
    }
}
