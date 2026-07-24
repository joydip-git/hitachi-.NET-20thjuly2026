using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PmsApp.Repository.Entities
{
    [Table("users")]
    public class UserEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("username",TypeName ="varchar(50)")]
        [Required]
        public required string UserName { get; set; }

        [Column("password", TypeName = "varchar(12)")]
        [Required]
        public required string Password { get; set; }
    }
}
