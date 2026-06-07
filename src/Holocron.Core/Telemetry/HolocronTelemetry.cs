using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace Holocron.Core.Telemetry;

/// <summary>
/// Central OpenTelemetry instrumentation sources for Holocron.
/// Host applications configure the OTel SDK against these sources.
/// </summary>
public static class HolocronTelemetry
{
    public const string ServiceName = "Holocron";
    public const string ServiceVersion = "1.0.0";

    /// <summary>ActivitySource for distributed tracing.</summary>
    public static readonly ActivitySource ActivitySource = new(ServiceName, ServiceVersion);

    /// <summary>Meter for recording metrics.</summary>
    public static readonly Meter Meter = new(ServiceName, ServiceVersion);

    // ── metrics ──────────────────────────────────────────────────────────────

    /// <summary>Total number of CVE assessments started.</summary>
    public static readonly Counter<long> CveAssessmentsTotal =
        Meter.CreateCounter<long>(
            "holocron.cve.assessments.total",
            description: "Total number of CVE exploitability assessments started.");

    /// <summary>Number of CVEs determined exploitable.</summary>
    public static readonly Counter<long> CveExploitableTotal =
        Meter.CreateCounter<long>(
            "holocron.cve.exploitable.total",
            description: "Number of CVEs assessed as exploitable.");

    /// <summary>Number of CVEs determined non-exploitable.</summary>
    public static readonly Counter<long> CveNonExploitableTotal =
        Meter.CreateCounter<long>(
            "holocron.cve.non_exploitable.total",
            description: "Number of CVEs assessed as non-exploitable.");

    /// <summary>Histogram of assessment durations in milliseconds.</summary>
    public static readonly Histogram<double> CveAssessmentDurationMs =
        Meter.CreateHistogram<double>(
            "holocron.cve.assessment.duration_ms",
            unit: "ms",
            description: "Duration of CVE exploitability assessments in milliseconds.");
}
