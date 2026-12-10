namespace FloodOnlineReportingTool.Contracts;

public record FloodReportStatusUpdateRequested(
    string Reference,
    Guid CurrentRecordStatusId,
    Guid RequestedRecordStatusId,
    DateTimeOffset RequestedUtc,
    string RequestedBy
);