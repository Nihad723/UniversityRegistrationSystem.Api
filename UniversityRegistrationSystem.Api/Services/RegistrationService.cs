using UniversityRegistrationSystem.Api.DTOs;
using UniversityRegistrationSystem.Api.Entities;
using UniversityRegistrationSystem.Api.Repositories;

namespace UniversityRegistrationSystem.Api.Services;

public class RegistrationService : IRegistrationService
{
    private readonly IRegistrationRepository _registrationRepository;
    private readonly IStudentRepository _studentRepository;

    public RegistrationService(
        IRegistrationRepository registrationRepository,
        IStudentRepository studentRepository)
    {
        _registrationRepository = registrationRepository;
        _studentRepository = studentRepository;
    }

    public async Task<List<RegistrationGetDto>> GetAllAsync()
    {
        var registrations = await _registrationRepository.GetAllAsync();

        return registrations.Select(x => new RegistrationGetDto
        {
            Id = x.Id,
            StudentId = x.StudentId,
            StudentName = x.StudentName,
            CourseName = x.CourseName,
            RegistrationDate = x.RegistrationDate
        }).ToList();
    }

    public async Task<RegistrationGetDto?> GetByIdAsync(int id)
    {
        var registration = await _registrationRepository.GetByIdAsync(id);

        if (registration == null)
            return null;

        return new RegistrationGetDto
        {
            Id = registration.Id,
            StudentId = registration.StudentId,
            StudentName = registration.StudentName,
            CourseName = registration.CourseName,
            RegistrationDate = registration.RegistrationDate
        };
    }

    public async Task CreateAsync(RegistrationCreateDto dto)
    {
        var student = await _studentRepository.GetByIdAsync(dto.StudentId);

        if (student == null)
            return;

        var registration = new Registration
        {
            StudentId = student.Id,
            StudentName = student.FullName,
            CourseName = dto.CourseName,
            RegistrationDate = DateTime.Now
        };

        await _registrationRepository.AddAsync(registration);
    }

    public async Task DeleteAsync(int id)
    {
        var registration = await _registrationRepository.GetByIdAsync(id);

        if (registration == null)
            return;

        await _registrationRepository.DeleteAsync(registration);
    }
}