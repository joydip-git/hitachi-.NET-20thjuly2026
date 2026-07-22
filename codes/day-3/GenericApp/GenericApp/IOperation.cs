using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericApp
{
    internal interface IOperation<T1, T2, TResult> 
    {
        TResult Add(T1 a, T2 b);
    }
}
