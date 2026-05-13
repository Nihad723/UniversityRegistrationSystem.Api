
using UniversityRegistrationSystem.Api.DTOs;

namespace UniversityRegistrationSystem.Api.Services;

public interface IRegistrationService
{
    Task<List<RegistrationGetDto>> GetAllAsync();

    Task<RegistrationGetDto?> GetByIdAsync(int id);

    Task CreateAsync(RegistrationCreateDto dto);

    Task DeleteAsync(int id);
}
