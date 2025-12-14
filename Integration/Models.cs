namespace MiniIntegration.Integration;

/// <summary>
/// Source DTO representing data received from PowerSchool (SIS).
/// In real integrations, these would match the vendor's API contract.
/// </summary>
public record PsStudent(
    string id,
    string firstName,
    string lastName,
    string gradeLevel
);

public record PsEnrollment(
    string id,
    string studentId,
    string courseId,
    string role,
    string startDate,
    string? endDate
);

/// <summary>
/// Target DTO representing data sent to Brightspace (D2L LMS).
/// In real integrations, this would match Brightspace API requirements.
/// </summary>
public record BsEnrollment(
    string enrollmentId,
    string userId,
    string orgUnitId,
    string role,
    string startDate,
    string? endDate
);
