namespace PmsApp.Repository.Entities
{
    public class ProductEntity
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
        public CategoryEntity? Category { get; set; }
    }
}
