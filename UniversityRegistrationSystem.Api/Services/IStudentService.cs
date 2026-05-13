using UniversityRegistrationSystem.Api.DTOs;

namespace UniversityRegistrationSystem.Api.Services;

public interface IStudentService
{
    Task<List<StudentGetDto>> GetAllAsync();

    Task<StudentGetDto?> GetByIdAsync(int id);

    Task CreateAsync(StudentCreateDto dto);

    Task UpdateAsync(int id, StudentUpdateDto dto);

    Task DeleteAsync(int id);
}
