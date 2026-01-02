using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace firstClassExemple
{
    public class exempleRunClass
    {
        public void processRun()
        {
            Process process = new Process();
            Console.Write("Please enter a number: ");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.Write("Please enter the second number: ");
            int y = Convert.ToInt32(Console.ReadLine());
            int conclusion = process.collection(x, y);
            Console.WriteLine("Result of your transaction : {0}", conclusion);
        }

        public void arrayContRun()
        {
            arrayCont arrayCont = new arrayCont();
            Console.WriteLine("Please enter a sentence:");
            string? sentenceInput = Console.ReadLine();
            if (sentenceInput == null)
            {
                Console.WriteLine("No input provided. Exiting.");
                return;
            }
            string sentence = sentenceInput;
            Console.WriteLine("Please enter a character to search for in the sentence:");
            string? searchInput = Console.ReadLine();
            if (string.IsNullOrEmpty(searchInput))
            {
                Console.WriteLine("No character input provided. Exiting.");
                return;
            }
            char search = Convert.ToChar(searchInput);
            arrayCont.arrayControl(sentence, search);
        }
    }
}
