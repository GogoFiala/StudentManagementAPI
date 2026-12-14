using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;
using StudentManagementAPI.Services;

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        //public readonly AppDbContext _context;
        public readonly IStudentService _studentService;
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
          var students = await _studentService.GetAlllAsync();
            if (students == null) { 
            return NotFound("Students are not found ");
            }

            return Ok(students);
        }
        [HttpPost]
        public async Task<IActionResult> CreateStudent(CreateStudentDto dto)
        {
            //var student = new Student
            //{
            //    Name = dto.Name,
            //    Age = dto.Age,

            //};
            //_context.Students.Add(student);
            //await _context.SaveChangesAsync();
            var studentDto = await _studentService.AddAsycn(dto);

            return CreatedAtAction(nameof(GetById), new { id = studentDto.Id }, studentDto);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {

            var studentDto = await _studentService.GetByIdAsync(id);


            if (studentDto == null)
            {
                return NotFound("Student Not Found");
            }


            return Ok(studentDto);

        }
        [HttpGet("Search")]
        public async Task<IActionResult> Search([FromQuery] string name)
        {
            List<StudentDto> students=await _studentService.GetByNameAsync(name.ToLower());
            if (students == null)
                return NotFound("Student Not Found : ");
            return Ok(students);

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateStudentDto studentDto)
        {
            var existingStudent = await _studentService.GetByIdAsync(id);
            if (existingStudent == null)
            {
                return NotFound("Student Not Found");
            }

            await _studentService.UpdateAsync(id, studentDto);
            return NoContent();

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }

           await _studentService.DeleteAsync(id);
            return NoContent();
        }
        //[HttpGet("test error")]
        //public IActionResult TestError() {
        //    throw new Exception("this a test error.");
        //}
        [HttpGet("FilterWithAge")]
        public async Task<IActionResult> FilterStudent([FromQuery] int maxAge , [FromQuery] int minAge)
        {
            var students = await _studentService.FilterByAgeAsync(maxAge, minAge);   
            if (students == null)
            {
                return NotFound("Students are not found ");
            }
            return Ok(students);
        }
        [HttpGet("SubStudent")]
        public async Task<IActionResult> GetSubStudent([FromQuery] int page, [FromQuery] int pageSize)
        {
            var students = await _studentService.GetSuBStudentAsync(page, pageSize);
            if (students == null)
            {
                return NotFound("students are not found ");
            }
            return Ok(students);
        }
        [HttpPatch("{id}/age")]
        public async Task<IActionResult> UpdateStudentAge (int id, [FromBody] UpdateStudentAgeDto age)
        {
            var student =await _studentService.UpdateStudentAge(id, age);
            if (student == null) { 
            return NotFound("the student is not found ");
            }
            return Ok(student); 

        }
        [HttpGet("Filtering")]
        public async Task<IActionResult> Filtering([FromQuery] int? minAge, [FromQuery] int? maxAge, [FromQuery] string? name)
        {

            var students = await _studentService.Fitering(minAge, maxAge, name);
            if (students == null)
            {
                return NotFound("students are not found ");
            }
            return Ok(students);
        }
    }
}
