using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace DesignPatterns.ProxyTask
{
    public interface ITextReader
    {
        char[][] ReadText(string filePath);
    }

    public class SmartTextReader : ITextReader
    {
        public char[][] ReadText(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);

            char[][] result = new char[lines.Length][];

            for (int i = 0; i < lines.Length; i++)
            {
                result[i] = lines[i].ToCharArray();
            }

            return result;
        }
    }

    public class SmartTextChecker : ITextReader
    {
        private readonly ITextReader _realReader;

        public SmartTextChecker(ITextReader realReader)
        {
            _realReader = realReader;
        }

        public char[][] ReadText(string filePath)
        {
            Console.WriteLine($"[Checker]: Відкриття файлу '{filePath}'...");

            char[][] result = _realReader.ReadText(filePath);

            Console.WriteLine($"[Checker]: Файл успішно прочитано.");

            int linesCount = result.Length;
            int charsCount = result.Sum(line => line.Length);

            Console.WriteLine($"[Checker]: Загальна кількість рядків: {linesCount}");
            Console.WriteLine($"[Checker]: Загальна кількість символів: {charsCount}");
            Console.WriteLine($"[Checker]: Закриття файлу '{filePath}'...\n");

            return result;
        }
    }

    public class SmartTextReaderLocker : ITextReader
    {
        private readonly ITextReader _realReader;
        private readonly string _regexPattern;

        public SmartTextReaderLocker(ITextReader realReader, string regexPattern)
        {
            _realReader = realReader;
            _regexPattern = regexPattern;
        }

        public char[][] ReadText(string filePath)
        {
            if (Regex.IsMatch(filePath, _regexPattern))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Access denied!");
                Console.ResetColor();
                return null;
            }

            return _realReader.ReadText(filePath);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Робота з файлами (Патерн Проксі)\n");

            string publicFile = "public_data.txt";
            string secretFile = "secret_passwords.txt";

            File.WriteAllText(publicFile, "Привіт!");
            File.WriteAllText(secretFile, "admin:12345\nroot:qwerty");

            ITextReader baseReader = new SmartTextReader();

            ITextReader checkerProxy = new SmartTextChecker(baseReader);

            ITextReader lockerProxy = new SmartTextReaderLocker(checkerProxy, @"^secret.*");

            Console.WriteLine("Спроба прочитати публічний файл:");
            char[][] publicData = lockerProxy.ReadText(publicFile);

            Console.WriteLine("Спроба прочитати закритий файл:");
            char[][] secretData = lockerProxy.ReadText(secretFile);

            if (File.Exists(publicFile)) File.Delete(publicFile);
            if (File.Exists(secretFile)) File.Delete(secretFile);

            Console.ReadLine();
        }
    }
}