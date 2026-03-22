using System;
using System.IO;

namespace DesignPatterns.AdapterTask
{
    public interface ILogger
    {
        void Log(string message);
        void Error(string message);
        void Warn(string message);
    }

    public class Logger : ILogger
    {
        public void Log(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[LOG]: {message}");
            Console.ResetColor();
        }

        public void Error(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR]: {message}");
            Console.ResetColor();
        }

        public void Warn(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"[WARN]: {message}");
            Console.ResetColor();
        }
    }

    public class FileWriter
    {
        private readonly string _filePath;

        public FileWriter(string filePath)
        {
            _filePath = filePath;
        }

        public void Write(string text)
        {
            File.AppendAllText(_filePath, text);
        }

        public void WriteLine(string text)
        {
            File.AppendAllText(_filePath, text + Environment.NewLine);
        }
    }

    public class FileLoggerAdapter : ILogger
    {
        private readonly FileWriter _fileWriter;

        public FileLoggerAdapter(FileWriter fileWriter)
        {
            _fileWriter = fileWriter;
        }

        public void Log(string message)
        {
            _fileWriter.WriteLine($"[LOG]: {message}");
        }

        public void Error(string message)
        {
            _fileWriter.WriteLine($"[ERROR]: {message}");
        }

        public void Warn(string message)
        {
            _fileWriter.WriteLine($"[WARN]: {message}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Робота стандартного Logger (Console):");
            ILogger consoleLogger = new Logger();
            consoleLogger.Log("Система запущена успішно.");
            consoleLogger.Warn("Використовується застарілий метод.");
            consoleLogger.Error("Не вдалося підключитися до бази даних.");

            Console.WriteLine();

            Console.WriteLine("Робота FileLoggerAdapter (File):");
            string filePath = "system_log.txt";

            if (File.Exists(filePath)) File.Delete(filePath);

            FileWriter fileWriter = new FileWriter(filePath);

            ILogger fileLogger = new FileLoggerAdapter(fileWriter);

            fileLogger.Log("Запис у файл: ініціалізація успішна.");
            fileLogger.Warn("Запис у файл: оперативна пам'ять майже заповнена.");
            fileLogger.Error("Запис у файл: критична помилка системи.");

            Console.WriteLine($"Дані успішно записані у файл: {Path.GetFullPath(filePath)}\n");

            Console.WriteLine("Вміст створеного файлу:");
            Console.WriteLine(File.ReadAllText(filePath));

            Console.ReadLine();
        }
    }
}