using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs
{
    public class UpdateStudentDto
    {
        [Required]
        [StringLength(100,MinimumLength = 2)]
        public string Name { get; set; }
        [Range(10,100)]
        public int Age { get; set; }
    }
}
