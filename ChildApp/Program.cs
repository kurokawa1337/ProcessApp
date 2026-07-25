using System;
using System.IO;

namespace ChildApp
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Недостатньо аргументів. Потрібно: шлях до файлу та слово для пошуку");
                return;
            }

            string path = args[0];
            string word = args[1];

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл не знайдено: " + path);
                return;
            }

            string text = File.ReadAllText(path);
            string[] words = text.Split(new char[] { ' ', '\t', '\n', '\r', '.', ',', ';', ':', '!', '?', '"', '(', ')' }, StringSplitOptions.RemoveEmptyEntries);

            int count = 0;
            foreach (string w in words)
            {
                if (string.Equals(w, word, StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            Console.WriteLine("Файл: " + path);
            Console.WriteLine("Слово: " + word);
            Console.WriteLine("Кількість входжень: " + count);
        }
    }
}
