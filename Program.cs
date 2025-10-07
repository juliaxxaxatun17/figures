using System;

namespace GeometryProject
{
    class Program
    {
        static void Main()
        {
            Console.Write("Введите радиус: ");
            double radius = Convert.ToDouble(Console.ReadLine());

            // Длина окружности
            double circumference = 2 * Math.PI * radius;
            Console.WriteLine($"Длина окружности: {circumference:F2}");

            Console.Write("Введите длину: ");
            double length = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите ширину: ");
            double width = Convert.ToDouble(Console.ReadLine());

            // Периметр прямоугольника
            double perimeter = 2 * (length + width);
            Console.WriteLine($"Периметр прямоугольника: {perimeter:F2}");

            double area2 = length * width;
            Console.WriteLine($"Площадь прямоугольника: {area2:F2}");
        }
    }
}