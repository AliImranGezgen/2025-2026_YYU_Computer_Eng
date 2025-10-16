using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

internal class Control
{
    public void diziKontrol(string cumle)
    {
        char aranan = 'ü';
        int size = cumle.Length;
        bool varMi = false;
        for (int i = 0; i < size; i++)
        {
            if (aranan == cumle[i])
            {
                Console.WriteLine("Aranan karakter cumle icerisinde bulundu.");
                varMi = true;
            }
        }
        if (varMi == false)
        {
            Console.WriteLine("Aranan karakter cumle icerisinde bulunamadi.");
        }
    }
}

