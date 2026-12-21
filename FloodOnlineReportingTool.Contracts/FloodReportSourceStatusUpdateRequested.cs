using FloodOnlineReportingTool.Contracts.Shared;

namespace FloodOnlineReportingTool.Contracts;

/// <summary>
/// Flood report source status update requested contract using an immutable record.
/// This is used from the report status system to notify the public reporting system that a source status update has been requested.
/// </summary>
public record FloodReportSourceStatusUpdateRequested(
    string FloodReportReference,
    string SourceReference,
    Guid CurrentSourceStatusId,
    Guid RequestedSourceStatusId,
    DateTimeOffset RequestedUtc,
    Organisation Organisation
);