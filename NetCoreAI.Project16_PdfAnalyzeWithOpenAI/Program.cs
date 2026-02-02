using Newtonsoft.Json;
using System.Text;
using UglyToad.PdfPig;

class Program
{
    private static readonly string apiKey = "";
    static async Task Main(string[] args)
    {
        Console.WriteLine("PDF Dosya Yolunu Giriniz:");
        string pdfPath = Console.ReadLine();

        if (!File.Exists(pdfPath))
        {
            Console.WriteLine("Dosya bulunamadı!");
            return;
        }

        string pdfText = ExtractTextFromPdf(pdfPath);

        if (string.IsNullOrWhiteSpace(pdfText))
        {
            Console.WriteLine("PDF içinden metin çıkarılamadı.");
            return;
        }

        await AnalyzeWithAI(pdfText, "PDF İçeriği");
    }

    static string ExtractTextFromPdf(string filePath)
    {
        StringBuilder text = new StringBuilder();

        using (PdfDocument pdf = PdfDocument.Open(filePath))
        {
            foreach (var page in pdf.GetPages())
            {
                text.AppendLine(page.Text);
            }
        }

        return text.ToString();
    }

    // 🤖 OPENAI ANALİZ
    static async Task AnalyzeWithAI(string text, string sourceType)
    {
        using HttpClient client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

        var requestBody = new
        {
            model = "gpt-3.5-turbo",
            messages = new[]
            {
                new
                {
                    role = "system",
                    content = "Sen bir yapay zeka asistansın. Kullanıcının gönderdiği metni analiz eder ve Türkçe olarak özetlersin. Yanıtlarını sadece Türkçe ver."
                },
                new
                {
                    role = "user",
                    content = $"Aşağıdaki {sourceType} içeriğini analiz et ve özetle:\n\n{text}"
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

            Console.WriteLine("\n===== AI ÖZETİ =====\n");
            Console.WriteLine(aiResponse);
        }
        else
        {
            Console.WriteLine("HATA:");
            Console.WriteLine(responseJson);
        }
    }
}
