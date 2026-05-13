
using UniversityRegistrationSystem.Api.DTOs;
using UniversityRegistrationSystem.Api.Entities;
using UniversityRegistrationSystem.Api.Repositories;

namespace UniversityRegistrationSystem.Api.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;

    public StudentService(IStudentRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<StudentGetDto>> GetAllAsync()
    {
        var students = await _repository.GetAllAsync();

        return students.Select(x => new StudentGetDto
        {
            Id = x.Id,
            FullName = x.FullName,
            Faculty = x.Faculty,
            Email = x.Email,
            StudentNumber = x.StudentNumber
        }).ToList();
    }

    public async Task<StudentGetDto?> GetByIdAsync(int id)
    {
        var student = await _repository.GetByIdAsync(id);

        if (student == null)
            return null;

        return new StudentGetDto
        {
            Id = student.Id,
            FullName = student.FullName,
            Faculty = student.Faculty,
            Email = student.Email,
            StudentNumber = student.StudentNumber
        };
    }

    public async Task CreateAsync(StudentCreateDto dto)
    {
        var student = new Student
        {
            FullName = dto.FullName,
            Faculty = dto.Faculty,
            Email = dto.Email,
            StudentNumber = dto.StudentNumber
        };

        await _repository.AddAsync(student);
    }

    public async Task UpdateAsync(int id, StudentUpdateDto dto)
    {
        var student = await _repository.GetByIdAsync(id);

        if (student == null)
            return;

        student.FullName = dto.FullName;
        student.Faculty = dto.Faculty;
        student.Email = dto.Email;
        student.StudentNumber = dto.StudentNumber;

        await _repository.UpdateAsync(student);
    }

    public async Task DeleteAsync(int id)
    {
        var student = await _repository.GetByIdAsync(id);

        if (student == null)
            return;

        await _repository.DeleteAsync(student);
    }
}
