using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Services
{
    public class StudentService : IStudentService
    {
        public readonly AppDbContext context;
        public StudentService(AppDbContext context) { 
        
        this.context = context;
        
        }
        public async Task<StudentDto> AddAsycn(CreateStudentDto dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                Age = dto.Age,
            };
            context.Students.Add(student);
            await context.SaveChangesAsync();
            var stDto = new StudentDto
            {
                Name = dto.Name,
                Age = dto.Age,
            };
            return stDto;

        }

        public async Task DeleteAsync(int id)
        {
            var student = await context.Students.FindAsync(id);
            if (student == null) { 
            return ;
            }
            context.Students.Remove(student);
            await context.SaveChangesAsync();
        }

        public async Task<List<StudentDto>> FilterByAgeAsync(int minAge, int maxAge)
        {
            var studentsDto= await context.Students.Where(x=>x.Age<maxAge&& x.Age>minAge).Select(x=>new StudentDto
            {
                Id = x.Id,
                Age = x.Age,
                Name = x.Name,
            }).ToListAsync();
            if (!studentsDto.Any()) {
                return null; 
            }
            return studentsDto;
            
        }

        public async Task<List<StudentDto?>> Fitering(int? minAge, int? maxAge, string name)
        {
            var querry = context.Students.AsQueryable();
            if (!string.IsNullOrEmpty(name)){
                querry = querry.Where(x => x.Name.Contains(name));
            }
            if (minAge.HasValue)
            {
                querry= querry.Where(x=> x.Age > minAge.Value); 
            }
            if (maxAge.HasValue)
            {
                querry = querry.Where(x => x.Age < maxAge.Value);
            }
        var students= await querry.Select(x => new StudentDto { Id = x.Id, Age = x.Age, Name = x.Name }).ToListAsync();
            if(students.Count==0)
                return null;
            return students;
        }

        public async Task<List<StudentDto?>> GetAlllAsync()
        {
           var students = await context.Students.Select(x=>new StudentDto
           {
               Id = x.Id,
               Name = x.Name,
               Age = x.Age,
           }).ToListAsync();
            if (!students.Any()) { 
            return null ;
            }
            return students;
        }

        public async Task<StudentDto?> GetByIdAsync(int id)
        {
            var student =await context.Students.FindAsync(id);
            if (student == null) { 
            return null;
            }
            var studentDto = new StudentDto
            {
                Id = student.Id,
                Name = student.Name,
                Age = student.Age,
            };
            return studentDto;
        }

        public async Task<List<StudentDto?>> GetByNameAsync(string name)
        {
            var students = await context.Students.Where(x => x.Name.Contains(name)).Select(x => new StudentDto
            {
                Id = x.Id,
                Name = x.Name,
                Age = x.Age,
            }).ToListAsync();
            if (students.Count == 0) {
                return null;
            }
            return students;
        }

        public async Task<List<StudentDto>> GetSuBStudentAsync(int page ,int pageSize)
        {
            int skip = (page-1) * pageSize;
            var students = await context.Students.OrderBy(x => x.Id).Skip(skip).Take(pageSize).Select(x => new StudentDto
            {
                Id = x.Id,
                Name = x.Name,
                Age = x.Age,
            }).ToListAsync();
            if (students.Count == 0) {
                return null;
            }
            return students;
        }

        public async Task UpdateAsync(int id , UpdateStudentDto student)
        {
           var ExistStudent = await context.Students.FindAsync(id);
            if (ExistStudent == null) {
                return;
            }
           ExistStudent.Name = student.Name;
            ExistStudent.Age = student.Age;
            await context.SaveChangesAsync();

        }

        public async Task<UpdateStudentAgeDto?> UpdateStudentAge(int id, UpdateStudentAgeDto studentDto)
        {
            var student = await context.Students.FindAsync(id);
            if (student == null) {
                return null;
            }
            student.Age = studentDto.Age; 
            await context.SaveChangesAsync();
            var updateStudentAgeDto = new UpdateStudentAgeDto
            {
                Age = student.Age,
            };
         
            return updateStudentAgeDto;

        }
    }
}
