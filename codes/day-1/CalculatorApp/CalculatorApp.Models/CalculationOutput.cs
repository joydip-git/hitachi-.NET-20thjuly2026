namespace CalculatorApp.Models
{
    //public class CalculationOutput
    //{
    //    string methodName;
    //    int? result;

    //    public CalculationOutput(string methodName, int? result)
    //    {
    //        this.methodName = methodName;
    //        this.result = result;
    //    }

    //    public string MethodName() => methodName;
    //    public int? Result() => result;

    //}

    public record CalculationOutput(string MethodName, int? Result);
}
