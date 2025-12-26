using DAL_Celebrity;
using DAL_Celebrity_MSSQL;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace ASPA008_1.Filters
{
    public class InfoAsyncActionFilter : Attribute, IAsyncActionFilter
    {
        public const string Wikipedia = "WIKI";
        public const string Facebook = "FACE";

        private readonly string _infoType;

        public InfoAsyncActionFilter(string infoType = "")
        {
            _infoType = infoType.ToUpper();
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var repo = context.HttpContext.RequestServices.GetService<IRepository>();
            if (repo == null)
            {
                await next();
                return;
            }

            if (!context.ActionArguments.TryGetValue("id", out var idObj) || !(idObj is int id) || id <= 0)
            {
                await next();
                return;
            }

            var celebrity = repo.GetCelebrityById(id);
            if (celebrity == null)
            {
                await next();
                return;
            }

            if (_infoType.Contains(Wikipedia))
            {
                var wikiReferences = await WikiInfoCelebrity.GetReferences(celebrity.FullName);
                try
                {
                    var count = wikiReferences?.Count ?? 0;
                    Console.WriteLine($"[InfoAsyncActionFilter] Wiki refs for '{celebrity.FullName}': {count}");
                    if (count > 0)
                    {
                        foreach (var kv in wikiReferences)
                        {
                            Console.WriteLine($"  {kv.Key} => {kv.Value}");
                        }
                    }
                }
                catch
                {
                }

                context.HttpContext.Items[Wikipedia] = wikiReferences;
            }

            if (_infoType.Contains(Facebook))
            {
                context.HttpContext.Items[Facebook] = GetFromFacebook(celebrity.FullName);
            }

            await next();
        }

        private static string GetFromFacebook(string fullName)
        {
            return "Info from Face";
        }
    }
    public class WikiInfoCelebrity
    {
        private readonly HttpClient _client;
        private readonly Dictionary<string, string> _wikiReferences;
        private readonly string _wikiURI;

        private WikiInfoCelebrity(string fullName)
        {
            _client = new HttpClient();
            _wikiReferences = new Dictionary<string, string>();
            _wikiURI = $"https://en.wikipedia.org/w/api.php?action=opensearch&search={Uri.EscapeDataString(fullName)}&limit=5&format=json";
        }

        public static async Task<Dictionary<string, string>> GetReferences(string fullName)
        {
            var info = new WikiInfoCelebrity(fullName);

            try
            {
                if (!info._client.DefaultRequestHeaders.UserAgent.Any())
                {
                    info._client.DefaultRequestHeaders.UserAgent.ParseAdd("ASPA008_1/1.0 (example@example.com)");
                }
            }
            catch
            {
            }

            HttpResponseMessage message;
            try
            {
                message = await info._client.GetAsync(info._wikiURI);
            }
            catch
            {
                return info._wikiReferences;
            }

            if (message.IsSuccessStatusCode)
            {
                var json = await message.Content.ReadAsStringAsync();
                try
                {
                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;
                    if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() >= 4)
                    {
                        var titlesEl = root[1];
                        var urlsEl = root[3];
                        if (titlesEl.ValueKind == JsonValueKind.Array && urlsEl.ValueKind == JsonValueKind.Array)
                        {
                            int count = Math.Min(titlesEl.GetArrayLength(), urlsEl.GetArrayLength());
                            for (int i = 0; i < count; i++)
                            {
                                var title = titlesEl[i].GetString() ?? string.Empty;
                                var url = urlsEl[i].GetString() ?? string.Empty;
                                if (!string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(url))
                                {
                                    info._wikiReferences[title] = url;
                                }
                            }
                        }
                    }
                }
                catch
                {
                }
            }

            return info._wikiReferences;
        }
    }
}
