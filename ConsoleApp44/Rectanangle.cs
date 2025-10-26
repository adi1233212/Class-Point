using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp44
{
    internal class Rectanangle
    {
        Point p1 = new Point();
        Point p2 = new Point();

        public Rectanangle(Point p1, Point p2)
        {
            this.p1 = new Point(p1);
            this.p2 = new Point(p2);
        }

        public double Area()
        {
            double height = Math.Abs(p1.GetY() - p2.GetY());
            double Length = Math.Abs(p1.GetX() - p2.GetX());
            return (Length * 2 + height * 2);
        }

        public double surface()
        {
            double height = Math.Abs(p1.GetY() - p2.GetY());
            double Length = Math.Abs(p1.GetX() - p2.GetX());
            return (height * Length);
        }

        public override string ToString()
        {
            return $"({this.p1},{this.p2})";
        }


    }
}
