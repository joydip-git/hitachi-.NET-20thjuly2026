using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceApp
{
    internal class Addition
    {
        public static int Add(int a, int b) => a + b;
        public static int Add(int a, int b, int c) => a + b + c;
        public static long Add(int a, int b, long c) => a + b + c;
        public static long Add(int a, long b, int c) => a + b + c;
    }
}
