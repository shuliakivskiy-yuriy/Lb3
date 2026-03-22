using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.CompositeTask
{
    public enum DisplayType { Block, Inline }
    public enum ClosingType { Normal, SelfClosing }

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
            Console.WriteLine("Власна мова розмітки LightHTML (Патерн Компонувальник)\n");

            var ul = new LightElementNode("ul", DisplayType.Block, ClosingType.Normal);
            ul.AddClass("my-list");
            ul.AddClass("styled");

            for (int i = 1; i <= 3; i++)
            {
                var li = new LightElementNode("li", DisplayType.Block, ClosingType.Normal);
                li.AddClass("list-item");

                var text = new LightTextNode($"Елемент списку {i}");
                li.Add(text);

                ul.Add(li);
            }

            var liImg = new LightElementNode("li", DisplayType.Block, ClosingType.Normal);
            var img = new LightElementNode("img", DisplayType.Inline, ClosingType.SelfClosing);
            img.AddClass("icon");
            liImg.Add(img);
            ul.Add(liImg);

            Console.WriteLine("OuterHTML списку (весь елемент):");
            Console.WriteLine(ul.OuterHTML);

            Console.WriteLine("InnerHTML списку (лише вміст всередині <ul>):");
            Console.WriteLine(ul.InnerHTML);

            Console.WriteLine($"\nКількість дочірніх елементів у списку: {ul.ChildrenCount}");

            Console.ReadLine();
        }
    }
}