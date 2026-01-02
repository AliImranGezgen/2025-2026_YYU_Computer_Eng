using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class PositiveNegativeClass
{
    public void kontrol(int a)
    {
        if (a > 0)
        {
            Console.WriteLine($"{a} Sayimiz Pozitif");
        }
        else if (a < 0)
        {
            Console.WriteLine($"{a} Sayimiz Negatif");
        }
        else
        {
            Console.WriteLine($"{a} Sayimiz Notr");
        }
    }
}
