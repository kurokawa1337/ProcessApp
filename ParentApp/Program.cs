using System;
using System.Diagnostics;

namespace ParentApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введіть шлях до файлу:");
            string path = Console.ReadLine();

            Console.WriteLine("Введіть слово для пошуку:");
            string word = Console.ReadLine();

            string childExe = "ChildApp.exe";

            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = childExe;
            startInfo.Arguments = "\"" + path + "\" \"" + word + "\"";
            startInfo.UseShellExecute = false;
            startInfo.RedirectStandardOutput = true;

            Console.WriteLine("Запуск дочірнього процесу...");

            using (Process process = Process.Start(startInfo))
            {
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                Console.WriteLine();
                Console.WriteLine("Результат роботи дочірнього процесу:");
                Console.WriteLine(output);
            }

            Console.WriteLine("Дочірній процес завершив роботу з кодом виходу");
            Console.ReadKey();
        }
    }
}
