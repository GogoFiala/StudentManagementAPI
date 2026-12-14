using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs
{
    public class UpdateStudentAgeDto
    {
        [Range(0, 120)]
        public int Age { get; set; }
    }
}
