using CalculationLibrary;

namespace ExtensionLibrary
{
    public static class EnhancementExtensions
    {
        public static int Subtract(this ICalculation calc, int a, int b) => a - b;

        public static IEnumerable<T> Filter<T>(this IEnumerable<T> list, Predicate<T> logic)
        {
            IList<T> enumerable = [];
            foreach (var item in list)
            {
                if (logic(item))
                    enumerable.Add(item);
            }
            return enumerable;
            //return [];
        }
        //public static IEnumerable<T> Filter<T, TResult>(this HashSet<T> list, Func<T, TResult> logic)
        //{
        //    return [];
        //}
    }
}
