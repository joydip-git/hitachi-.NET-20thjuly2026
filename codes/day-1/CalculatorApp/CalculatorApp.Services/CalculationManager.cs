using CalculatorApp.CalculationLogic;
using CalculatorApp.Models;

namespace CalculatorApp.Services
{
    public class CalculationManager
    {
        public CalculationOutput Calculate(int choice,int first, int second)
        {
            int? result = null;
            Calculation calculation = new();
            string methodName = null;
            switch (choice)
            {
                case 1:
                    result = calculation.Add(first, second);
                    methodName = nameof(calculation.Add);
                    break;

                case 2:
                    result = calculation.Subtract(first, second);
                    methodName = nameof(calculation.Subtract);
                    break;

                case 3:
                    result = calculation.Multiply(first, second);
                    methodName = nameof(calculation.Multiply);
                    break;

                case 4:
                    result = calculation.Divide(first, second);
                    methodName = nameof(calculation.Divide);
                    break;

                default:
                    result = null;
                    methodName = "NA";
                    break;
            }
            return new CalculationOutput(methodName, result);
        }
    }
}
