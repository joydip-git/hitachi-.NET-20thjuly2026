using CollectionsDemo;
//using System;
//using System.Collections.Generic;

/*
List<int> numbers = new List<int>();
numbers.Add(12);
numbers.Add(12);
numbers.Add(13);
numbers.Add(14);
numbers.Add(2);

Console.WriteLine(numbers.Capacity);
Console.WriteLine(numbers.Count);

for (int i = 0; i < numbers.Count; i++)
{
    Console.WriteLine(numbers[i]);
}

foreach (int item in numbers)
{
    Console.WriteLine(item);
}

IEnumerator<int> enumerator = numbers.GetEnumerator();
while (enumerator.MoveNext())
{
    Console.WriteLine(enumerator.Current);
}

HashSet<int> set = new();
set.Add(12);
set.Add(12);
set.Add(1);
Console.WriteLine("\n\n\n");
foreach (int item in set)
{
    Console.WriteLine(item);
}

HashSet<Person> people = [];
people.Add(new Person { Name = "anil", Id = 1 }); //GetHashCode() -> 1234
people.Add(new Person { Name = "sunil", Id = 2 }); //GetHashCode() -> 2456
people.Add(new Person { Name = "anil", Id = 1 }); //GetHashCode() -> 1234

//implicitly typed local variable (x)
var x = 10;

foreach (var item in people)
{
    Console.WriteLine(item);
}
*/
//Dictionary<int, string> dictionary = [];
SortedDictionary<int, string> dictionary = [];
dictionary.Add(1, "sunil"); //new KeyVauePair<int,string>(1,"sunil");
dictionary.Add(3, "joy");
dictionary.Add(2, "anil");

//if the key exists an ArgumentException will be thrown
//dictionary.Add(2, "vishal");

//if the key exists the value will vbe updated
//if the key doesn't exist the new key and value will be added
dictionary[2] = "Vishal";

foreach (KeyValuePair<int,string> item in dictionary)
{
    Console.WriteLine($"{item.Key}:{item.Value}");
}

//numbers.Insert()

    //MyList<int> values = new();
    //values.Add(12);
    //values.Add(1);
    //values.Add(13);


class MyList<T>
{
    private T[] elements;
    int index;
    public int Capacity => elements.Length;
    public int Count => index;
    public MyList() => elements = new T[4];

    public void Add(T element)
    {
        if (index == elements.Length)
        {
            T[] copy = [.. elements];
            elements = new T[elements.Length * 2];
            copy.CopyTo(elements, 0);
        }
        elements[index] = element;
        index++;
    }
}
