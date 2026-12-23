using System.Collections.Immutable;

namespace FloodOnlineReportingTool.Contracts.Shared;

/// <summary>
/// The organisation IDs.
/// Helps ensure consistency and allows easier comparison.
/// </summary>
public static class OrganisationIds
{
    public readonly static Guid Dorset = new("018fe5b2-0400-7281-b27e-87ba8cbbec3a");
    public readonly static Guid BournemouthChristchurchPoole = new("d57001c9-8ce2-43e4-9f11-d412baa46097");
    public readonly static Guid SouthGloucestershire = new("9913b37e-bfff-48ed-8b76-761d2f050f4c");
    public readonly static Guid Gloucestershire = new("ce829110-0a94-441e-864f-b682aaa5abeb");
    public readonly static Guid Wessex = new("018fe5b2-ee60-7347-aa68-16b8f528dab0");
    public readonly static Guid WestMidlands = new ("49cba01a-77c4-4071-a1dd-c25d55712fe1");
    public readonly static Guid ThamesArea = new ("538c697b-9ae3-42b9-b7a8-b107dc2af4e8");
    public readonly static Guid DevonCornwall = new("018fe5b3-d8c0-7bc1-95fa-7dcc50ee866d");
    public readonly static Guid SolentAndSouthDowns = new ("b85b8e15-ccca-4ca5-81a9-7185f75919a5");

    public readonly static ImmutableHashSet<Guid> All = [
        Dorset,
        BournemouthChristchurchPoole,
        SouthGloucestershire,
        Gloucestershire,
        Wessex,
        WestMidlands,
        ThamesArea,
        DevonCornwall,
        SolentAndSouthDowns
    ];
}
