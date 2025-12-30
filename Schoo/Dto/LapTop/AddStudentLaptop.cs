using System.ComponentModel.DataAnnotations;

namespace Schoo.Dto.LapTop
{
    public class AddStudentLaptop
    {
        [Required]
        [MaxLength(100)]
        public string Model { get; set; }
    }
}
