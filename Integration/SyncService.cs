using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MiniIntegration.Data;

namespace MiniIntegration.Integration;

/// <summary>
/// Orchestrates a single integration run:
/// - Pulls data from PowerSchool
/// - Normalizes and upserts into the integration database
/// - Sends the latest records to Brightspace
/// </summary>
public class SyncService
{
    private readonly IPowerSchoolClient _powerSchool;
    private readonly IBrightspaceClient _brightspace;
    private readonly AppDbContext _db;
    private readonly ILogger<SyncService> _log;

    public SyncService(
        IPowerSchoolClient powerSchool,
        IBrightspaceClient brightspace,
        AppDbContext db,
        ILogger<SyncService> log)
    {
        _powerSchool = powerSchool;
        _brightspace = brightspace;
        _db = db;
        _log = log;
    }

    /// <summary>
    /// Executes one full synchronization cycle.
    /// This method is designed to be triggered by a scheduler or a background service.
    /// </summary>
    public async Task RunOnceAsync(CancellationToken ct)
    {
        _log.LogInformation("=== Integration sync started at {Time} ===", DateTime.UtcNow);

        // 1) Fetch source data from PowerSchool
        var psStudents = await _powerSchool.GetStudentsAsync(ct);
        var psEnrollments = await _powerSchool.GetEnrollmentsAsync(ct);

        _log.LogInformation(
            "Fetched {StudentCount} students and {EnrollmentCount} enrollments from PowerSchool",
            psStudents.Count,
            psEnrollments.Count);

        // 2) Upsert Students
        foreach (var student in psStudents.Select(Mapper.ToStudentEntity))
        {
            var existing = await _db.Students
                .SingleOrDefaultAsync(s => s.StudentId == student.StudentId, ct);

            if (existing is null)
            {
                _db.Students.Add(student);
            }
            else
            {
                existing.FirstName = student.FirstName;
                existing.LastName = student.LastName;
                existing.GradeLevel = student.GradeLevel;
                existing.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        // 3) Upsert Enrollments
        foreach (var enrollment in psEnrollments.Select(Mapper.ToEnrollmentEntity))
        {
            var existing = await _db.Enrollments
                .SingleOrDefaultAsync(e => e.EnrollmentId == enrollment.EnrollmentId, ct);

            if (existing is null)
            {
                _db.Enrollments.Add(enrollment);
            }
            else
            {
                existing.StudentId = enrollment.StudentId;
                existing.CourseId = enrollment.CourseId;
                existing.Role = enrollment.Role;
                existing.StartDate = enrollment.StartDate;
                existing.EndDate = enrollment.EndDate;
                existing.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        await _db.SaveChangesAsync(ct);

        _log.LogInformation(
            "Database upsert completed. Students={Students}, Enrollments={Enrollments}",
            await _db.Students.CountAsync(ct),
            await _db.Enrollments.CountAsync(ct));

        // 4) Select records to send to Brightspace
        // In real scenarios, this would usually be an incremental set
        // (e.g., UpdatedAtUtc > lastRunTime).
        var enrollmentsToSend = await _db.Enrollments
            .OrderByDescending(e => e.UpdatedAtUtc)
            .Take(50)
            .ToListAsync(ct);

        // 5) Send to Brightspace
        await _brightspace.SendEnrollmentsAsync(
            enrollmentsToSend.Select(Mapper.ToBrightspaceEnrollment),
            ct);

        _log.LogInformation("=== Integration sync finished at {Time} ===", DateTime.UtcNow);
    }
}
