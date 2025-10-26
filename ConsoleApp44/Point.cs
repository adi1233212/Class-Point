using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp44
{
    internal class Point
    { 
        private double x;
        private double y;
        public Point(double x, double y)
        {
            this.x = x;
            this.y = y;
        }
        public Point (Point other)
        {
            this.x=other.x;
            this.y=other.y;
        }
        public Point() : this(0, 0) { }

        public double GetX() { return this.x; }
        public double GetY() { return this.y; }
        public void SetX(double x) { this.x = x; }
        public void SetY(double y) { this.y = y; }
        public override string ToString()
        {
            return $"({this.x},{this.y})";
        }

        public double Distance(Point other)
        {
            return Math.Sqrt(Math.Pow(this.x - other.GetX(), 2) + Math.Pow(this.y - other.y, 2));
        }
        public Point Middle(Point other)
        {
            double midX = (this.x + other.x) / 2.0;
            double midY = (this.y + other.GetY()) / 2.0;
            Point p = new Point(midX, midY);
            return p;
        }
        public int CompareTo(Point p)
        {
            if (this.x != p.x)
                return (int)(this.x - p.x);
            else
                return (int)(this.y - p.y);
        }
    }
}
