namespace UniversityRegistrationSystem.Api.DTOs;

public class RegistrationCreateDto
{
    public int StudentId { get; set; }

    public string CourseName { get; set; } = string.Empty;
}
