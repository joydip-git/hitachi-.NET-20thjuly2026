using System;

using CalculationLibrary;
using System.Collections.Generic;

using ExtensionLibrary;
using System.Linq;

Console.WriteLine("Hello, World!");

List<int> numbers = [1, 2, 3, 4, 5, 6, 7]; //2005 -2.0
numbers.Add(12);
numbers
    .Filter(x => x > 3)
    .ToList()
    .ForEach(x => Console.WriteLine(x));

SimpleCalculator calc = new();
Console.WriteLine(calc.Add(12, 3));
Console.WriteLine(calc.Subtract(12, 3));

ScietificCalculator scCalc = new();
Console.WriteLine(scCalc.Subtract(12, 3));



