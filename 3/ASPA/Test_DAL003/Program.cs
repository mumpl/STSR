using DAL003;
public class Program
{
    private static void Main(string[] args)
    {
        using (IRepository repository = Repository.Create("Celebrities"))
        {
            foreach (Celebrity celebrity in repository.getAllCelebrities())
            {
                Console.WriteLine($"Id = {celebrity.Id}, Firstname = {celebrity.FirstName}, " +
                    $"Surname = {celebrity.Surname}, PhotoPath = {celebrity.PhotoPath}");
            }

            Celebrity? celebrity1 = repository.getAllCelebrityBuId(1);
            if (celebrity1 != null)
            {
                Console.WriteLine($"Id = {celebrity1.Id}, Firstname = {celebrity1.FirstName}, " +
                    $"Surname = {celebrity1.Surname}, PhotoPath = {celebrity1.PhotoPath}");
            }

            Celebrity? celebrity3 = repository.getAllCelebrityBuId(3);
            if (celebrity3 != null)
            {
                Console.WriteLine($"Id = {celebrity3.Id}, Firstname = {celebrity3.FirstName}, " +
                    $"Surname = {celebrity3.Surname}, PhotoPath = {celebrity3.PhotoPath}");
            }

            Celebrity? celebrity7 = repository.getAllCelebrityBuId(7);
            if (celebrity7 != null)
            {
                Console.WriteLine($"Id = {celebrity7.Id}, Firstname = {celebrity7.FirstName}, " +
                    $"Surname = {celebrity7.Surname}, PhotoPath = {celebrity7.PhotoPath}");
            }

            Celebrity? celebrity222 = repository.getAllCelebrityBuId(222);
            if (celebrity222 != null)
            {
                Console.WriteLine($"Id = {celebrity222.Id}, Firstname = {celebrity222.FirstName}, " +
                    $"Surname = {celebrity222.Surname}, PhotoPath = {celebrity222.PhotoPath}");
            }
            else
            {
                Console.WriteLine("not found 222");
            }

            foreach (Celebrity celebrity in repository.getAllCelebritiesBySurname("Chomsky"))
            {
                Console.WriteLine($"Id = {celebrity.Id}, Firstname = {celebrity.FirstName}, " +
                    $"Surname = {celebrity.Surname}, PhotoPath = {celebrity.PhotoPath}");
            }
            foreach (Celebrity celebrity in repository.getAllCelebritiesBySurname("Knuth"))
            {
                Console.WriteLine($"Id = {celebrity.Id}, Firstname = {celebrity.FirstName}, " +
                    $"Surname = {celebrity.Surname}, PhotoPath = {celebrity.PhotoPath}");
            }
            foreach (Celebrity celebrity in repository.getAllCelebritiesBySurname("XXXX"))
            {
                Console.WriteLine($"Id = {celebrity.Id}, Firstname = {celebrity.FirstName}, " +
                    $"Surname = {celebrity.Surname}, PhotoPath = {celebrity.PhotoPath}");
            }

            Console.WriteLine($"PhotoPathById = {repository.getPhotoPathById(4)}");
            Console.WriteLine($"PhotoPathById = {repository.getPhotoPathById(6)}");
            Console.WriteLine($"PhotoPathById = {repository.getPhotoPathById(222)}");
        }
    }
}