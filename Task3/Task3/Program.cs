using System;

namespace DesignPatterns.BridgeTask
{
    public interface IRenderer
    {
        void RenderShape(string shapeName);
    }

    public class VectorRenderer : IRenderer
    {
        public void RenderShape(string shapeName)
        {
            Console.WriteLine($"Drawing {shapeName} as lines");
            Console.ResetColor();
        }
    }

    public class RasterRenderer : IRenderer
    {
        public void RenderShape(string shapeName)
        {
            Console.WriteLine($"Drawing {shapeName} as pixels");
            Console.ResetColor();
        }
    }

    public abstract class Shape
    {
        protected IRenderer _renderer;

        protected Shape(IRenderer renderer)
        {
            _renderer = renderer;
        }

        public abstract void Draw();
    }

    public class Circle : Shape
    {
        public Circle(IRenderer renderer) : base(renderer) { }

        public override void Draw()
        {
            _renderer.RenderShape("Circle");
        }
    }

    public class Square : Shape
    {
        public Square(IRenderer renderer) : base(renderer) { }

        public override void Draw()
        {
            _renderer.RenderShape("Square");
        }
    }

    public class Triangle : Shape
    {
        public Triangle(IRenderer renderer) : base(renderer) { }

        public override void Draw()
        {
            _renderer.RenderShape("Triangle");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Графічний редактор (Патерн Міст)\n");

            IRenderer vectorRenderer = new VectorRenderer();
            IRenderer rasterRenderer = new RasterRenderer();

            Shape vectorCircle = new Circle(vectorRenderer);
            Shape rasterCircle = new Circle(rasterRenderer);
            Shape vectorSquare = new Square(vectorRenderer);
            Shape rasterTriangle = new Triangle(rasterRenderer);

            Console.WriteLine("Векторний рендеринг:");
            vectorCircle.Draw();
            vectorSquare.Draw();

            Console.WriteLine("\nРастровий рендеринг:");
            rasterCircle.Draw();
            rasterTriangle.Draw();

            Console.ReadLine();
        }
    }
}