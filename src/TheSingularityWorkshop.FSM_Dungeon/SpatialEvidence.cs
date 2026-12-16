namespace TheSingularityWorkshop.FSM_Dungeon;

/// <summary>Epistemic classification of a spatial claim; it is not a confidence score.</summary>
public enum SpatialEvidenceStatus
{
    Established,
    Observed,
    Inferred,
    Disputed,
    Unknown
}

/// <summary>
/// A sourced claim about a region or feature. The claim is separate from the spatial fact it describes:
/// an inference or disputed account must never silently become authoritative geometry.
/// </summary>
public sealed record SpatialEvidence(
    string Id,
    string SubjectKind,
    string SubjectId,
    SpatialEvidenceStatus Status,
    string Statement,
    string Provenance)
{
    public bool IsValid =>
        !string.IsNullOrWhiteSpace(Id)
        && (SpatialRelationship.IsSpatialKind(SubjectKind) || SubjectKind == "connection")
        && !string.IsNullOrWhiteSpace(SubjectId)
        && Enum.IsDefined(Status)
        && !string.IsNullOrWhiteSpace(Statement)
        && !string.IsNullOrWhiteSpace(Provenance);
}
