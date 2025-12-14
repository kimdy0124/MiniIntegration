using MiniIntegration.Data;

namespace MiniIntegration.Integration;

/// <summary>
/// Mapping layer:
/// - PowerSchool DTO -> DB Entities
/// - DB Entities -> Brightspace DTO
/// This isolates transformation rules and keeps business logic testable.
/// </summary>
public static class Mapper
{
    /// <summary>
    /// Converts a PowerSchool student DTO into a Student entity.
    /// Handles common data normalization (e.g., "Grade 11" -> 11).
    /// </summary>
    public static Student ToStudentEntity(PsStudent s)
    {
        // Extract digits from strings like "10" or "Grade 11"
        var digits = new string(s.gradeLevel.Where(char.IsDigit).ToArray());
        int grade = int.TryParse(digits, out var g) ? g : 0;

        return new Student
        {
            StudentId = s.id,
            FirstName = s.firstName,
            LastName = s.lastName,
            GradeLevel = grade,
            UpdatedAtUtc = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Converts a PowerSchool enrollment DTO into an Enrollment entity.
    /// Parses date fields and normalizes optional end dates.
    /// </summary>
    public static Enrollment ToEnrollmentEntity(PsEnrollment e)
    {
        // Use DateTime.Parse for demo simplicity.
        // In production, prefer DateTime.TryParseExact with expected formats.
        DateTime start = DateTime.Parse(e.startDate);

        DateTime? end = null;
        if (!string.IsNullOrWhiteSpace(e.endDate))
            end = DateTime.Parse(e.endDate);

        return new Enrollment
        {
            EnrollmentId = e.id,
            StudentId = e.studentId,
            CourseId = e.courseId,
            Role = string.IsNullOrWhiteSpace(e.role) ? "Student" : e.role,
            StartDate = start,
            EndDate = end,
            UpdatedAtUtc = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Converts an Enrollment entity into the Brightspace enrollment DTO.
    /// Formats dates in a consistent ISO-like string format.
    /// </summary>
    public static BsEnrollment ToBrightspaceEnrollment(Enrollment e)
        => new BsEnrollment(
            enrollmentId: e.EnrollmentId,
            userId: e.StudentId,
            orgUnitId: e.CourseId,
            role: e.Role,
            startDate: e.StartDate.ToString("yyyy-MM-dd"),
            endDate: e.EndDate?.ToString("yyyy-MM-dd")
        );
}
