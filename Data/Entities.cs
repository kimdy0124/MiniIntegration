using System.ComponentModel.DataAnnotations;

namespace MiniIntegration.Data;

/// <summary>
/// Student entity stored in the integration database.
/// </summary>
public class Student
{
    [Key]
    public string StudentId { get; set; } = default!;

    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public int GradeLevel { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

/// <summary>
/// Enrollment entity stored in the integration database.
/// </summary>
public class Enrollment
{
    [Key]
    public string EnrollmentId { get; set; } = default!;

    public string StudentId { get; set; } = default!;
    public string CourseId { get; set; } = default!;
    public string Role { get; set; } = "Student";
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
