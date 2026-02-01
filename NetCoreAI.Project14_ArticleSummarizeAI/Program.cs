using Newtonsoft.Json;
using System.Text;

class Program
{
    private static readonly string apiKey = "";

    static async Task Main(string[] args)
    {
        Console.Write("Uzun metninizi veya makalenizi giriniz: ");
        string input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine();
            Console.WriteLine("Girmiş olduğunuz metin AI tarafından özetleniyor...");
            Console.WriteLine();

            string shortSummary = await SummarizeText(input, "short");
            string mediumSummary = await SummarizeText(input, "medium");
            string detailedSummary = await SummarizeText(input, "detailed");

            Console.WriteLine("Özetler");
            Console.WriteLine("------------------------------------");
            Console.WriteLine($"** Kısa Özet **\n{shortSummary}\n");
            Console.WriteLine($"** Orta Uzunlukta Özet **\n{mediumSummary}\n");
            Console.WriteLine($"** Detaylı Özet **\n{detailedSummary}");
        }
        else
        {
            Console.WriteLine("Metin boş olamaz.");
        }
    }

    public static async Task<string> SummarizeText(string text, string level)
    {
        using (HttpClient client = new HttpClient())
        {
            client.DefaultRequestHeaders.Add(
                "Authorization",
                $"Bearer {apiKey}"
            );

            string instruction = level switch
            {
                "short" => "Summarize this text in 1-2 sentences.",
                "medium" => "Summarize this text in 3-5 sentences.",
                "detailed" => "Summarize this text in a detailed but concise manner.",
                _ => "Summarize this text."
            };

            var requestBody = new
            {
                model = "gpt-3.5-turbo",
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = "You are an AI that summarizes text into short, medium, and detailed versions."
                    },
                    new
                    {
                        role = "user",
                        content = $"{instruction}\n\n{text}"
                    }
                }
            };

            string json = JsonConvert.SerializeObject(requestBody);
            HttpContent content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            HttpResponseMessage response = await client.PostAsync(
                "https://api.openai.com/v1/chat/completions",
                content
            );

            string responseJson = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                dynamic result = JsonConvert.DeserializeObject(responseJson);
                return result.choices[0].message.content.ToString().Trim();
            }
            else
            {
                Console.WriteLine($"Hata: {responseJson}");
                return "Hata";
            }
        }
    }
}
