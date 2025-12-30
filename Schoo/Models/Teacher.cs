
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Schoo.Models
{

    public class Teacher
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string? Phone { get; set; }
        public ICollection<Student>? students { get; set; } = new List<Student>();
        [ForeignKey(nameof(subject))]
        public int? SubjectId { get; set; }

        public Subject? subject { get; set; }

    }

}
