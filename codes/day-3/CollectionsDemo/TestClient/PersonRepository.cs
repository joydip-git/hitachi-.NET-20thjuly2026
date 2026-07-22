using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestClient
{
    public class PersonRepository
    {
        HashSet<Person> people = 
            [
            new Person { Name = "anil", Id = 1 },
            new Person { Name = "sunil", Id = 2 }
            ];

        public PersonRepository() => People = people;
        public ICollection<Person> People { get; private set; } 
    }
}
