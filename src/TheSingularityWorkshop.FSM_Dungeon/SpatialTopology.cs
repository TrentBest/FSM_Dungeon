namespace TheSingularityWorkshop.FSM_Dungeon;

/// <summary>A position in the dungeon's engine-independent three-dimensional coordinate space.</summary>
public readonly record struct SpatialPoint3(double X, double Y, double Z)
{
    public bool IsFinite => double.IsFinite(X) && double.IsFinite(Y) && double.IsFinite(Z);
}

/// <summary>Positive axis-aligned dimensions in the dungeon's three-dimensional coordinate space.</summary>
public readonly record struct SpatialExtent3(double Width, double Height, double Depth)
{
    public bool IsValid => double.IsFinite(Width) && double.IsFinite(Height)
        && double.IsFinite(Depth) && Width > 0 && Height > 0 && Depth > 0;
}

/// <summary>A continuous place or volume in the world, independent of rooms, floors, or presentation partitions.</summary>
public sealed record SpatialRegion(
    string Id, string Name, SpatialPoint3 Origin, SpatialExtent3 Extent,
    double FloorElevation, string FormationReason)
{
    public bool IsValid => !string.IsNullOrWhiteSpace(Id)
        && !string.IsNullOrWhiteSpace(Name) && Origin.IsFinite && Extent.IsValid
        && double.IsFinite(Origin.X + Extent.Width)
        && double.IsFinite(Origin.Y + Extent.Height)
        && double.IsFinite(Origin.Z + Extent.Depth)
        && double.IsFinite(FloorElevation) && !string.IsNullOrWhiteSpace(FormationReason);
}

/// <summary>A semantic feature of space, such as a chasm, shaft, ledge, bridge, gate, or collapse.</summary>
/// <remarks>Feature kinds remain open strings so content can extend the domain without changing an enum.</remarks>
public sealed record SpatialFeature(
    string Id, string Kind, string Name, string? RegionId, bool IsOperational, string FormationReason,
    SpatialPlacement3? Placement = null)
{
    public bool IsValid => !string.IsNullOrWhiteSpace(Id) && !string.IsNullOrWhiteSpace(Kind)
        && !string.IsNullOrWhiteSpace(Name)
        && (RegionId is null || !string.IsNullOrWhiteSpace(RegionId))
        && !string.IsNullOrWhiteSpace(FormationReason)
        && (Placement is null || Placement.Value.IsValid);
}

/// <summary>
/// A spatial adjacency between two regions. Adjacency is retained even when a required crossing feature
/// is damaged, closed, or otherwise unavailable.
/// </summary>
public sealed record SpatialConnection(
    string Id, string FromRegionId, string ToRegionId, string TraversalMode, string? RequiredFeatureId = null)
{
    public bool IsValid => !string.IsNullOrWhiteSpace(Id) && !string.IsNullOrWhiteSpace(FromRegionId)
        && !string.IsNullOrWhiteSpace(ToRegionId)
        && !string.Equals(FromRegionId, ToRegionId, StringComparison.Ordinal)
        && !string.IsNullOrWhiteSpace(TraversalMode);
}

