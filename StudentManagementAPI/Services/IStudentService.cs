using StudentManagementAPI.DTOs;

namespace StudentManagementAPI.Services
{
    public interface IStudentService
    {
    Task<StudentDto> AddAsycn (CreateStudentDto dto);
      Task<StudentDto?> GetByIdAsync (int id);
        Task <List<StudentDto?>> GetByNameAsync (string name);
        Task<List<StudentDto?>> GetAlllAsync();
        Task UpdateAsync(int id ,UpdateStudentDto student);
        Task DeleteAsync(int id);
        Task<List<StudentDto>> FilterByAgeAsync (int minAge , int maxAge);
        Task <List<StudentDto>> GetSuBStudentAsync (int page , int pageSize);    
        Task<UpdateStudentAgeDto?> UpdateStudentAge (int id ,UpdateStudentAgeDto student);
        Task<List<StudentDto?>> Fitering(int? minAge, int? maxAe, string name);

    }
}
