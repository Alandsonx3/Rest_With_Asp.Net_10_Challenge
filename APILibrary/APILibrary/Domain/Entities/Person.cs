using APILibrary.Domain.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APILibrary.Domain.Entities
{
    [Table("person")]
    public class Person : BaseEntity
    {
        [Required]
        [Column("first_name", TypeName = "varchar(80)")]
        [MaxLength(80)]
        public string FirstName { get; set; }

        [Required]
        [Column("last_name", TypeName = "varchar(80)")]
        [MaxLength(80)]
        public string LastName { get; set; }

        [Required]
        [Column("address", TypeName = "varchar(200)")]
        [MaxLength(200)]
        public string Address { get; set; }

        [Required]
        [Column("gender", TypeName = "varchar(20)")]
        [MaxLength(20)]
        public string Gender { get; set; }
    }
}