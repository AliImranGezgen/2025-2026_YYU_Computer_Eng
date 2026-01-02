using System.Runtime.InteropServices;
using firstClassExemple;
using pozitifNegatif;

namespace bicycle_exemple
{
    internal class Bicycle_exemple
    {
        static void Main(string[] args)
        { 
            Bicycle bike = new Bicycle(); //nesne üretme
            //sınıf çalıştırıldığı zaman yapıcı metod (const) çalışır ve hız 0 vites 2 olur.
            //çalıştırılmadığı durumda ise bellekte vites 1, hız 0 olarak kalır.
            bike.printStates();

            bike.gearChange(2);
            Console.WriteLine("Changed to gear 2.");
            bike.printStates();

            bike.speedUp(30);
            Console.WriteLine("Increased speed by 30.");
            bike.printStates();

            bike.applyBrakes(10);
            Console.WriteLine("Applied brakes to decrease speed by 10.");
            bike.printStates();
        }
    }
}
