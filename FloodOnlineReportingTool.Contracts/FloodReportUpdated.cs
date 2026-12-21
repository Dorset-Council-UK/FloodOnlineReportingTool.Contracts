using FloodOnlineReportingTool.Contracts.Shared;

namespace FloodOnlineReportingTool.Contracts;

/// <summary>
/// Flood report updated contract using an immutable record.
/// 
/// This is used to notify flood risk management modules that a flood report has been updated.
/// We provide the updated RecordStatusId so the module can generate suitable actions.
/// </summary>
public record FloodReportUpdated(
    string Reference,
    Guid RecordStatusId, // Updated flood report RecordStatusId
    double Easting,
    double Northing,
    bool HasInvestigation,
    bool HasContacts,
    IReadOnlyCollection<ContactRecordType> ContactRecordTypes,
    Guid? Id,
    Organisation Organisation
);
