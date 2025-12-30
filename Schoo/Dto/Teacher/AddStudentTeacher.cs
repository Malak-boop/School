using System.ComponentModel.DataAnnotations;

namespace Schoo.Dto.Teacher
{
    public class AddStudentTeacher
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string? Phone { get; set; }
    }
}
