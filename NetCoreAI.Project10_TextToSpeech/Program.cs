using System.Speech.Synthesis;

class Program
{
    static void Main(string[] args)
    {
        SpeechSynthesizer speechSynthesizer = new SpeechSynthesizer();

        speechSynthesizer.Volume = 100; // 0 - 100
        speechSynthesizer.Rate = 0;     // -10 (yavaş) ile 10 (hızlı)

        Console.Write("Metni Girin: ");
        string input = Console.ReadLine();

        if (!string.IsNullOrEmpty(input))
        {
            speechSynthesizer.Speak(input);
        }

        Console.ReadLine();
    }
}