/// <summary>
/// Immutable spatial facts and mutable-world snapshots for a continuous underground environment.
/// Geometry, adjacency, traversal availability, and semantic relationships are represented separately.
/// </summary>
public sealed class SpatialTopology
{
    public SpatialTopology(
        IEnumerable<SpatialRegion> regions,
        IEnumerable<SpatialFeature>? features = null,
        IEnumerable<SpatialConnection>? connections = null,
        IEnumerable<SpatialRelationship>? relationships = null,
        IEnumerable<SpatialDiscoveryRule>? discoveryRules = null,
        IEnumerable<SpatialEvidence>? evidence = null)
    {
        ArgumentNullException.ThrowIfNull(regions);
        Regions = Array.AsReadOnly(regions.ToArray());
        Features = Array.AsReadOnly((features ?? []).ToArray());
        Connections = Array.AsReadOnly((connections ?? []).ToArray());
        Relationships = Array.AsReadOnly((relationships ?? []).ToArray());
        DiscoveryRules = Array.AsReadOnly((discoveryRules ?? []).ToArray());
        Evidence = Array.AsReadOnly((evidence ?? []).ToArray());

        if (Regions.Any(region => region is null || !region.IsValid))
            throw new ArgumentException("Every spatial region must have valid identity, geometry, elevation, and provenance.", nameof(regions));
        if (Features.Any(feature => feature is null || !feature.IsValid))
            throw new ArgumentException("Every spatial feature must have valid identity, kind, and provenance.", nameof(features));
        if (Connections.Any(connection => connection is null || !connection.IsValid))
            throw new ArgumentException("Every spatial connection must have valid endpoints and a traversal mode.", nameof(connections));
        if (Relationships.Any(relationship => relationship is null || !relationship.IsValid))
            throw new ArgumentException("Every spatial relationship must have valid identity, endpoints, kind, and provenance.", nameof(relationships));
        if (DiscoveryRules.Any(rule => rule is null))
            throw new ArgumentException("Spatial discovery rules cannot contain null entries.", nameof(discoveryRules));
        if (Evidence.Any(item => item is null || !item.IsValid))
            throw new ArgumentException("Every spatial evidence record must have valid identity, subject, status, statement, and provenance.", nameof(evidence));

        EnsureUnique(Regions.Select(item => item.Id), nameof(regions));
        EnsureUnique(Features.Select(item => item.Id), nameof(features));
        EnsureUnique(Connections.Select(item => item.Id), nameof(connections));
        EnsureUnique(Relationships.Select(item => item.Id), nameof(relationships));
        EnsureUnique(DiscoveryRules.Select(item => item.Id), nameof(discoveryRules));
        EnsureUnique(Evidence.Select(item => item.Id), nameof(evidence));

        var regionIds = Regions.Select(item => item.Id).ToHashSet(StringComparer.Ordinal);
        var featureIds = Features.Select(item => item.Id).ToHashSet(StringComparer.Ordinal);
        var connectionIds = Connections.Select(item => item.Id).ToHashSet(StringComparer.Ordinal);
        if (Evidence.Any(item => item.SubjectKind switch
            {
                "region" => !regionIds.Contains(item.SubjectId),
                "feature" => !featureIds.Contains(item.SubjectId),
                "connection" => !connectionIds.Contains(item.SubjectId),
                _ => true
            }))
            throw new ArgumentException("Every evidence record must reference an existing region, feature, or connection.", nameof(evidence));
        if (Features.Any(feature => feature.RegionId is not null && !regionIds.Contains(feature.RegionId)))
            throw new ArgumentException("A spatial feature must reference an existing region when a region is specified.", nameof(features));
        foreach (var feature in Features.Where(item => item.RegionId is not null && item.Placement is not null))
        {
            var region = Regions.Single(item => item.Id == feature.RegionId);
            if (!feature.Placement!.Value.IsContainedBy(region))
                throw new ArgumentException(
                    $"Spatial feature '{feature.Id}' has a placement outside its anchored region '{region.Id}'.",
                    nameof(features));
        }
        if (Connections.Any(connection => !regionIds.Contains(connection.FromRegionId)
            || !regionIds.Contains(connection.ToRegionId)))
            throw new ArgumentException("Every spatial connection must reference existing regions.", nameof(connections));
        if (Connections.Any(connection => connection.RequiredFeatureId is not null
            && !featureIds.Contains(connection.RequiredFeatureId)))
            throw new ArgumentException("A connection's required crossing feature must exist.", nameof(connections));
        foreach (var connection in Connections.Where(item => item.RequiredFeatureId is not null))
        {
            var feature = Features.Single(item => item.Id == connection.RequiredFeatureId);
            if (feature.RegionId is not null
                && feature.RegionId != connection.FromRegionId
                && feature.RegionId != connection.ToRegionId)
                throw new ArgumentException(
                    $"Required crossing feature '{feature.Id}' must be unlocated or anchored to one of connection '{connection.Id}'s endpoint regions.",
                    nameof(connections));
        }

        foreach (var relationship in Relationships)
        {
            if (!Exists(relationship.SubjectKind, relationship.SubjectId, regionIds, featureIds)
                || !Exists(relationship.ObjectKind, relationship.ObjectId, regionIds, featureIds))
                throw new ArgumentException(
                    $"Spatial relationship '{relationship.Id}' must reference existing region or feature identities.",
                    nameof(relationships));
        }
        foreach (var rule in DiscoveryRules)
        {
            if (!featureIds.Contains(rule.TriggerFeatureId)
                || rule.RevealedFeatureIds.Any(id => !featureIds.Contains(id)))
                throw new ArgumentException(
                    $"Spatial discovery rule '{rule.Id}' must reference existing trigger and revealed features.",
                    nameof(discoveryRules));
        }
        EnsureAcyclicContainment(Relationships);
        EnsureAcyclicDiscovery(DiscoveryRules);
    }

