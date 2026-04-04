using System;
using System.Collections.Generic;
using System.Text;

namespace Task5
{
    internal class Class1
    {
        public int[] SortDescending(int[] arr)
        {
            Array.Sort(arr);
            Array.Reverse(arr);
            return arr;
        }
    }
}
