namespace InheritanceApp
{
    internal class Person
    {
        public int Id { get; }
        public string Name { get; set; } = "";
        public static string Location { get; } = "";
        static Person()
        {
            Location = "Bangalore";
        }

        public Person(int id) => this.Id = id;

        public virtual string Print() => $"{Id}, {Name}, {Location}";
    }
}
