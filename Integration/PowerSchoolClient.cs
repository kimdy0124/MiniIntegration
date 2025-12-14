using Microsoft.Extensions.Logging;

namespace MiniIntegration.Integration;

/// <summary>
/// Abstraction for fetching data from PowerSchool (SIS).
/// This makes it easy to swap Mock vs Real implementations and to unit test.
/// </summary>
public interface IPowerSchoolClient
{
    Task<IReadOnlyList<PsStudent>> GetStudentsAsync(CancellationToken ct);
    Task<IReadOnlyList<PsEnrollment>> GetEnrollmentsAsync(CancellationToken ct);
}

/// <summary>
/// PowerSchool client.
/// In "Mock" mode, it returns hardcoded sample data.
/// In "Real" mode, this would call the PowerSchool REST API.
/// </summary>
public class PowerSchoolClient : IPowerSchoolClient
{
    private readonly HttpClient _http;
    private readonly ILogger<PowerSchoolClient> _log;
    private readonly string _runMode;

    public PowerSchoolClient(HttpClient http, ILogger<PowerSchoolClient> log, string runMode)
    {
        _http = http;
        _log = log;
        _runMode = runMode;
    }

    public Task<IReadOnlyList<PsStudent>> GetStudentsAsync(CancellationToken ct)
    {
        if (_runMode.Equals("Mock", StringComparison.OrdinalIgnoreCase))
        {
            _log.LogInformation("PowerSchool(Mock): returning students");

            IReadOnlyList<PsStudent> data = new List<PsStudent>
            {
                new("S1001", "David", "Kim", "10"),
                new("S1002", "Jisoo", "Park", "Grade 11")
            };

            return Task.FromResult(data);
        }

        // Real mode placeholder:
        // - Set BaseAddress from config
        // - Add OAuth2/Bearer token
        // - Call endpoints such as /students, /enrollments
        // - Deserialize JSON responses
        throw new NotImplementedException("PowerSchool Real mode is not implemented yet.");
    }

    public Task<IReadOnlyList<PsEnrollment>> GetEnrollmentsAsync(CancellationToken ct)
    {
        if (_runMode.Equals("Mock", StringComparison.OrdinalIgnoreCase))
        {
            _log.LogInformation("PowerSchool(Mock): returning enrollments");

            IReadOnlyList<PsEnrollment> data = new List<PsEnrollment>
            {
                new("E9001", "S1001", "C-MATH-101", "Student", "2025-09-01", null),
                new("E9002", "S1002", "C-ENG-201",  "Student", "2025-09-01", null)
            };

            return Task.FromResult(data);
        }

        throw new NotImplementedException("PowerSchool Real mode is not implemented yet.");
    }
}
