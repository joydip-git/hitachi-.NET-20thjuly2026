namespace OutStandingPersonApp.Entities
{
    public abstract class Person
    {
        public required string Name { get; set; }

        public Person()
        {
            
        }
        public Person(string name)
        {
            Name = name;
        }

        public abstract bool IsOutstanding();
    }
}
