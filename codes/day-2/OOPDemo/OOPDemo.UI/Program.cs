using OOPDemo.Entities;

Person? person = null;
//person?.GetHashCode();
person = new Person(1, "anil");

Person? person1 = null;
//person?.GetHashCode();
person1 = new Person(2);
person1.Name = "sunil";
Console.WriteLine(person1.Name);

Console.WriteLine(person.Print());
Console.WriteLine(person1.Print());

Product dell = new(1);
//dell.Id = 1;
dell.Name = "dell xps";

//object initializer
Product oneplus = new(2)
{
    //Id = 2,
    Name = "one plus 13"
};

Console.WriteLine(dell.Print());
Console.WriteLine(oneplus.Print());



