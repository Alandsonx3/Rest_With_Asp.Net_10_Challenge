using APILibrary.Domain.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APILibrary.Domain.Entities
{
    [Table("book")]
    public class Book : BaseEntity
    {
        [Required]
        [Column("name_author", TypeName = "varchar(200)")]
        [MaxLength(200)]
        public string NameAuthor { get; set; }

        [Required]
        [Column("launch_date", TypeName = "DATETIME2")]
        public DateTime LaunchDate { get; set; }

        [Required]
        [Column("price", TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        [Column("title", TypeName = "varchar(300)")]
        [MaxLength(300)]
        public string Title { get; set; }

        [Required]
        [Column("category", TypeName = "varchar(150)")]
        [MaxLength(150)]
        public string Category { get; set; }
    }
}
