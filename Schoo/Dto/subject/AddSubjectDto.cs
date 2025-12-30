using System.ComponentModel.DataAnnotations;

namespace Schoo.Dto.subject
{
    public class AddSubjectDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        public string? Description { get; set; }
    }
}
