using System;
using System.Collections.Generic;
using System.Linq;

namespace FirstCSOop
{
    public class TestProblem2
    {
        public static IEnumerable<int> merge(IEnumerable<int> input1,
                                             IEnumerable<int> input2,
                                             IEnumerable<int> input3,
                                             IEnumerable<int> input4)
        {
            // Intersect all four lists, then filter for multiples of 10
            return input1
                .Intersect(input2)
                .Intersect(input3)
                .Intersect(input4)
                .Where(x => x % 10 == 0);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var list1 = Enumerable.Range(1, 15);                              // 1 to 15
            var list2 = Enumerable.Range(1, 21).Select(x => x * 2);           // 2 to 42 evens
            var list3 = Enumerable.Range(0, 10).Select(x => 3 + (x * 2));     // 3 to 21 odds
            var list4 = Enumerable.Range(1, 21).Select(x => x * 5);           // 5 to 105 multiples of 5

            var answer = TestProblem2.merge(list1, list2, list3, list4);

            Console.WriteLine("--- Merged Output (Multiples of 10 in All Lists) ---");
            foreach (int i in answer)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
