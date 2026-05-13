using UniversityRegistrationSystem.Api.Entities;

namespace UniversityRegistrationSystem.Api.Repositories;

public interface IRegistrationRepository
{
    Task<List<Registration>> GetAllAsync();

    Task<Registration?> GetByIdAsync(int id);

    Task AddAsync(Registration registration);

    Task DeleteAsync(Registration registration);
}