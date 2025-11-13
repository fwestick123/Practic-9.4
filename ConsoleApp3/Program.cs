using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Circle CircleNormal = new Circle(24);
            CircleNormal.GetArea();

            Circle CircleStrange = new Circle(-2);
            CircleStrange.GetArea();
        }
    }
}
