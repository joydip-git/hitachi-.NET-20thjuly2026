using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericApp
{
    internal class Operation<T1, T2, TResult> : IOperation<T1, T2, TResult> where T1 : struct where T2 : struct where TResult : class
    {
        public TResult Add(T1 a, T2 b)
        {
            return default(TResult);
        }
    }
}
