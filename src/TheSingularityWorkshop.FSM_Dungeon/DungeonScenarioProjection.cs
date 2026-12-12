namespace TheSingularityWorkshop.FSM_Dungeon;

/// <summary>
/// An immutable, observer-scoped projection of scenario facts already known to one actor.
/// Unknown regions, undiscovered features, and relationships or crossings that would reveal
/// those identities are omitted rather than represented as hidden placeholders.
/// </summary>
public sealed class DungeonScenarioProjection
{
    internal DungeonScenarioProjection(
        string actorReferenceId,
        string currentRegionId,
        IEnumerable<SpatialRegion> regions,
        IEnumerable<SpatialFeature> features,
        IEnumerable<SpatialConnection> connections,
        IEnumerable<SpatialRelationship> relationships,\n        IEnumerable<SpatialEvidence> evidence)
    {
        ActorReferenceId = actorReferenceId;
        CurrentRegionId = currentRegionId;
        Regions = Array.AsReadOnly(regions.ToArray());
        Features = Array.AsReadOnly(features.ToArray());
        Connections = Array.AsReadOnly(connections.ToArray());
        Relationships = Array.AsReadOnly(relationships.ToArray());\n        Evidence = Array.AsReadOnly(evidence.ToArray());
    }

    /// <summary>The opaque scenario actor reference requesting this view.</summary>
    public string ActorReferenceId { get; }

    /// <summary>The actor's current authoritative region.</summary>
    public string CurrentRegionId { get; }

    /// <summary>Known regions, including only their authoritative domain facts.</summary>
    public IReadOnlyList<SpatialRegion> Regions { get; }

    /// <summary>Features whose identities this observer has discovered.</summary>
    public IReadOnlyList<SpatialFeature> Features { get; }

    /// <summary>
    /// Connections whose endpoints are known and whose required feature is either absent
    /// or itself known to this observer.
    /// </summary>
    public IReadOnlyList<SpatialConnection> Connections { get; }

    /// <summary>Relationships for which both endpoint identities are known to this observer.</summary>
    public IReadOnlyList<SpatialRelationship> Relationships { get; }\n\n    /// <summary>Evidence attached to identities already known by this observer.</summary>\n    public IReadOnlyList<SpatialEvidence> Evidence { get; }
}
