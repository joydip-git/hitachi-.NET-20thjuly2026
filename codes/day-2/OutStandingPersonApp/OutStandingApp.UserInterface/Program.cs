using OutStandingPersonApp.Entities;

//collection initialzer
Person[] people = 
    [
        new Professor{ Name="anil", BooksPublished=6},
        new Professor{ Name="sunil", BooksPublished=4},
        new Student{ Name="mahesh", Marks=78},
        new Student{ Name="suresh", Marks=87}
    ];

foreach (Person item in people)
{
    if (item.IsOutstanding())
    {
        /*
        if(item is Professor prof)
        {
            //Professor prof = item as Professor;
            Console.WriteLine(prof.Print());
        } 
        if(item is Student student)
        {
            Console.WriteLine(student.Show());
        }
        */
        //Console.WriteLine(item.PrintInfo());
        //Console.WriteLine(item.ToString());

        //ToString() is called implicitly when you try to print onject reference
        Console.WriteLine(item);
    }
}
