namespace OOPDemo.Entities
{
    public class Product
    {
        //private readonly int _IdField;
        //public int Id
        //{
        //    get => this._IdField;
        //    set => this._IdField = value;
        //}

        //automatic or auto-implemented property
        //property setter
        public int Id { get; } = 0;
        public string ModelName { get; set; } = "";

        string? name;
        public string? Name
        {
            get => name;
            set
            {
                if (value == null || value == string.Empty)
                {
                    throw new Exception("validation failed...");
                }
                name = value;
            }
        }

        public Product()
        {

        }

        public Product(int id) => this.Id = id;
        public Product(int id, string? name)
        {
            Id = id;
            Name = name;
        }

        public string Print() => $"{Id}, {Name}";

        //public void SetId(int id)
        //{
        //    this.Id = id;
        //}
    }
}
