using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceExemple
{
    class Insan
    {
        private int Tc { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        protected int Maas { get; set; }
    }
    class Ogretmen : Insan
    {
        public void DersVer()
        {
            Maas = 12;
            Ad = "Ahmet";
            Console.WriteLine($"{Ad} Ders veriliyor...");
        }
    }
    class Ogrenci : Insan   // Kalıtım operatörü : dır,Kul. biçimi--> Türeyen sınıf:Taban sınıf
    {
        public void DersAl()
        {
            Console.WriteLine("Ders alınıyor...");
        }
    }
}
