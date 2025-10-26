using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp44
{
    public class Program
    {
        public static void Main(string[] args)
        {

            Random rnd = new Random();

            Point p1 = new Point(1.0, 2.0);
            Point p2 = new Point(5.0, 6.0);


            Console.WriteLine($"the first point is: {p1}");
            Console.WriteLine($"the sec point is: {p2}");

            double distance = p1.Distance(p2);
            Console.WriteLine($"the distance between the two points are : {distance}");

            Console.WriteLine("-----------------------");

            Rectanangle rect = new Rectanangle(p1,p2);
            Console.WriteLine(rect);
            Console.WriteLine(rect.Area());
            Console.WriteLine(rect.surface());

            Console.WriteLine("-----------------------");

            Point[] points =
            {
                new Point(rnd.Next(0,100), rnd.Next(0,100)),
                new Point(rnd.Next(0,100), rnd.Next(0,100)),
                new Point(rnd.Next(0,100), rnd.Next(0,100)),
                new Point(rnd.Next(0,100), rnd.Next(0,100)),
                new Point(rnd.Next(0,100), rnd.Next(0,100)),
                new Point(rnd.Next(0,100), rnd.Next(0,100)),
                new Point(rnd.Next(0,100), rnd.Next(0,100)),
                new Point(rnd.Next(0,100), rnd.Next(0,100)),
                new Point(rnd.Next(0,100), rnd.Next(0,100)),
            }; 
            for (int i = 0; i < points.Length; i++)
            {
                Console.WriteLine(points[i]);
            }

            Console.WriteLine("-----------------------");

            Array.Sort(points, delegate (Point p31, Point p22)
            {
                
                return p31.CompareTo(p22);
            });
            
            for (int i = 0; i < points.Length; i++)
            {
                Console.WriteLine(points[i]);
            }
        }
    }
}
