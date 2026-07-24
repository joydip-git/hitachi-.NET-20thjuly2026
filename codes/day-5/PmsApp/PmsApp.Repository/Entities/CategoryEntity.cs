namespace PmsApp.Repository.Entities
{
    public class CategoryEntity
    {
        public int CategoryId { get; set; }
        public required string CategoryName { get; set; }
        public ICollection<ProductEntity> Products { get; set; } = [];
    }
}
