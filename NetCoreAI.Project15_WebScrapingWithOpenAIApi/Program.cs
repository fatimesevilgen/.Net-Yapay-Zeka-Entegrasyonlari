using HtmlAgilityPack;
using Newtonsoft.Json;
using System.Text;

class Program
{
    private static readonly string apiKey = "";

    static async Task Main(string[] args)
    {
        Console.WriteLine("Lütfen analiz yapamak istediğiniz web sayfa URL'ini giriniz: ");
        string inputUrl = Console.ReadLine();

        Console.WriteLine();
        Console.WriteLine("Web sayfa içeriği: ");
        string webContent = ExtractTextFromWeb(inputUrl);
        await AnalyzeWithAI(webContent, "Web Sayfa İçeriği");


        static string ExtractTextFromWeb(string url)
        {
            var web = new HtmlWeb();
            var doc = web.Load(url);

            var bodyText = doc.DocumentNode.SelectSingleNode("//body")?.InnerText;
            return bodyText ?? "Sayfa içeriği bulunamadı";
        }

        static async Task AnalyzeWithAI(string text, string sourceType)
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
                            content = "Sen bir yapay zeka asistansın. Kullanıcının gönderdiği metni analiz eder ve Türkçe olarak özetlersin. Yanıtlarını sadece Türkçe ver!"
                        },
                        new
                        {
                            role = "user",
                            content = $"Analyze and summarize the following {sourceType}:\n\n{text}"
                        }
                    }
                };

                string json = JsonConvert.SerializeObject(requestBody);
                HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response =
                    await client.PostAsync("https://api.openai.com/v1/chat/completions", content);

                string responseJson = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    dynamic result = JsonConvert.DeserializeObject<dynamic>(responseJson);
                    string aiResponse = result.choices[0].message.content;

                    Console.WriteLine($"\nAI Analizi ({sourceType}):\n{aiResponse}");
                }
                else
                {
                    Console.WriteLine("Hata oluştu:");
                    Console.WriteLine(responseJson);
                }
            }
        }
    }
}