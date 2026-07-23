// See https://aka.ms/new-console-template for more information
using System.Reflection;

Console.WriteLine("Hello, World!");

//2. instantiatng a delegate with "reference" to the method (name of the name is used as reference to the method)
CalDel cdAdd = Calculation.Add;
CalDel cdSub = new Calculation().Subtract;

//anonymous method (2005 -2.0)
CalDel cdMulti = delegate (int x, int y)
{
    return x * y;
};

//lambda expression (2007 -3.0) => way of writing the anonymous method
//lambda expression: (list of arguments) => { //body}
//lambda expression: (list of arguments) => expression body 
//CalDel cdDiv = (int x, int y) => x / y;
CalDel cdDiv = (x, y) => x / y;

//Console.WriteLine(cdAdd.Target ?? "NA");
//Console.WriteLine(cdAdd.Method.Name);
//Console.WriteLine("\n\n");
//Console.WriteLine(cdSub.Target??"NA");
//Console.WriteLine(cdSub.Method.Name);

Console.WriteLine("\n\n");
//3. invocation
CallDelegate(cdAdd);
CallDelegate(cdSub);
CallDelegate(cdMulti);
CallDelegate(cdDiv);
//Console.WriteLine(cdAdd(12, 13));
//Console.WriteLine(cdSub.Invoke(12, 3));

static void CallDelegate(CalDel cd)
{
    Console.WriteLine(cd.Target ?? "NA");
    Console.WriteLine(cd.Method.Name);
    Console.WriteLine(cd.Invoke(12, 3));
}
class Calculation
{
    public static int Add(int x, int y) => x + y;
    public int Subtract(int x, int y) => x - y;
}

//1. declaration
//Note: the delegate a method(s) to invoke using the delegate should have same signature
delegate int CalDel(int a, int b);

/*
class CalDel:MulticastDelegate //:Delegate:Object
{
    private MethodInfo _method;
    private object? _target;
    private Delegate[] _invocationList;

    public MethodInfo Method => _method;
    public Object? Target => _target;

    public CalDel(MethodInfo method, object? target)
    {
        _method = method;
        _target = target;
    }

    public int Invoke(int a, int b)
    {
        if (_target != null)
        {
            return (int)_method.Invoke(_target, [a, b]);
        }
        else
            return (int)_method.Invoke(null, [a, b]);
    }
    public Delegate[] GetInvocationList() => _invocationList;
}
*/
