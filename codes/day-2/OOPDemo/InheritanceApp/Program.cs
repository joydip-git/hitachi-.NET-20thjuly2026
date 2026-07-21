// See https://aka.ms/new-console-template for more information
//int a = 10;
//Print();
//local function
//void Print()
//{
//    //int x = 10;
//    Console.WriteLine("Hello, World!" + a);
//}
using InheritanceApp;

//Trainer.Location = "Bangalore";

Trainer trainer = new Trainer(1) { Name = "joydip", Subject = ".NET" };
Trainee trainee = new Trainee(1) { Name = "anil", Department = "DEpt" };

Printer.PrintInfo(trainer);
Printer.PrintInfo(trainee);

Addition.Add(12, 3);
Addition.Add(12, 3, 4);
Addition.Add(12, 3, 12345678912390);
Addition.Add(12, 12345678912390, 3);

class Printer
{
    public static void PrintInfo(Person person)
    {
        Console.WriteLine(person.Print());
    }
    //public static void PrintInfo(Trainer trainer)
    //{

    //}
    //public static void PrintInfo(Trainee trainee)
    //{

    //}
}


