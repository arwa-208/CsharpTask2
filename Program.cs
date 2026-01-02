using System.Transactions;

namespace CsharpTask2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            int number= int.Parse(Console.ReadLine());

            if (number % 2 == 0)

            {
                Console.WriteLine("Even");
            }
            else
            {
                Console.WriteLine("Odd");
            }

        }
    }
}
