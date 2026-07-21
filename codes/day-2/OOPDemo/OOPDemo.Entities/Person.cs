namespace OOPDemo.Entities
{
    public class Person
    {
        //data members
        readonly int id;
        string? name;
        static string location = "Bangalore";

        //just to assign ONLY static data
        //always executed before any other constructor implicitly
        //executed ONLY once, the very firt time you "touch" the class (either you create first instance or you access any static member)
        //it can't be overloaded as it is never invoked explicitly
        //DON'T mention any access specifier
        static Person()
        {
            location = "Bangalore";
        }

        //default or parameterless constructor
        public Person()
        {

        }

        //parameterized constructor
        //public Person(int id) => this.id = id;

        //name -> optional argument with default value
        public Person(int id, string? name = null)
        {
            this.id = id;
            this.name = name;
        }

        //property (read-write)
        public string? Name
        {
            //public void SetName(string? value) => this.name = value;
            //set accessor
            //set { this.name = value; }
            set => this.name = value;
            //public string? GetName() => this.name;
            //get { return this.name; }
            get => this.name;
        }

        //public void SetId(int id) => this.id = id;

        //read-only property
        //public int GetId() => this.id;
        //public int Id
        //{
        //    get => this.id;
        //}

        public int Id => this.id;

        public string Print() => $"{this.id}, {this.name}, {location}";
    }
}
