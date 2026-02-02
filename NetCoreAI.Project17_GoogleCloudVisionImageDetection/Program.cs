using Newtonsoft.Json;
using System.Text;

class Program
{
    private static readonly string googleApiKey = "GOOGLE_API_KEY_BURAYA";
    private static readonly string imagePath = "C:\\Users\\Asus\\source\\repos\\NetCoreAI\\NetCoreAI.Project17_GoogleCloudVisionImageDetection\\2.jpeg";

    static async Task Main()
    {
        Console.WriteLine("Google Vision API ile Görsel Nesne Tespiti Yapılıyor...\n");

        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Görsel dosyası bulunamadı!");
            return;
        }

        string response = await DetectObjects(imagePath);

        Console.WriteLine("---- Tespit Edilen Nesneler ----\n");
        Console.WriteLine(response);
    }

    static async Task<string> DetectObjects(string path)
    {
        using var client = new HttpClient();

        string apiUrl =
            $"https://vision.googleapis.com/v1/images:annotate?key={googleApiKey}";

        byte[] imageBytes = File.ReadAllBytes(path);
        string base64Image = Convert.ToBase64String(imageBytes);

        var requestBody = new
        {
            requests = new[]
            {
                new
                {
                    image = new
                    {
                        content = base64Image
                    },
                    features = new[]
                    {
                        new
                        {
                            type = "LABEL_DETECTION",
                            maxResults = 10
                        }
                    }
                }
            }
        };

        string json = JsonConvert.SerializeObject(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response = await client.PostAsync(apiUrl, content);
        string responseJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            return $"HATA:\n{responseJson}";
        }

        dynamic result = JsonConvert.DeserializeObject<dynamic>(responseJson);
        var labels = result.responses[0].labelAnnotations;

        StringBuilder sb = new StringBuilder();

        foreach (var label in labels)
        {
            sb.AppendLine(
                $"{label.description} (Skor: {(double)label.score:P0})"
            );
        }

        return sb.ToString();
    }
}
