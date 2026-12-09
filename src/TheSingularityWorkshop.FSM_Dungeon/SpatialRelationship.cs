namespace TheSingularityWorkshop.FSM_Dungeon;

/// <summary>
/// A stable semantic relationship between two spatial identities. Relationship kinds are
/// intentionally open strings; examples include contains, conceals, supports, protects, and
/// occupies. This records world structure, not presentation hierarchy.
/// </summary>
public sealed record SpatialRelationship(
    string Id,
    string Kind,
    string SubjectKind,
    string SubjectId,
    string ObjectKind,
    string ObjectId,
    string Provenance)
{
    public bool IsValid =>
        !string.IsNullOrWhiteSpace(Id)
        && !string.IsNullOrWhiteSpace(Kind)
        && IsSpatialKind(SubjectKind)
        && !string.IsNullOrWhiteSpace(SubjectId)
        && IsSpatialKind(ObjectKind)
        && !string.IsNullOrWhiteSpace(ObjectId)
        && !string.IsNullOrWhiteSpace(Provenance)
        && !(SubjectKind == ObjectKind && SubjectId == ObjectId);

    internal static bool IsSpatialKind(string? kind) =>
        kind is "region" or "feature";
}
