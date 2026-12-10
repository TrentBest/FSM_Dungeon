namespace TheSingularityWorkshop.FSM_Dungeon;

/// <summary>
/// Authored chamber-specific causal facts. These facts describe the chamber itself;
/// they are not inferred from the dungeon-wide origin or generated from a random seed.
/// </summary>
public sealed record DungeonChamberDefinition
{
    public DungeonChamberDefinition(
        string id,
        string name,
        string formationReason,
        string historicalUse,
        string currentPurpose)
    {
        Id = Required(id, nameof(id));
        Name = Required(name, nameof(name));
        FormationReason = Required(formationReason, nameof(formationReason));
        HistoricalUse = Required(historicalUse, nameof(historicalUse));
        CurrentPurpose = Required(currentPurpose, nameof(currentPurpose));
    }

    /// <summary>Stable semantic identity within the owning dungeon.</summary>
    public string Id { get; }
    public string Name { get; }
    public string FormationReason { get; }
    public string HistoricalUse { get; }
    public string CurrentPurpose { get; }

    private static string Required(string value, string parameterName) =>
        !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : throw new ArgumentException("A meaningful value is required.", parameterName);
}
