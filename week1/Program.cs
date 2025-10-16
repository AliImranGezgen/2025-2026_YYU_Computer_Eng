namespace week1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Lutfen bir sayi giriniz :");
            int a = Convert.ToInt32(Console.ReadLine());
            Pozitifnegatif obje = new Pozitifnegatif();
            obje.kontrol(a);
        }
    }
}
