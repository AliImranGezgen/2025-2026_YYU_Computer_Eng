using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace class_exemple
{
    internal class DestructorExemple
    {
        public DestructorExemple()
        {
            // Constructor
            Console.WriteLine("Constructor çağrıldı.");
        }
        int i;
        public int MyProperty { get; set; }
        ~DestructorExemple()
        {
            // Destructor, Yıkıcı metot
            Console.WriteLine("Destructor çağrıldı.");
        }
    }
}
