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

    public class LightElementNode : LightNode
    {
        public string TagName { get; set; }
        public DisplayType DisplayType { get; set; }
        public ClosingType ClosingType { get; set; }
        public List<string> CssClasses { get; set; } = new List<string>();

        private List<LightNode> _children = new List<LightNode>();

        private Dictionary<string, List<LightEventHandler>> _eventListeners = new Dictionary<string, List<LightEventHandler>>();

        public LightElementNode(string tagName, DisplayType displayType, ClosingType closingType)
        {
            TagName = tagName;
            DisplayType = displayType;
            ClosingType = closingType;
        }

        public void Add(LightNode node)
        {
            _children.Add(node);
        }

        public void AddClass(string cssClass)
        {
            CssClasses.Add(cssClass);
        }

        public int ChildrenCount => _children.Count;

        public void AddEventListener(string eventType, LightEventHandler listener)
        {
            if (!_eventListeners.ContainsKey(eventType))
            {
                _eventListeners[eventType] = new List<LightEventHandler>();
            }
            _eventListeners[eventType].Add(listener);
        }

        public void TriggerEvent(string eventType)
        {
            if (_eventListeners.ContainsKey(eventType))
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"[Система] Виникла подія '{eventType}' на елементі <{TagName}>. Сповіщення підписників...");
                Console.ResetColor();

                foreach (var listener in _eventListeners[eventType])
                {
                    listener.Invoke(this, eventType);
                }
            }
        }

        public override string InnerHTML
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                foreach (var child in _children)
                {
                    sb.Append(child.OuterHTML);
                }
                return sb.ToString();
            }
        }

        public override string OuterHTML
        {
            get
            {
                StringBuilder sb = new StringBuilder();

                sb.Append($"<{TagName}");

                if (CssClasses.Count > 0)
                {
                    sb.Append($" class=\"{string.Join(" ", CssClasses)}\"");
                }

                if (ClosingType == ClosingType.SelfClosing)
                {
                    sb.Append(" />");
                }
                else
                {
                    sb.Append(">");
                    sb.Append(InnerHTML);
                    sb.Append($"</{TagName}>");
                }

                if (DisplayType == DisplayType.Block)
                {
                    sb.AppendLine();
                }

                return sb.ToString();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Демонстрація патерну Спостерігач у LightHTML:\n");

            var button = new LightElementNode("button", DisplayType.Inline, ClosingType.Normal);
            button.AddClass("btn-primary");
            button.Add(new LightTextNode("Натисни мене"));

            var image = new LightElementNode("img", DisplayType.Inline, ClosingType.SelfClosing);
            image.AddClass("profile-pic");

            button.AddEventListener("click", (sender, ev) =>
            {
                Console.WriteLine(" -> Спостерігач 1 (Аналітика): Зафіксовано клік по кнопці.");
            });

            button.AddEventListener("click", (sender, ev) =>
            {
                Console.WriteLine(" -> Спостерігач 2 (UI): Анімація натискання кнопки відтворена.");
            });

            button.AddEventListener("mouseover", (sender, ev) =>
            {
                Console.WriteLine(" -> Спостерігач: Курсор миші наведено на кнопку. Показуємо тултип.");
            });

            image.AddEventListener("error", (sender, ev) =>
            {
                Console.WriteLine(" -> Спостерігач: Помилка завантаження картинки. Завантажуємо зображення-заглушку.");
            });

            Console.WriteLine("HTML кнопки:");
            Console.WriteLine(button.OuterHTML);

            Console.WriteLine("HTML картинки:");
            Console.WriteLine(image.OuterHTML);

            Console.WriteLine("\nСимуляція дій користувача:");

            button.TriggerEvent("mouseover");
            Console.WriteLine();

            button.TriggerEvent("click");
            Console.WriteLine();

            image.TriggerEvent("error");

            Console.ReadLine();
        }
    }
}