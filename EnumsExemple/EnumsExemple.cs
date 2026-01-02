namespace EnumsExemple
{
    enum NOT { Pekiyi = 5, İyi, Orta, gecersiz, zayıf }
    internal class EnumsExemple
    {
        static void Main(string[] args)
        {
            int[] a = new int[15];
            Enums1 e1 = new Enums1();
            e1.diziyaz(a, BICIM.Yatay);
            e1.diziyaz(a, BICIM.Dikey);

            //------------------------------------------------------
            Console.WriteLine("--------------------------------");
            Console.WriteLine((int)NOT.zayıf);
        }
    }
}
