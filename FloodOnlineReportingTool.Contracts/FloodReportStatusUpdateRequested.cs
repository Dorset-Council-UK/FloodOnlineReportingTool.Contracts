using FloodOnlineReportingTool.Contracts.Shared;

namespace FloodOnlineReportingTool.Contracts;

/// <summary>
/// Flood report status update requested message using an immutable record.
/// This is used to notify the report status system that a flood report status update has been requested.
/// </summary>
public record FloodReportStatusUpdateRequested(
    string Reference,
    Guid CurrentRecordStatusId,
    Guid RequestedRecordStatusId,
    DateTimeOffset RequestedUtc,
    string RequestedBy,
    Organisation Organisation
);