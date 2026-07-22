namespace OutStandingPersonApp.Entities
{
    public class Student : Person
    {
        public double Marks { get; set; }
        public Student()
        {

        }
        public Student(string name, double marks) : base(name)
        {
            Marks = marks;
        }

        public override bool IsOutstanding() => Marks >= 85;

        //public string Show() => $"{Name}, {Marks}";
        //public override string PrintInfo()
        //{
        //    return $"{base.PrintInfo()}, {Marks}";
        //}

        public override string ToString() => $"{base.ToString()},{Marks}";
    }
}

