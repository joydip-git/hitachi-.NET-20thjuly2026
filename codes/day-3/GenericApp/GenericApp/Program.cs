// See https://aka.ms/new-console-template for more information
using GenericApp;

Console.WriteLine("Hello, World!");

Calculation calculation = new();
calculation.Add<int>(12, 13);
//calculation.Add<string>("a", "b");
//calculation.Add<int, long>(12, 123456789123);

Operation<int,int,string> op = new();
op.Add(12, 13);