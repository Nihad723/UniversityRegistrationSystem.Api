// Repositories/RegistrationRepository.cs

using Microsoft.EntityFrameworkCore;
using UniversityRegistrationSystem.Api.Db;
using UniversityRegistrationSystem.Api.Entities;

namespace UniversityRegistrationSystem.Api.Repositories;

public class RegistrationRepository : IRegistrationRepository
{
    private readonly AppDbContext _context;

    public RegistrationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Registration>> GetAllAsync()
    {
        return await _context.Registrations.ToListAsync();
    }

    public async Task<Registration?> GetByIdAsync(int id)
    {
        return await _context.Registrations.FindAsync(id);
    }

    public async Task AddAsync(Registration registration)
    {
        await _context.Registrations.AddAsync(registration);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Registration registration)
    {
        _context.Registrations.Remove(registration);
        await _context.SaveChangesAsync();
    }
}
