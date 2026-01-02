using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using firstClassExemple;
using pozitifNegatif;

namespace bicycle_exemple
{
    internal class Bicycle
    {
        int speed = 0;
        int gear = 1;
        public Bicycle()
        {
            speed = 0;
            gear = 2;
        }
        public void gearChange(int newGear)
        {
            gear = newGear;
        }
        public void speedUp(int increment)
        {
            speed += increment;
        }
        public void applyBrakes(int decrement)
        {
            speed -= decrement;
        }
        public void printStates()
        {
            Console.WriteLine("Gear : {0}",gear);
            Console.WriteLine("Speed : {0}",speed);
        }
    }
}
