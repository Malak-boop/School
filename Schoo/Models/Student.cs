using System.ComponentModel.DataAnnotations;

namespace Schoo.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public Laptop Laptop { get; set; }
        public ICollection<Teacher>? teachers { get; set; } = new List<Teacher>();


    }
}
