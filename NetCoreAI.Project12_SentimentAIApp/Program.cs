using Newtonsoft.Json;
using System.Text;

class Program
{
    private static readonly string apiKey = "";

    static async Task Main(string[] args)
    {
        Console.Write("Lütfen metni giriniz: ");
        string input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine();
            Console.WriteLine("Duygu Analizi Yapılıyor...");
            Console.WriteLine();

            string sentiment = await AnalyzeSentiment(input);

            Console.WriteLine($"Sonuç: {sentiment}");
        }
        else
        {
            Console.WriteLine("Metin boş olamaz.");
        }
    }

    static async Task<string> AnalyzeSentiment(string text)
    {
        using (HttpClient client = new HttpClient())
        {
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            var requestBody = new
            {
                model = "gpt-3.5-turbo",
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = "You are an AI that analyzes sentiment. Return only: Positive, Negative, or Neutral."
                    },
                    new
                    {
                        role = "user",
                        content = $"Analyze the sentiment of this text: \"{text}\""
                    }
                }
            };

            string json = JsonConvert.SerializeObject(requestBody);
            HttpContent content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            HttpResponseMessage response = await client.PostAsync("https://api.openai.com/v1/chat/completions", content);

            string responseJson = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                dynamic result = JsonConvert.DeserializeObject(responseJson);
                return result.choices[0].message.content.ToString().Trim();
            }
            else
            {
                Console.WriteLine("Bir hata oluştu:");
                Console.WriteLine(responseJson);
                return "Hata";
            }
        }
    }
}
