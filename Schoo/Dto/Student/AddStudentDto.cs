using Schoo.Dto.LapTop;
using Schoo.Models;
using System.ComponentModel.DataAnnotations;

namespace Schoo.Dto.Student
{
    public class AddStudentDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public AddStudentLaptop Laptop { get; set; }
        public ICollection<int> TeacherIds { get; set; } =new List<int>();
    }
}
