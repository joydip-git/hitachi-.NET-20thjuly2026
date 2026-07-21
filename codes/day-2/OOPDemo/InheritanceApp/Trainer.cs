namespace InheritanceApp
{
    internal class Trainer : Person
    {
        public string Subject { get; set; } = "";
        public Trainer(int id) : base(id)
        {

        }

        public sealed override string Print() => $"{base.Print()}, {Subject}";
    }
}
