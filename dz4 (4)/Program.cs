using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.Write("Введіть шлях до файлу: ");
        string path = Console.ReadLine();

        if (!File.Exists(path))
        {
            Console.WriteLine("Файл не знайдено.");
            return;
        }

        Console.Write("Введіть слово для пошуку: ");
        string word = Console.ReadLine();

        Console.WriteLine("Пошук починається...");

        int count = await CountWordOccurrencesAsync(path, word);

        Console.WriteLine($"Слово '{word}' зустрілося у файлі {count} раз(ів).");
    }

    static async Task<int> CountWordOccurrencesAsync(string filePath, string word)
    {
        int occurrences = 0;
        using (var reader = new StreamReader(filePath))
        {
            string line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                occurrences += CountOccurrences(line, word);
            }
        }
        return occurrences;
    }

    static int CountOccurrences(string text, string word)
    {
        int count = 0;
        int index = 0;

        while ((index = text.IndexOf(word, index, StringComparison.OrdinalIgnoreCase)) != -1)
        {
            count++;
            index += word.Length;
        }

        return count;
    }
}
