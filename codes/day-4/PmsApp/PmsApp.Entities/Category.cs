using System.ComponentModel.DataAnnotations.Schema;

namespace PmsApp.Entities
{
    public class Category
    {
        public int CategoryId { get; set; }
        public required string CategoryName { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}
