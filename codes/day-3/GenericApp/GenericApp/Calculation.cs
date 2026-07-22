using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericApp
{
    internal class Calculation
    {
        public  void Add<T>(T a, T b) where T:struct
        {
           
        }
        public void Add<T1, T2>(T1 a, T2 b) where T1: class where T2: class
        {

        }
    }
}
