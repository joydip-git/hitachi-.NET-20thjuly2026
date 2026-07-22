// See https://aka.ms/new-console-template for more information

//source of data
using System.Reflection;

List<int> numbers = [1, 5, 3, 7, 2, 4, 0, 8, 9, 6];
List<string> people = ["anil", "sunil", "joydip"];

//Predicate<int> isEvenLogic = x => x % 2 == 0;
//Comparison<int> isGreater = (a, b) => a - b;
//Action<int> printLogic = x => Console.WriteLine(x);

//Func<int, bool> isOddLogic = x => x % 2 != 0;
//Func<int, int, int> isLesser = (a, b) => b - a;

IEnumerable<int> evenNumbers = numbers.Where(x => x % 2 != 0);
IOrderedEnumerable<int> sortedEvenNumbers = evenNumbers.OrderBy(x => x);
List<int> result = sortedEvenNumbers.ToList();
result.ForEach(x => Console.WriteLine(x));

//Method syntax
numbers
    .Where(x => x % 2 != 0)
    .OrderBy(x => x)
    .ToList()
    .ForEach(x => Console.WriteLine(x));

//query syntax
var query = from x in numbers
            where x % 2 == 0
            orderby x ascending
            select x;

//query.ToList().ForEach(x => Console.WriteLine(x));
foreach (var item in query)
{
    Console.WriteLine(item);    
}


//Type logicType = typeof(Logic);
//MethodInfo? isevenInfo = logicType.GetMethod(nameof(Logic.IsEven));
//Console.WriteLine(isevenInfo?.Invoke(null, [12]));

//Logic logic = (Logic)Activator.CreateInstance(logicType);
//MethodInfo? oddInfo = logicType.GetMethod(nameof(logic.IsOdd));
//Console.WriteLine(oddInfo?.Invoke(logic, [3]));

//2. delegate storing the reference of IsEven method (the name of the method acts as reference to the method)
//LogicSupplier<int> evenLogic = new LogicSupplier(Logic.IsEven);
//Logic logic = new();
//LogicSupplier<int> oddLogic = logic.IsOdd;
//evenLogic(12);

//anonymous method
//LogicSupplier<int> greaterLogic = delegate (int x) { return x > 5; };

//Lambda expression: shorthand style or expression to represent an anonymous method
//LogicSupplier<int> greaterLogic = (int x) => { return x > 5;};
//LogicSupplier<int> greaterLogic = (x) => x > 5;

//Filter is a PURE function which does not mutate (Change) the passed source of data, but returns a new list consisting of odd numbers
//pass the source of data
//pass the logic too
//List<int> evenNumbers = Filter(numbers, oddLogic);
//List<int> evenNumbers = Filter<int>(numbers, (x) => x % 2 == 0);
//List<int> oddNumbers = Filter<int>(numbers, (x) => x % 2 != 0);
//List<int> sortedEvenNumbers = SortElements(evenNumbers, (a, b) => a - b);
//ForEach(evenNumbers, (a) => Console.WriteLine(a));
//ForEach(sortedEvenNumbers, (num) => Console.WriteLine(num));

//List<string> filteredPeople = Filter<string>(
//    people,
//    name => name.ToLower().Contains('n')
//    );
//ForEach(filteredPeople, (p) => Console.WriteLine(p));

//static List<int> Filter(List<int> input, LogicSupplier logic)
//{
//    List<int> result = [];
//    foreach (var item in input)
//    {
//        bool isTrue = logic(item);
//        if (isTrue)
//            result.Add(item);
//    }
//    return result;
//}

static void ForEach<T>(List<T> input, ForEachFn<T> logic)
{
    foreach (var item in input)
    {
        logic(item);
    }
}
static IEnumerable<T> Filter<T>(List<T> input, LogicSupplier<T> logic)
{
    List<T> result = [];
    foreach (var item in input)
    {
        bool isTrue = logic(item);
        if (isTrue)
            result.Add(item);
    }
    return result;
}

static IEnumerable<T> SortElements<T>(List<T> input, CompareFn<T> compare)
{
    List<T> copy = [.. input];
    for (int i = 0; i < copy.Count; i++)
    {
        for (int j = i + 1; j < copy.Count; j++)
        {
            if (compare(copy[i], copy[j]) > 0)
            {
                T temp = copy[i];
                copy[i] = copy[j];
                copy[j] = temp;
            }
        }
    }
    return copy;
}

class Logic
{
    public static bool IsEven(int number) => number % 2 == 0;
    public bool IsOdd(int number) => number % 2 != 0;
}

//1. declaration
//this delegate can be used to hold reference of and invoke any method with
//argument type: one and of type int
//return type: bool
//delegate bool LogicSupplier(int x);
delegate bool LogicSupplier<in TInput>(TInput x);// where TInput : notnull;
delegate int CompareFn<in T>(T x, T y);
delegate void ForEachFn<in T>(T a);



