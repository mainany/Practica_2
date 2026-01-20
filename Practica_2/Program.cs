using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Работу выполнил студент:\nЗябрикова Виктория 33ИС\n");

            Point p = new Point(4,5);
            ColorPoint c = new ColorPoint(4,5,"Серый");
            ThreeDPoint t = new ThreeDPoint(4, 5, 8);

            Console.WriteLine("class Point:");
            p.Show();
            p.Draw();

            Console.WriteLine("\nclass ColorPoint:");
            c.Show();
            c.Draw();

            Console.WriteLine("\nclass ThreeDPoint:");
            t.Show();
            t.Draw();

            Console.ReadKey();
        } 
    }

    class Point
    {
        //свойства
        public int x { get; set; }
        public int y { get; set; }

        public Point(int _x, int _y)
        {
            this.x = _x;
            this.y = _y;
        }

        //методы
        public virtual void Show()
        {
            Console.WriteLine($"Точки:\nx = {x}\ny = {y}");
        }

        public virtual void Draw()
        {
            Console.WriteLine("Рисуем точку.");
        }
    }

    class ColorPoint : Point
    {
        public string Color { get; set; }

        public ColorPoint(int _x, int _y, string _Color) : base(_x, _y)
        {
            this.Color = _Color;
        }
        public override void Show()
        {
            Console.WriteLine($"Точки: x = {x}, y = {y}. Цвет: {Color}");
        }

        public override void Draw()
        {
            Console.WriteLine($"Рисуем {Color} точку");
        }
    }

    class ThreeDPoint : Point
    {
        public int z { get; set; }

        public ThreeDPoint(int _x, int _y, int _z) : base(_x, _y)
        {
            this.z = _z;
        }

        public override void Show()
        {
            Console.WriteLine($"Трехмерная точка x = {x}, y = {y}, z = {z})");
        }

        public override void Draw()
        {
            Console.WriteLine($"Координаты точки ({x}; {y}; {z})");
        }
    }

}
