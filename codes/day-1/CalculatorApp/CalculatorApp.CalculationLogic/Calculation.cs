namespace CalculatorApp.CalculationLogic
{
    /// <summary>
    /// class with calculation functionalities
    /// </summary>
    public class Calculation
    {
        /// <summary>
        /// method to add two integers
        /// </summary>
        /// <param name="a">first value</param>
        /// <param name="b">second</param>
        /// <returns>
        /// added value (an integer)
        /// </returns>
        public int Add(int a, int b) => a + b;

        /// <summary>
        /// method to subtract a number from another two integers
        /// </summary>
        /// <param name="a">first value</param>
        /// <param name="b">second</param>
        /// <returns>
        /// subtracted value (an integer)
        /// </returns>
        public int Subtract(int a, int b) => a - b;

        /// <summary>
        /// method to multiply a number by another (two integers)
        /// </summary>
        /// <param name="a">first value</param>
        /// <param name="b">second</param>
        /// <returns>
        /// multiplied value (an integer)
        /// </returns>
        public int Multiply(int a, int b) => a * b;

        /// <summary>
        /// method to divide  number by another (two integers)
        /// </summary>
        /// <param name="a">first value</param>
        /// <param name="b">second</param>
        /// <returns>
        /// division value (an integer)
        /// </returns>
        public int Divide(int a, int b) => a / b;
    }
}
