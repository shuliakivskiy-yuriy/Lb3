using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace DesignPatterns.FlyweightTask
{
    public enum DisplayType { Block, Inline }
    public enum ClosingType { Normal, SelfClosing }

    public class TagFlyweight
    {
        public string TagName { get; }
        public DisplayType DisplayType { get; }
        public ClosingType ClosingType { get; }

        public TagFlyweight(string tagName, DisplayType displayType, ClosingType closingType)
        {
            TagName = tagName;
            DisplayType = displayType;
            ClosingType = closingType;
        }
    }

    public class TagFlyweightFactory
    {
        private Dictionary<string, TagFlyweight> _pool = new Dictionary<string, TagFlyweight>();

        public TagFlyweight GetTag(string tagName, DisplayType displayType, ClosingType closingType)
        {
            if (!_pool.ContainsKey(tagName))
            {
                _pool[tagName] = new TagFlyweight(tagName, displayType, closingType);
            }
            return _pool[tagName];
        }

        public int CacheSize => _pool.Count;
    }

    public abstract class LightNode
    {
        public abstract string OuterHTML { get; }
        public abstract string InnerHTML { get; }
    }

    public class LightTextNode : LightNode
    {
        private string _text;
        public LightTextNode(string text) { _text = text; }
        public override string OuterHTML => _text;
        public override string InnerHTML => _text;
    }

    public class LightElementNode : LightNode
    {
        private TagFlyweight _tagInfo;
        private List<LightNode> _children = new List<LightNode>();

        public LightElementNode(TagFlyweight tagInfo)
        {
            _tagInfo = tagInfo;
        }

        public void Add(LightNode node) => _children.Add(node);

        public override string InnerHTML
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                foreach (var child in _children) sb.Append(child.OuterHTML);
                return sb.ToString();
            }
        }

        public override string OuterHTML
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                sb.Append($"<{_tagInfo.TagName}>");
                sb.Append(InnerHTML);
                sb.Append($"</{_tagInfo.TagName}>");

                if (_tagInfo.DisplayType == DisplayType.Block) sb.AppendLine();
                return sb.ToString();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Конвертація книги в HTML (Патерн Легковаговик)\n");

            string filePath = "pg1513.txt";

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Файл '{filePath}' не знайдено!");
                Console.ReadLine();
                return;
            }

            string[] bookLines = File.ReadAllLines(filePath);

            GC.Collect();
            GC.WaitForPendingFinalizers();
            long memoryBefore = GC.GetTotalMemory(true);

            TagFlyweightFactory factory = new TagFlyweightFactory();

            var rootTag = factory.GetTag("div", DisplayType.Block, ClosingType.Normal);
            var rootElement = new LightElementNode(rootTag);

            for (int i = 0; i < bookLines.Length; i++)
            {
                string line = bookLines[i];

                if (string.IsNullOrWhiteSpace(line)) continue;

                TagFlyweight tag;

                if (i == 0)
                    tag = factory.GetTag("h1", DisplayType.Block, ClosingType.Normal);
                else if (line.StartsWith(" "))
                    tag = factory.GetTag("blockquote", DisplayType.Block, ClosingType.Normal);
                else if (line.Length < 20)
                    tag = factory.GetTag("h2", DisplayType.Block, ClosingType.Normal);
                else
                    tag = factory.GetTag("p", DisplayType.Block, ClosingType.Normal);

                var node = new LightElementNode(tag);
                node.Add(new LightTextNode(line));
                rootElement.Add(node);
            }

            long memoryAfter = GC.GetTotalMemory(true);
            double memoryUsedMb = (memoryAfter - memoryBefore) / (1024.0 * 1024.0);

            Console.WriteLine($"Кількість прочитаних рядків з файлу: {bookLines.Length}");
            Console.WriteLine($"Унікальних тегів у пам'яті (розмір кешу фабрики): {factory.CacheSize}");
            Console.WriteLine($"Використано пам'яті для дерева: ~{memoryUsedMb:F3} MB\n");

            Console.WriteLine("--- Фрагмент згенерованої верстки ---");
            string fullHtml = rootElement.OuterHTML;
            string preview = fullHtml.Length > 1500 ? fullHtml.Substring(0, 1500) + "\n... (текст обрізано)" : fullHtml;
            Console.WriteLine(preview);

            Console.ReadLine();
        }
    }
}