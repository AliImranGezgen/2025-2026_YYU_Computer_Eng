using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnumsExemple
{
    enum BICIM : byte { Yatay, Dikey }
    internal class Enums1
    {
        public void diziyaz(Array dizi, BICIM b)
        {
            foreach (object item in dizi)
            {
                if (b == BICIM.Yatay)
                    Console.Write(item + " ");
                else
                    Console.WriteLine(item);
            }
        }

    }
}
