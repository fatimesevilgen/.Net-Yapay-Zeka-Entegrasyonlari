using Newtonsoft.Json;
using System.Text;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Seslendirilecek metni gir:");
        string input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Ses dosyası oluşturuluyor...");
            await GenerateSpeech(input);
            Console.WriteLine("Ses dosyası 'output.mp3' olarak kaydedildi.");

            // Dosyayı otomatik açmak için
            System.Diagnostics.Process.Start("explorer.exe", "output.mp3");
        }
        else
        {
            Console.WriteLine("Metin boş olamaz.");
        }
    }

    static async Task GenerateSpeech(string text)
    {
        string apiKey = "";

        using (HttpClient client = new HttpClient())
        {
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            var requestBody = new
            {
                model = "tts-1",
                input = text,
                voice = "alloy" // burada birkaç farklı ses seçeneği var. Her ses farklı bir karaktere ait
            };

            string json = JsonConvert.SerializeObject(requestBody);
            HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync("https://api.openai.com/v1/audio/speech", content);

            if (response.IsSuccessStatusCode)
            {
                byte[] audioBytes = await response.Content.ReadAsByteArrayAsync();
                await File.WriteAllBytesAsync("output.mp3", audioBytes);
            }
            else
            {
                Console.WriteLine("Bir hata oluştu!");
                Console.WriteLine(await response.Content.ReadAsStringAsync());
            }
        }
    }
}
