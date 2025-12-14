using Microsoft.Extensions.Logging;
using Polly;

namespace MiniIntegration.Integration;

/// <summary>
/// Abstraction for sending data to Brightspace (D2L LMS).
/// </summary>
public interface IBrightspaceClient
{
    Task SendEnrollmentsAsync(IEnumerable<BsEnrollment> enrollments, CancellationToken ct);
}

/// <summary>
/// Brightspace client.
/// In "Mock" mode, it logs payloads instead of making real HTTP calls.
/// In "Real" mode, this would call Brightspace REST APIs (OAuth2).
/// Includes retry logic using Polly for transient failures.
/// </summary>
public class BrightspaceClient : IBrightspaceClient
{
    private readonly HttpClient _http;
    private readonly ILogger<BrightspaceClient> _log;
    private readonly int _maxRetry;
    private readonly string _runMode;

    public BrightspaceClient(HttpClient http, ILogger<BrightspaceClient> log, int maxRetry, string runMode)
    {
        _http = http;
        _log = log;
        _maxRetry = maxRetry;
        _runMode = runMode;
    }

    public async Task SendEnrollmentsAsync(IEnumerable<BsEnrollment> enrollments, CancellationToken ct)
    {
        // Retry policy for transient errors (network glitches, timeouts, etc.)
        var policy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(
                retryCount: _maxRetry,
                sleepDurationProvider: attempt => TimeSpan.FromSeconds(attempt), // 1s, 2s, 3s...
                onRetry: (ex, delay, attempt, _) =>
                {
                    _log.LogWarning(ex, "Brightspace call failed. Retry {Attempt} in {Delay}", attempt, delay);
                });

        await policy.ExecuteAsync(async () =>
        {
            if (_runMode.Equals("Mock", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var e in enrollments)
                {
                    _log.LogInformation("Brightspace(Mock) POST /enrollments => {Payload}", e);
                }

                // Simulate small network delay
                await Task.Delay(50, ct);
                return;
            }

            // Real mode placeholder:
            // - Configure BaseAddress from config
            // - Add OAuth2 token
            // - POST JSON payloads to Brightspace endpoints
            throw new NotImplementedException("Brightspace Real mode is not implemented yet.");
        });
    }
}
