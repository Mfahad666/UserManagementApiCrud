using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserManagementApiCrud.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        [Required]
        public string Name { get; set; }


        [EmailAddress]
        [Column(TypeName = "nvarchar(200)")]
        [Required]
        public string Email { get; set; }


        [MinLength(8)]
        [MaxLength(30)]
        [Column(TypeName = "nvarchar(100)")]
        [Required]
        public string Password { get; set; }
    }
}
