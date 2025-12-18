using System;
using System.Collections.Generic;
using System.Linq;

namespace FirstCSOop
{
    public class Problem1
    {
        public static IEnumerable<int> myFilter(IEnumerable<int> input)
        {
            return input
                .Where(x => !(x > 50 && x % 5 == 0)) // remove multiples of 5 > 50
                .Select(x => x * x * x)              // cube each number
                .Where(cubed => cubed % 2 != 0);     // remove even cubes
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random(5);
            var listForProblem = Enumerable.Range(1, 100).Select(i => rnd.Next() % 101);
            var answer = Problem1.myFilter(listForProblem);

            Console.WriteLine("--- Filtered Output ---");
            foreach (int i in answer)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
