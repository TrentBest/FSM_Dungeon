namespace TheSingularityWorkshop.FSM_Dungeon;

/// <summary>
/// A deterministic observation rule that reveals one or more features to the observer who
/// performs the declared observation against a trigger feature.
/// </summary>
/// <remarks>
/// Discovery changes observer knowledge, not the authoritative existence of the revealed feature.
/// The trigger and revealed features remain stable world identities.
/// </remarks>
public sealed class SpatialDiscoveryRule
{
    public SpatialDiscoveryRule(
        string id,
        string triggerFeatureId,
        string observationKind,
        IEnumerable<string> revealedFeatureIds,
        string provenance)
    {
        Id = Required(id, nameof(id));
        TriggerFeatureId = Required(triggerFeatureId, nameof(triggerFeatureId));
        ObservationKind = Required(observationKind, nameof(observationKind));
        Provenance = Required(provenance, nameof(provenance));
        ArgumentNullException.ThrowIfNull(revealedFeatureIds);

        var revealed = revealedFeatureIds.ToArray();
        if (revealed.Length == 0 || revealed.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("A discovery rule must reveal at least one identified feature.", nameof(revealedFeatureIds));
        if (revealed.Distinct(StringComparer.Ordinal).Count() != revealed.Length)
            throw new ArgumentException("A discovery rule cannot reveal the same feature more than once.", nameof(revealedFeatureIds));
        if (revealed.Contains(TriggerFeatureId, StringComparer.Ordinal))
            throw new ArgumentException("A discovery rule cannot reveal its own trigger feature.", nameof(revealedFeatureIds));

        RevealedFeatureIds = Array.AsReadOnly(revealed);
    }

    public string Id { get; }
    public string TriggerFeatureId { get; }
    /// <summary>Open observation vocabulary; current scenario commands include inspect and interact.</summary>
    public string ObservationKind { get; }
    public IReadOnlyList<string> RevealedFeatureIds { get; }
    public string Provenance { get; }

    private static string Required(string value, string parameterName) =>
        !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : throw new ArgumentException("A meaningful value is required.", parameterName);
}
