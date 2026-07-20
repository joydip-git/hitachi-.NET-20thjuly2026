using CalculatorApp.Models;
using CalculatorApp.Services;
//static import: used to import statIC class name
using static CalculatorApp.UserInterface.Utilities.UiUtility;

char decision = 'n';
do
{
    //1. print menu
    PrintMenu();

    //2. ask user for choice
    int choice = GetChoice();

    //3. ask user to enter value to be used for calculation
    int first = GetValue("first");
    int second = GetValue("second");

    //4. calculate
    //Nullable<int> result = 0;
    CalculationManager manager = new();
    CalculationOutput output = manager.Calculate(choice, first, second);

    //5. print the output
    PrintOutput(output);

    //6. decide to continue
    DecideToContinue(ref decision);
}
while (decision != 'n');