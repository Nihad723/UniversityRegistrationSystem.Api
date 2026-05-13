namespace UniversityRegistrationSystem.Api.DTOs;

public class RegistrationGetDto
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public string StudentName { get; set; } = string.Empty;

    public string CourseName { get; set; } = string.Empty;

    public DateTime RegistrationDate { get; set; }
}