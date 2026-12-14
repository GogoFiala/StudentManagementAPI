using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs
{
    public class CreateStudentDto
    {
        [Required]
        [StringLength(100,MinimumLength =2)]
        public string Name { get; set; }
        [Range(1,120)]
        public int Age { get; set; }
    }
}
