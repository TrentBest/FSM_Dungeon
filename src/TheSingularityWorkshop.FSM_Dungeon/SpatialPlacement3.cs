namespace TheSingularityWorkshop.FSM_Dungeon;

/// <summary>
/// An axis-aligned world-space volume assigned to a spatial feature.
/// Coordinates use the same three-dimensional space as <see cref="SpatialRegion"/>.
/// </summary>
/// <remarks>
/// This is a coarse placement envelope, not a mesh, collision shape, navigable surface,
/// or proof of visual occlusion.
/// </remarks>
public readonly record struct SpatialPlacement3(SpatialPoint3 Minimum, SpatialPoint3 Maximum)
{
    /// <summary>Whether the placement has finite coordinates and positive size on every axis.</summary>
    public bool IsValid =>
        Minimum.IsFinite && Maximum.IsFinite
        && Maximum.X > Minimum.X
        && Maximum.Y > Minimum.Y
        && Maximum.Z > Minimum.Z;

    /// <summary>Returns whether this placement lies wholly within the region's axis-aligned envelope.</summary>
    public bool IsContainedBy(SpatialRegion region)
    {
        ArgumentNullException.ThrowIfNull(region);
        if (!IsValid || !region.IsValid) return false;

        var regionMaximum = new SpatialPoint3(
            region.Origin.X + region.Extent.Width,
            region.Origin.Y + region.Extent.Height,
            region.Origin.Z + region.Extent.Depth);

        return Minimum.X >= region.Origin.X && Minimum.Y >= region.Origin.Y
            && Minimum.Z >= region.Origin.Z && Maximum.X <= regionMaximum.X
            && Maximum.Y <= regionMaximum.Y && Maximum.Z <= regionMaximum.Z;
    }
}
