namespace pozitiveNegative
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Lutfen bir sayi giriniz :");
            int a = Convert.ToInt32(Console.ReadLine());
            PositiveNegativeClass pozNegCont = new PositiveNegativeClass();
            pozNegCont.kontrol(a);
        }
    }
}