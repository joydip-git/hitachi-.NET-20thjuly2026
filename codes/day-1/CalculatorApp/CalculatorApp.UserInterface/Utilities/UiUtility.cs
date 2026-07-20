using CalculatorApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApp.UserInterface.Utilities
{
    internal static class UiUtility
    {
        public static void PrintMenu() => Console.WriteLine("1. Add\n2. Subtract\n3. Multiply\n4. Divide");

        public static int GetChoice()
        {
            Console.Write("enter choice[1/2/3/4]: ");
            int choice = int.Parse(Console.ReadLine() ?? "1");
            return choice;
        }

        public static int GetValue(string message)
        {
            Console.Write($"\nenter {message} value: ");
            int value = int.Parse(Console.ReadLine() ?? "0");
            return value;
        }

        public static void PrintOutput(CalculationOutput output)
        {
            if (output.Result.HasValue)
                Console.WriteLine($"result of {output.MethodName} operation is: {output.Result}");
            else
                Console.WriteLine("no operation performed");
        }

        public static void DecideToContinue(ref char decisionValue)
        {
            Console.Write("\ncontinue[y/Y/n/N]?");
            decisionValue = char.Parse(Console.ReadLine() ?? "y");
            if (char.IsUpper(decisionValue))
                decisionValue = char.ToLower(decisionValue);            
        }
    }
}
