namespace InheritanceExemple
{
    internal class InheritanceMain
    {
        static void Main(string[] args)
        {
            Ogretmen ogt = new Ogretmen();
            ogt.Ad = "Betül";
            Ogrenci ogrenci = new Ogrenci();
            ogrenci.Ad = "Yusuf";

            Insan ins = new Insan();

            //-----------------------------
            Kedi kedi = new Kedi("Van");
        }
    }
}
