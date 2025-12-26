using System.Text.Json;

namespace DAL004
{
    public interface IRepository : IDisposable
    {
        string BasePath { get; }
        Celebrity[] getAllCelebrities();
        Celebrity? getAllCelebrityBuId(int Id);
        Celebrity[] getAllCelebritiesBySurname(string Surname);
        string? getPhotoPathById(int id);
        int? addCelebrity(Celebrity celebrity);
        bool delCelebrityById(int id);
        bool updCelebrityById(int id, Celebrity celebrity);
        int SaveChanges(); //сохранение в JSON
    }
    public record Celebrity(int Id, string Firstname, string Surname, string PhotoPath);
    public class Repository : IRepository
    {
        public string BasePath { get; }
        public string JSONFileName { get; } = "Celebrities.json";
        public Repository() { }
        public Repository(string basePath)
        {
            if (string.IsNullOrWhiteSpace(basePath))
                basePath = ".";

            if (Path.IsPathRooted(basePath))  //абсолютный ли путь
                BasePath = Path.GetFullPath(basePath);
            else                                    //откуда запущено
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
                var celebs = JsonSerializer.Deserialize<List<Celebrity>>(json);
                return celebs?.ToArray() ?? Array.Empty<Celebrity>();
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
        public int? addCelebrity(Celebrity celebrity)
        {
            try
            {
                string filepath = Path.Combine(BasePath, JSONFileName);
                List<Celebrity> celebrities = new List<Celebrity>();

                if (File.Exists(filepath))
                {
                    string json = File.ReadAllText(filepath);
                    var loaded = JsonSerializer.Deserialize<List<Celebrity>>(json);
                    if (loaded != null)
                    {
                        celebrities = loaded;
                    }
                }

                if (celebrity.Id == 0 || celebrities.Any(c => c.Id == celebrity.Id))
                {
                    int newId = celebrities.Count > 0 ? celebrities.Max(c => c.Id) + 1 : 1;
                    celebrity = celebrity with { Id = newId };
                }

                celebrities.Add(celebrity);
                string newJson = JsonSerializer.Serialize(celebrities, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filepath, newJson);

                return celebrity.Id;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        public bool delCelebrityById(int id)
        {
            try
            {
                string filepath = Path.Combine(BasePath, JSONFileName);
                if (!File.Exists(filepath))
                    return false;

                string json = File.ReadAllText(filepath);
                var celebrities = JsonSerializer.Deserialize<List<Celebrity>>(json) ?? new List<Celebrity>();

                var celeb = celebrities.FirstOrDefault(c => c.Id == id);
                if (celeb == null)
                    return false;

                celebrities.Remove(celeb);

                string newJson = JsonSerializer.Serialize(celebrities, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filepath, newJson);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        public bool updCelebrityById(int id, Celebrity celebrity)
        {
            try
            {
                string filepath = Path.Combine(BasePath, JSONFileName);
                if (!File.Exists(filepath))
                {
                    Console.WriteLine("File not found for update.");
                    return false;
                }

                string json = File.ReadAllText(filepath);
                var celebrities = JsonSerializer.Deserialize<List<Celebrity>>(json) ?? new List<Celebrity>();

                int index = celebrities.FindIndex(c => c.Id == id);
                if (index == -1)
                {
                    Console.WriteLine($"Celebrity with id {id} not found.");
                    return false;
                }

                celebrities[index] = celebrity with { Id = id };

                string newJson = JsonSerializer.Serialize(celebrities, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filepath, newJson);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        public int SaveChanges()
        {
            try
            {
                string filepath = Path.Combine(BasePath, JSONFileName);
                if (!File.Exists(filepath))
                    return 0;

                string json = File.ReadAllText(filepath);
                var celebrities = JsonSerializer.Deserialize<List<Celebrity>>(json)
                    ?? new List<Celebrity>();
                return celebrities.Count;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public void Dispose() { }
    }
}

