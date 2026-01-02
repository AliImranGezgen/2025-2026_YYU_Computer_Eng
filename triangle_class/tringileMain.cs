namespace triangle_class
{
    internal class tringileMain
    {
        static void Main(string[] args)
        {
            Triangle triangle = new Triangle();
            triangle.degerAlma();
            triangle.ComputeAngle3();
            Console.WriteLine("Angle 1: " + triangle.GetAngle1());
            Console.WriteLine("Angle 2: " + triangle.GetAngle2());
            triangle.ComputeAngle3();
            triangle.Rotated();
            Console.WriteLine("Triangle rotated.");
            Console.WriteLine("Angle 1: " + triangle.GetAngle1());
            Console.WriteLine("Angle 2: " + triangle.GetAngle2());
            triangle.ComputeAngle3();
        }
    }
}
