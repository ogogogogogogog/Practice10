using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice10
{
    public class Point
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        public Point(double value) : this(value, value) { }

        public Point() : this(0, 0) { }

        public void Show()
        {
            Console.WriteLine($"Точка: ({X}, {Y})");
        }
    }

}