    public IReadOnlyList<SpatialRegion> Regions { get; }
    public IReadOnlyList<SpatialFeature> Features { get; }
    public IReadOnlyList<SpatialConnection> Connections { get; }
    public IReadOnlyList<SpatialRelationship> Relationships { get; }
    public IReadOnlyList<SpatialDiscoveryRule> DiscoveryRules { get; }
    /// <summary>Claims about spatial identities, with epistemic status and explicit provenance.</summary>
    public IReadOnlyList<SpatialEvidence> Evidence { get; }

    /// <summary>Returns whether the connection currently permits traversal; spatial adjacency is never removed.</summary>
    public bool CanTraverse(string connectionId)
    {
        var connection = Connections.FirstOrDefault(item => item.Id == connectionId)
            ?? throw new KeyNotFoundException($"Unknown spatial connection '{connectionId}'.");
        if (connection.RequiredFeatureId is null) return true;
        return Features.Single(feature => feature.Id == connection.RequiredFeatureId).IsOperational;
    }

    /// <summary>Creates a new topology snapshot with one feature's operational state changed.</summary>
    public SpatialTopology WithFeatureOperationalState(string featureId, bool isOperational)
    {
        var found = false;
        var updated = Features.Select(feature =>
        {
            if (!string.Equals(feature.Id, featureId, StringComparison.Ordinal)) return feature;
            found = true;
            return feature with { IsOperational = isOperational };
        }).ToArray();
        if (!found) throw new KeyNotFoundException($"Unknown spatial feature '{featureId}'.");
        return new SpatialTopology(Regions, updated, Connections, Relationships, DiscoveryRules, Evidence);
    }

    private static bool Exists(string kind, string id, HashSet<string> regionIds, HashSet<string> featureIds) =>
        kind == "region" ? regionIds.Contains(id) : featureIds.Contains(id);

    private static void EnsureAcyclicContainment(IReadOnlyList<SpatialRelationship> relationships)
    {
        var edges = relationships.Where(item => item.Kind == "contains")
            .GroupBy(item => (item.SubjectKind, item.SubjectId))
            .ToDictionary(group => group.Key,
                group => group.Select(item => (item.ObjectKind, item.ObjectId)).ToArray());
        var visiting = new HashSet<(string Kind, string Id)>();
        var visited = new HashSet<(string Kind, string Id)>();
        bool Visit((string Kind, string Id) node)
        {
            if (visiting.Contains(node)) return false;
            if (!visited.Add(node)) return true;
            visiting.Add(node);
            if (edges.TryGetValue(node, out var children))
                foreach (var child in children)
                    if (!Visit(child)) return false;
            visiting.Remove(node);
            return true;
        }

        foreach (var node in edges.Keys)
            if (!Visit(node))
                throw new ArgumentException("Spatial 'contains' relationships must form an acyclic hierarchy.", nameof(relationships));
    }


    private static void EnsureAcyclicDiscovery(IReadOnlyList<SpatialDiscoveryRule> rules)
    {
        var edges = rules.GroupBy(item => item.TriggerFeatureId, StringComparer.Ordinal)
            .ToDictionary(group => group.Key,
                group => group.SelectMany(item => item.RevealedFeatureIds).Distinct(StringComparer.Ordinal).ToArray(),
                StringComparer.Ordinal);
        var visiting = new HashSet<string>(StringComparer.Ordinal);
        var visited = new HashSet<string>(StringComparer.Ordinal);
        bool Visit(string node)
        {
            if (visiting.Contains(node)) return false;
            if (!visited.Add(node)) return true;
            visiting.Add(node);
            if (edges.TryGetValue(node, out var children))
                foreach (var child in children)
                    if (!Visit(child)) return false;
            visiting.Remove(node);
            return true;
        }

        foreach (var node in edges.Keys)
            if (!Visit(node))
                throw new ArgumentException("Spatial discovery rules must not form reveal cycles.", nameof(rules));
    }

    private static void EnsureUnique(IEnumerable<string> values, string parameterName)
    {
        var materialized = values.ToArray();
        if (materialized.Distinct(StringComparer.Ordinal).Count() != materialized.Length)
            throw new ArgumentException("Spatial identifiers must be unique within their collection.", parameterName);
    }
}
