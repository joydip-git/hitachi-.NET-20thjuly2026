//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

namespace PmsApp.Repository.Entities
{
    //[Table("categories")]
    public class CategoryEntity
    {
        //[Key]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //[Column("categoryid", TypeName = "int")]
        public int CategoryId { get; set; }

        //[Column("categoryname", TypeName = "varchar(50)")]
        //[Required]
        public required string CategoryName { get; set; }
        public ICollection<ProductEntity> Products { get; set; } = [];
    }
}
