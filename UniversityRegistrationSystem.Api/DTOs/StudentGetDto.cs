namespace UniversityRegistrationSystem.Api.DTOs;

public class StudentGetDto
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Faculty { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string StudentNumber { get; set; } = string.Empty;
}