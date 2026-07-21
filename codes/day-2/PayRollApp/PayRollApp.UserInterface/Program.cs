// See https://aka.ms/new-console-template for more information
using PayRollApp.Models;

//1. ask user about the no of employee instances to create
int count = GetEmployeeCount();

//2. create a storage
WeakReference<Employee?[]> employeesReference = new WeakReference<Employee?[]>(new Employee?[count]);

Employee?[]? employees;
//3. create and save employee instances in the array
bool done = employeesReference.TryGetTarget(out employees);
if (done && employees != null)
{
    SaveEmployee(employees);

    //4. Iterate throgh the storage and calculate salary of every employee and print
    PrintPaySlip(employees);
}
else
{
    Console.WriteLine("lost the storage....");
}

employees = null;



GC.Collect();

static int GetEmployeeCount()
{
    Console.Write("No of employees: ");
    return int.Parse(Console.ReadLine() ?? "2");
}
static void PrintChoices() => Console.WriteLine("\n1. Developer\n2. Hr");

static int GetChoice()
{
    Console.Write("\nEnter Choice[1/2]: ");
    return int.Parse(Console.ReadLine() ?? "1");
}
static void SaveEmployee(Employee?[] employees)
{
    for (int index = 0; index < employees?.Length; index++)
    {
        PrintChoices();
        int choice = GetChoice();
        Employee? employee = Create(choice);
        employees[index] = employee;
    }
}
static Employee? Create(int choice)
{
    Console.Write("\nEnter Id: ");
    int id = int.Parse(Console.ReadLine() ?? "0");

    Console.Write("Enter Name: ");
    string name = Console.ReadLine() ?? "NA";

    Console.Write("Enter Basic Payment: ");
    decimal basic = decimal.Parse(Console.ReadLine() ?? "0");

    Console.Write("Enter Da Payment: ");
    decimal da = decimal.Parse(Console.ReadLine() ?? "0");

    Console.Write("Enter Hra Payment: ");
    decimal hra = decimal.Parse(Console.ReadLine() ?? "0");

    Employee? employee;

    switch (choice)
    {
        case 1:
            Console.Write("Enter Incentive Payment: ");
            decimal incentive = decimal.Parse(Console.ReadLine() ?? "0");
            employee = new Developer(id) { Name = name, BasicPay = basic, DaPay = da, HraPay = hra, IncentivePay = incentive };
            break;

        case 2:
            Console.Write("Enter Gratuity Payment: ");
            decimal gratuity = decimal.Parse(Console.ReadLine() ?? "0");
            employee = new Hr(id) { Name = name, BasicPay = basic, DaPay = da, HraPay = hra, GratuityPay = gratuity };
            break;

        default:
            employee = null;
            break;
    }
    return employee;
}

static void PrintPaySlip(Employee?[] employees)
{
    foreach (Employee? employee in employees)
    {
        employee?.CalculateTotalSalary();
        if (employee != null)
        {
            Console.WriteLine($"Total Salary of {employee.Name} is {employee.TotalPay}");
        }
    }

}
