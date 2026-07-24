namespace PmsApp.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public required string ProductName { get; set; }
        public string? Description { get; set; }
        public required string ProductCode { get; set; }
        public required DateOnly ReleaseDate { get; set; }
        public decimal Price { get; set; }
        public decimal StarRating { get; set; }
        public string? ImageUrl { get; set; }
        public int? CategoryId { get; set; }

        //navigation property
        public Category? Category { get; set; }
    }
}
