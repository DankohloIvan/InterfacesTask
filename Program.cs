using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1
            int[] elements = { 3, 5, 7, 2, 8, 1, 4 };

            Array array = new Array(elements);

            int lessCount = array.Less(5);
            Console.WriteLine($"Elements less 5: {lessCount}");

            int greaterCount = array.Greater(5);
            Console.WriteLine($"Elements greater 5: {greaterCount}");
            // 2
            array.ShowEven();
            array.ShowOdd();
        }
    }
}
