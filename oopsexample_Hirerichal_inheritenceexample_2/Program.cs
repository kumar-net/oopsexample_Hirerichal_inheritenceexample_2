namespace oopsexample_Hirerichal_inheritenceexample_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ChildFirst first = new ChildFirst();
            // Displaying Child Name and Father Name for
            // ChildFirst
            string FirstChildName = first.FirstChildDName();
            string FatherName = first.FatherName();
            Console.WriteLine("===========================================");
            Console.WriteLine("My name is " + first.FirstChildDName() + " My father name is " + first.FatherName());
            ChildSecond second = new ChildSecond();
            // Displaying Child Name and Father Name for
            // ChildSecond
            Console.WriteLine("My name is " + second.SecondChildDName() + " My father name is " + second.FatherName() + ".");
            Console.WriteLine("===========================================");
            Console.ReadLine();
        }
    }
}
/*output:
 ==============================================
My name is Sunil My father name is Anil
My name is Nikhil My father name is Anil.
==============================================



*/
