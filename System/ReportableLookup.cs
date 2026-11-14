using Burcat.API.Media;
using Burcat.API.Development;
using BurcatProtocol;
using BurcatProtocol.Annotations;

namespace Burcat.API.System;

/// <summary>Resolves report targets across their concrete storage types.</summary>
[BurcatIdentity("2e813c89-c669-4fe9-87b5-af9e1f6e87e3")]
public static class ReportableLookup
{
    /// <summary>Finds a report target, or returns null when it does not exist.</summary>
    public static IReport.IReportable? TryFindReportable(Guid identifier)
        => MessageLookup.TryFindMessage(identifier) as IReport.IReportable
            ?? InterfaceOptions.TryFind(new BurcatIdentifier<Faction>(identifier)) as IReport.IReportable
            ?? InterfaceOptions.TryFind(new BurcatIdentifier<Member>(identifier)) as IReport.IReportable
            ?? InterfaceOptions.TryFind(new BurcatIdentifier<Application>(identifier));

    /// <summary>Finds a report target or throws when it does not exist.</summary>
    public static IReport.IReportable FindReportable(BurcatIdentifier<IReport.IReportable> identifier)
        => TryFindReportable(identifier.Value) ?? throw new InvalidOperationException("The report target does not exist.");
}
