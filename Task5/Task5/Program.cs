using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.CompositeTask
{
    public enum DisplayType { Block, Inline }
    public enum ClosingType { Normal, SelfClosing }

    public delegate void LightEventHandler(LightNode sender, string eventType);

    public abstract class LightNode
    {
        public abstract string OuterHTML { get; }
        public abstract string InnerHTML { get; }
    }

    public class LightTextNode : LightNode
    {
        private string _text;

        public LightTextNode(string text)
        {
            _text = text;
        }

        public override string OuterHTML => _text;
        public override string InnerHTML => _text;
    }

    public interface IImageLoadStrategy
    {
        void Load(string href);
    }

    public class NetworkLoadStrategy : IImageLoadStrategy
    {
        public void Load(string href)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[Network Strategy] Підключення до сервера... Завантаження зображення з мережі: {href}");
            Console.ResetColor();
        }
    }

    public class FileSystemLoadStrategy : IImageLoadStrategy
    {
        public void Load(string href)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[File System Strategy] Звернення до диска... Читання локального файлу: {href}");
            Console.ResetColor();
        }
    }

    public class LightImageNode : LightNode
    {
        private string _href;
        private IImageLoadStrategy _loadStrategy;

        public string Href
        {
            get => _href;
            set
            {
                _href = value;
                UpdateStrategy();
            }
        }

        public LightImageNode(string href)
        {
            Href = href;
        }

        private void UpdateStrategy()
        {
            if (_href.StartsWith("http://") || _href.StartsWith("https://"))
            {
                _loadStrategy = new NetworkLoadStrategy();
            }
            else
            {
                _loadStrategy = new FileSystemLoadStrategy();
            }
        }

        public void LoadImage()
        {
            _loadStrategy.Load(_href);
        }

        public override string InnerHTML => "";
        public override string OuterHTML => $"<img src=\"{_href}\" />";
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Демонстрація патерну Стратегія у LightHTML:\n");

            var webImage = new LightImageNode("https://example.com/images/logo.png");
            Console.WriteLine($"Створено елемент: {webImage.OuterHTML}");
            webImage.LoadImage();

            Console.WriteLine();

            var localImage = new LightImageNode("C:\\Images\\photo.jpg");
            Console.WriteLine($"Створено елемент: {localImage.OuterHTML}");
            localImage.LoadImage();

            Console.WriteLine();

            Console.WriteLine("Змінюємо джерело локального зображення на веб-посилання...");
            localImage.Href = "http://mysite.com/avatar.png";
            Console.WriteLine($"Оновлений елемент: {localImage.OuterHTML}");
            localImage.LoadImage();

            Console.ReadLine();
        }
    }
}