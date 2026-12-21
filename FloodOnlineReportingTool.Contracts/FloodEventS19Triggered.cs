using FloodOnlineReportingTool.Contracts.Shared;

namespace FloodOnlineReportingTool.Contracts;

/// <summary>
/// Investigation triggered contract using an immutable record.
/// </summary>
public record FloodEventS19Triggered(
    string Reference,
    DateTimeOffset TriggeredUtc,
    Organisation Organisation
);
