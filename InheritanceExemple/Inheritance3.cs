using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceExemple
{
    class Memeli
    {
        protected double Boy;
        protected double Agirlik;
        public Memeli()
        {
            Console.WriteLine("Memeli hayvan oluşturuldu");
        }
        public Memeli(string x)
        {
            Console.WriteLine($"{x} Memeli hayvan oluşturuldu");
        }
        public void ozellikgoster()
        {
            Console.WriteLine("Boy: " + Boy);
            Console.WriteLine("Agirlik: " + Agirlik);
        }
    }
    class Kedi : Memeli
    {
        public string Turu;
        public Kedi()
        {
            Console.WriteLine("Kedi oluşturuldu");
        }
        public Kedi(string x) : base(x)
        {
            Console.WriteLine($"{x} kedi oluşturuldu");
        }
        public void BoyGoster()
        {
            Console.WriteLine("Boy: " + Boy);
        }
    }
}
