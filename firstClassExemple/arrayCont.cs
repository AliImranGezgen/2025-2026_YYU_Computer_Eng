using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

internal class arrayCont
{
    public void arrayControl(string sentence, char search)
    {
        int size = sentence.Length;
        bool isThere = false;
        for (int i = 0; i < size; i++)
        {
            if (search == sentence[i])
            {
                Console.WriteLine("The searched character was found in the sentence.");
                isThere = true;
                break;  
            }
        }
        if (isThere == false)
        {
            Console.WriteLine("The searched character was not found in the sentence.");
        }
    }
}

