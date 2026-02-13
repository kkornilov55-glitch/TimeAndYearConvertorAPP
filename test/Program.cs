using ClassLibraryForTimeAPP;

namespace test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Age age = new Age();


            string[] spawn = new string[3];
            spawn[0] = Console.ReadLine();
            spawn[1] = Console.ReadLine();
            spawn[2] = Console.ReadLine();

            string YearsAndMonthAndDays = age.CalcAge(spawn);

            Console.WriteLine(YearsAndMonthAndDays);
        }
    }
}
