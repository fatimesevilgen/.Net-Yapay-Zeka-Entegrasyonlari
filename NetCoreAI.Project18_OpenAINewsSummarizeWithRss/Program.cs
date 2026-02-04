using System.Text;
using System.Text.Json;
using System.Xml.Linq;

class Program
{
    private static readonly string RssUrl =
        "https://www.sozcu.com.tr/rss/tum-haberler.xml";

    static async Task Main()
    {
        Console.WriteLine("RSS haberleri çekiliyor...\n");

        var articles = await FetchLatestNews(5);

        foreach (var article in articles)
        {
            Console.WriteLine("Haber:");
            Console.WriteLine(article);
            Console.WriteLine("\nÖzetleniyor...\n");

            var summary = await SummarizeWithOpenAI(article);

            Console.WriteLine("---- ÖZET ----");
            Console.WriteLine(summary);
            Console.WriteLine("--------------\n");
        }
    }

    // RSS'ten haberleri çek
    static async Task<List<string>> FetchLatestNews(int count)
    {
        using var client = new HttpClient();
        var rssContent = await client.GetStringAsync(RssUrl);

        var doc = XDocument.Parse(rssContent);

        return doc.Descendants("item")
            .Take(count)
            .Select(item =>
            {
                var title = item.Element("title")?.Value ?? "";
                var description = item.Element("description")?.Value ?? "";

                return $"Başlık: {title}\nİçerik: {description}";
            })
            .ToList();
    }

    // OpenAI ile özetleme
    static async Task<string> SummarizeWithOpenAI(string text)
    {
        var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new Exception("OPENAI_API_KEY environment variable bulunamadı");

        using var client = new HttpClient();
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

        var body = new
        {
            model = "gpt-4o-mini",
            messages = new[]
            {
                new { role = "system", content = "You summarize news briefly and clearly." },
                new { role = "user", content = $"Bu haberi 3 cümlede özetle:\n{text}" }
            },
            max_tokens = 300
        };

        var content = new StringContent(
            JsonSerializer.Serialize(body),
            Encoding.UTF8,
            "application/json"
        );

        var response = await client.PostAsync(
            "https://api.openai.com/v1/chat/completions",
            content
        );

        var json = await response.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(json);
        return doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "";
    }
}
