using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace triangle_class
{
    internal class Triangle
    {
        private double angle1, angle2, computeAngle3;
        public Triangle() 
        {
            this.angle1 = 60.0;
            this.angle2 = 60.0;
        }
        public void degerAlma()
        {
            Console.Write("Ucgenin 1. acisini giriniz: ");
            angle1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ucgenin 2. acisini giriniz: ");
            angle2 = Convert.ToDouble(Console.ReadLine());
        }
        
        public double ComputeAngle3()
        {
            computeAngle3 = 180.0 - (angle1 + angle2);
            Console.WriteLine("Ucgenin 3. acisi: " + computeAngle3);
            return computeAngle3;
        }

        public double GetAngle1()
        {
            return angle1;
        }
        public double GetAngle2()
        {
            return angle2;
        }

        public void Rotated()
        {
            double bir = angle1, iki = angle2;
            angle1 = computeAngle3;
            angle2 = bir;
            computeAngle3 = iki;
        }
    }
}
