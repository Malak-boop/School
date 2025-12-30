using System.ComponentModel.DataAnnotations;

namespace Schoo.Models
{
    public class Subject
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        public string? Description { get; set; }

        public ICollection<Teacher>? teachers { get; set; } = new List<Teacher>();
    }
}
