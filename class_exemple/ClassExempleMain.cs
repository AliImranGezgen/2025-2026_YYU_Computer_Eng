namespace class_exemple
{
    internal class ClassExempleMain
    {
        static void Main(string[] args)
        {
            //------------------------------------------
            Console.WriteLine("SquareExemple sınıfı örnekleri:");
            Square1 d = new Square1();

            d.SetEn(10);
            d.SetBoy(20);
            int alansonuc=d.Alan();
            Console.WriteLine("Alan: " + alansonuc);

            d.SetEn(15);
            d.SetBoy(25);
            alansonuc = d.Alan();
            Console.WriteLine("Alan: " + alansonuc);
            Console.WriteLine("En:" + d.GetEn());
            Console.WriteLine("Boy:" + d.GetBoy());

            //------------------------------------------

            Console.WriteLine("------------------------------------------");
            Square2 d2 = new Square2();
            d2.En = 30;
            d2.Boy = 40;
            alansonuc = d2.Alan();
            Console.WriteLine("en: " + d2.En);
            Console.WriteLine("Alan: " + alansonuc);

            //------------------------------------------
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("TimeExemple sınıfı örnekleri:");

            TimeExemple time1 = new TimeExemple();
            time1.Yazdir();

            TimeExemple time2 = new TimeExemple(35,12,12);
            time2.Yazdir();

            TimeExemple time3 = new TimeExemple(time2);
            time3.Yazdir();

            //------------------------------------------
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("DestructorExemple sınıfı örnekleri:");
            DestructorExemple destructor = new DestructorExemple();
            Console.WriteLine("Program sonlandı.");
        }
    }
}
