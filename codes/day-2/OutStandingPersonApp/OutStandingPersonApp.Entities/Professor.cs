namespace OutStandingPersonApp.Entities
{
    public class Professor : Person
    {
        public int BooksPublished { get; set; }
        public Professor()
        {

        }
        public Professor(string name, int booksPublished) : base(name)
        {
            BooksPublished = booksPublished;
        }

        public override bool IsOutstanding() => BooksPublished >= 5;

        //public string Print() => $"{Name}, {BooksPublished}";
        //public override string PrintInfo()
        //{
        //    return $"{base.PrintInfo()}, {BooksPublished}";
        //}
        public override string ToString() => $"{base.ToString()}, {BooksPublished}";
    }
}
