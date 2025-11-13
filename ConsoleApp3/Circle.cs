using System;

namespace ConsoleApp3
{
    internal class Circle
    {
        private double radius;
        public double Radius
        {
            get { return radius; }
            set
            {
                if (value > 0)
                {
                    radius = value;
                }
                else
                {
                    Console.WriteLine("Радиус должен быть больше 0");
                }
            }
        }

        public Circle(double CircleRadius)
        {
            Radius = CircleRadius;
        }
        public void GetArea()
        {
            Console.WriteLine($"Площадь круга: {Math.PI * (Radius * Radius)}");
        }
    }
}
