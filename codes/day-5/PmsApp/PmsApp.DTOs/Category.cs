namespace PmsApp.DTOs
{
    public class Category
    {
        public int CategoryId { get; set; }
        public required string CategoryName { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}
