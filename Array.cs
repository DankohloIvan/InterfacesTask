using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Array : ICalc
    {
        private int[] elements;

        public Array(int[] elements)
        {
            this.elements = elements;
        }

        public int Less(int valueToCompare)
        {
            int count = 0;
            foreach (var element in elements)
            {
                if (element < valueToCompare)
                {
                    count++;
                }
            }
            return count;
        }

        public int Greater(int valueToCompare)
        {
            int count = 0;
            foreach (var element in elements)
            {
                if (element > valueToCompare)
                {
                    count++;
                }
            }
            return count;
        }

        public void ShowEven()
        {
            Console.WriteLine("Evens:");
            foreach (var element in elements)
            {
                if (element % 2 == 0)
                {
                    Console.WriteLine(element);
                }
            }
        }

        public void ShowOdd()
        {
            Console.WriteLine("Odds:");
            foreach (var element in elements)
            {
                if (element % 2 != 0)
                {
                    Console.WriteLine(element);
                }
            }
        }
    }
}
