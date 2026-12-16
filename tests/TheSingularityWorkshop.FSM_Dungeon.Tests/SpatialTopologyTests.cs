using TheSingularityWorkshop.FSM_Dungeon;
using Xunit;

namespace TheSingularityWorkshop.FSM_Dungeon.Tests;

public sealed class SpatialTopologyTests
{
    private static SpatialTopology CreateCavern()
    {
        var regions = new[]
        {
            new SpatialRegion("west-ledge", "Western Ledge", new(-12, 0, 0), new(8, 5, 6), 0,
                "A natural limestone shelf formed beside a deep fracture."),
            new SpatialRegion("east-ledge", "Eastern Ledge", new(4, 0, 0), new(9, 4, 6), 0,
                "A separate shelf remains across the cavern void.")
        };
        var features = new[]
        {
            new SpatialFeature("great-chasm", "chasm", "The Great Chasm", null, true,
                "A fault opened a deep void between the shelves."),
            new SpatialFeature("rope-bridge", "suspension-bridge", "Old Rope Bridge", null, true,
                "Occupants later installed a crossing between the ledges.")
        };
        var connections = new[]
        {
            new SpatialConnection("bridge-crossing", "west-ledge", "east-ledge", "walk", "rope-bridge")
        };
        return new SpatialTopology(regions, features, connections);
    }

    [Fact]
    public void Evidence_can_attach_to_a_connection_and_must_resolve_its_identity()
    {
        var topology = CreateCavern();
        var evidence = new SpatialEvidence("bridge-installation-record", "connection", "bridge-crossing",
            SpatialEvidenceStatus.Established,
            "A later crew installed the rope bridge to reconnect the two ledges.",
            "Maintenance log, entry 18.");

        var withEvidence = new SpatialTopology(topology.Regions, topology.Features, topology.Connections,
            evidence: [evidence]);

        Assert.Equal(evidence, Assert.Single(withEvidence.Evidence));
        Assert.Throws<ArgumentException>(() => new SpatialTopology(topology.Regions, topology.Features,
            topology.Connections, evidence: [evidence with { SubjectId = "missing-crossing" }]));
    }

    [Fact]
    public void Destroying_bridge_removes_traversal_not_the_chasm_or_ledges()
    {
        var intact = CreateCavern();
        Assert.True(intact.CanTraverse("bridge-crossing"));
        var destroyed = intact.WithFeatureOperationalState("rope-bridge", false);
        Assert.False(destroyed.CanTraverse("bridge-crossing"));
        Assert.Equal(2, destroyed.Regions.Count);
        Assert.Contains(destroyed.Features, feature => feature.Id == "great-chasm" && feature.Kind == "chasm");
        Assert.Contains(destroyed.Connections, connection => connection.Id == "bridge-crossing");
        Assert.True(intact.CanTraverse("bridge-crossing"));
    }

    [Fact]
    public void Spatial_adjacency_can_exist_without_a_traversable_crossing()
    {
        var topology = CreateCavern().WithFeatureOperationalState("rope-bridge", false);
        Assert.Single(topology.Connections);
        Assert.False(topology.CanTraverse("bridge-crossing"));
    }

    [Fact]
    public void Vertical_and_natural_regions_are_supported_without_closed_type_enums()
    {
        var topology = new SpatialTopology(
            [
                new SpatialRegion("upper-cavern", "Upper Cavern", new(0, 0, 12), new(20, 8, 16), 12,
                    "Natural dissolution enlarged a limestone chamber."),
                new SpatialRegion("lower-mine", "Lower Mine", new(0, 0, -8), new(12, 5, 10), -8,
                    "Miners excavated a lower working.")
            ],
            [
                new SpatialFeature("vertical-shaft", "ventilated-shaft", "Old Ventilation Shaft", "upper-cavern", true,
                    "A shaft was cut down to the lower workings.")
            ],
            [
                new SpatialConnection("shaft-route", "upper-cavern", "lower-mine", "ladder", "vertical-shaft")
            ]);
        Assert.True(topology.CanTraverse("shaft-route"));
        Assert.Equal(-8, topology.Regions.Single(region => region.Id == "lower-mine").FloorElevation);
    }

    [Fact]
    public void Required_crossing_feature_must_be_anchored_to_an_endpoint_region()
    {
        var regions = new[]
        {
            new SpatialRegion("west", "West", new(0, 0, 0), new(4, 3, 4), 0, "Natural cavern."),
            new SpatialRegion("east", "East", new(8, 0, 0), new(4, 3, 4), 0, "Excavated chamber."),
            new SpatialRegion("remote", "Remote", new(20, 0, 0), new(4, 3, 4), 0, "Constructed room.")
        };
        var features = new[]
        {
            new SpatialFeature("remote-gate", "gate", "Remote Gate", "remote", true,
                "Installed in a separate room, not at this crossing.")
        };
        var connections = new[] { new SpatialConnection("west-east", "west", "east", "walk", "remote-gate") };
        var error = Assert.Throws<ArgumentException>(() => new SpatialTopology(regions, features, connections));
        Assert.Contains("endpoint regions", error.Message);
    }

    [Fact]
    public void Rejects_connections_to_unknown_regions_and_features()
    {
        Assert.Throws<ArgumentException>(() => new SpatialTopology(
            [new SpatialRegion("a", "A", new(0, 0, 0), new(1, 1, 1), 0, "Natural formation.")],
            connections: [new SpatialConnection("bad", "a", "missing", "crawl")]));
        Assert.Throws<ArgumentException>(() => new SpatialTopology(
            [
                new SpatialRegion("a", "A", new(0, 0, 0), new(1, 1, 1), 0, "Natural formation."),
                new SpatialRegion("b", "B", new(2, 0, 0), new(1, 1, 1), 0, "Excavated.")
            ],
            connections: [new SpatialConnection("bad", "a", "b", "walk", "missing")]));
    }

    [Fact]
    public void Nested_feature_relationships_are_explicit_and_survive_world_snapshots()
    {
        var topology = new SpatialTopology(
            [new SpatialRegion("threshold", "Threshold", new(0, 0, 0), new(8, 3, 8), 0, "Excavated entrance.")],
            [
                new SpatialFeature("loose-flagstone", "stone-cover", "Loose Flagstone", "threshold", true, "A later repair concealed a recess."),
                new SpatialFeature("treasure-cache", "cache", "Small Cache", "threshold", true, "A former occupant hid supplies."),
                new SpatialFeature("pressure-plate", "trigger", "Pressure Plate", "threshold", true, "A concealed spring mechanism.")
            ],
            relationships:
            [
                new SpatialRelationship("flagstone-conceals-cache", "conceals", "feature", "loose-flagstone", "feature", "treasure-cache", "Dust and edge wear show the cache is beneath the stone."),
                new SpatialRelationship("flagstone-hides-trigger", "conceals", "feature", "loose-flagstone", "feature", "pressure-plate", "The plate is recessed below the cover.")
            ]);

        var snapshot = topology.WithFeatureOperationalState("pressure-plate", false);
        Assert.Equal(2, snapshot.Relationships.Count);
        Assert.Contains(snapshot.Relationships, item => item.Kind == "conceals" && item.ObjectId == "treasure-cache");
        Assert.Contains(snapshot.Relationships, item => item.ObjectId == "pressure-plate");
        Assert.True(topology.Features.Single(item => item.Id == "pressure-plate").IsOperational);
        Assert.False(snapshot.Features.Single(item => item.Id == "pressure-plate").IsOperational);
    }

    [Fact]
    public void Relationships_must_resolve_both_endpoints()
    {
        var region = new SpatialRegion("room", "Room", new(0, 0, 0), new(4, 3, 4), 0, "Excavated.");
        var error = Assert.Throws<ArgumentException>(() => new SpatialTopology(
            [region],
            relationships: [new SpatialRelationship("bad", "contains", "region", "room", "feature", "missing", "Unknown object.")]));
        Assert.Contains("existing region or feature", error.Message);
    }

    [Fact]
    public void Containment_relationships_cannot_form_cycles()
    {
        var regions = new[]
        {
            new SpatialRegion("outer", "Outer", new(0, 0, 0), new(8, 4, 8), 0, "Natural cavern."),
            new SpatialRegion("inner", "Inner", new(1, 1, 1), new(2, 2, 2), 0, "Later excavation.")
        };
        var relationships = new[]
        {
            new SpatialRelationship("outer-contains-inner", "contains", "region", "outer", "region", "inner", "Nested chamber."),
            new SpatialRelationship("inner-contains-outer", "contains", "region", "inner", "region", "outer", "Invalid reverse nesting.")
        };
        Assert.Throws<ArgumentException>(() => new SpatialTopology(regions, relationships: relationships));
    }
    [Fact]
    public void Feature_placement_is_validated_against_its_region_envelope()
    {
        var region = new SpatialRegion("room", "Room", new(0, 0, 0), new(10, 6, 10), 0,
            "A chamber excavated into the limestone.");
        var placement = new SpatialPlacement3(new(2, 0.5, 3), new(4, 1.5, 5));
        var feature = new SpatialFeature("floor-cache", "cache", "Floor Cache", "room", true,
            "A cache was placed in a shallow floor recess.", placement);

        var topology = new SpatialTopology([region], [feature]);

        Assert.Equal(placement, topology.Features.Single().Placement);
        Assert.True(placement.IsContainedBy(region));
    }

    [Fact]
    public void Feature_placement_outside_its_anchored_region_is_rejected()
    {
        var region = new SpatialRegion("room", "Room", new(0, 0, 0), new(10, 6, 10), 0,
            "A chamber excavated into the limestone.");
        var outside = new SpatialPlacement3(new(9, 1, 2), new(11, 2, 4));
        var feature = new SpatialFeature("wall-cache", "cache", "Wall Cache", "room", true,
            "A cache is described as embedded in the wall.", outside);

        var error = Assert.Throws<ArgumentException>(() => new SpatialTopology([region], [feature]));
        Assert.Contains("placement outside its anchored region", error.Message);
    }

    [Fact]
    public void Invalid_feature_placement_envelopes_are_rejected()
    {
        var region = new SpatialRegion("room", "Room", new(0, 0, 0), new(10, 6, 10), 0,
            "A chamber excavated into the limestone.");
        var zeroDepth = new SpatialPlacement3(new(1, 1, 1), new(2, 2, 1));
        var feature = new SpatialFeature("invalid-cache", "cache", "Invalid Cache", "room", true,
            "An invalid placement envelope.", zeroDepth);

        Assert.Throws<ArgumentException>(() => new SpatialTopology([region], [feature]));
    }

    [Fact]
    public void Region_geometry_rejects_overflowing_world_space_bounds()
    {
        var region = new SpatialRegion("overflow", "Overflow", new(double.MaxValue, 0, 0),
            new(double.MaxValue, 1, 1), 0, "Invalid coordinate envelope.");

        Assert.Throws<ArgumentException>(() => new SpatialTopology([region]));
    }

    [Fact]
    public void Discovery_rules_resolve_features_and_survive_immutable_snapshots()
    {
        var region = new SpatialRegion("room", "Room", new(0, 0, 0), new(8, 4, 8), 0,
            "An excavated chamber.");
        var features = new[]
        {
            new SpatialFeature("mortar-scar", "clue", "Cracked Mortar", "room", true,
                "Fresh dust reveals a disturbed seam."),
            new SpatialFeature("secret-door", "secret-door", "Concealed Door", "room", false,
                "A stone leaf is hidden behind the masonry.")
        };
        var rule = new SpatialDiscoveryRule("scar-reveals-door", "mortar-scar", "inspect",
            ["secret-door"], "A close inspection of the cracked mortar exposes the door outline.");
        var topology = new SpatialTopology([region], features, discoveryRules: [rule]);

        var snapshot = topology.WithFeatureOperationalState("secret-door", true);

        Assert.Single(snapshot.DiscoveryRules);
        Assert.Equal("mortar-scar", snapshot.DiscoveryRules[0].TriggerFeatureId);
        Assert.Contains("secret-door", snapshot.DiscoveryRules[0].RevealedFeatureIds);
        Assert.False(topology.Features.Single(item => item.Id == "secret-door").IsOperational);
        Assert.True(snapshot.Features.Single(item => item.Id == "secret-door").IsOperational);
    }

    [Fact]
    public void Discovery_rules_must_reference_existing_features()
    {
        var region = new SpatialRegion("room", "Room", new(0, 0, 0), new(8, 4, 8), 0,
            "An excavated chamber.");
        var feature = new SpatialFeature("clue", "clue", "Clue", "room", true, "A visible clue.");
        var rule = new SpatialDiscoveryRule("bad-rule", "clue", "inspect", ["missing"], "Missing target.");

        var error = Assert.Throws<ArgumentException>(() =>
            new SpatialTopology([region], [feature], discoveryRules: [rule]));
        Assert.Contains("existing trigger and revealed features", error.Message);
    }

    [Fact]
    public void Discovery_rules_cannot_form_reveal_cycles()
    {
        var region = new SpatialRegion("room", "Room", new(0, 0, 0), new(8, 4, 8), 0,
            "An excavated chamber.");
        var features = new[]
        {
            new SpatialFeature("clue-a", "clue", "Clue A", "room", true, "First clue."),
            new SpatialFeature("clue-b", "clue", "Clue B", "room", true, "Second clue.")
        };
        var rules = new[]
        {
            new SpatialDiscoveryRule("a-reveals-b", "clue-a", "inspect", ["clue-b"], "A reveals B."),
            new SpatialDiscoveryRule("b-reveals-a", "clue-b", "inspect", ["clue-a"], "B reveals A.")
        };

        Assert.Throws<ArgumentException>(() => new SpatialTopology([region], features, discoveryRules: rules));
    }

    [Fact]
    public void Discovery_rule_rejects_empty_or_self_revealing_targets()
    {
        Assert.Throws<ArgumentException>(() =>
            new SpatialDiscoveryRule("empty", "clue", "inspect", [], "No target."));
        Assert.Throws<ArgumentException>(() =>
            new SpatialDiscoveryRule("self", "clue", "inspect", ["clue"], "Self reveal."));
    }

    [Fact]
    public void Evidence_requires_a_valid_spatial_subject_and_preserves_epistemic_status()
    {
        var region = new SpatialRegion("room", "Room", new(0, 0, 0), new(4, 3, 4), 0, "Excavated chamber.");
        var evidence = new SpatialEvidence("room-water-mark", "region", "room",
            SpatialEvidenceStatus.Observed, "A mineral tide line crosses the lower masonry.",
            "Survey observation S-14.");

        var topology = new SpatialTopology([region], evidence: [evidence]);

        Assert.Equal(SpatialEvidenceStatus.Observed, topology.Evidence.Single().Status);
        Assert.Throws<ArgumentException>(() => new SpatialTopology([region],
            evidence: [evidence with { SubjectId = "missing" }]));
        Assert.Throws<ArgumentException>(() => new SpatialTopology([region],
            evidence: [evidence with { Status = (SpatialEvidenceStatus)999 }]));
        Assert.Throws<ArgumentException>(() => new SpatialTopology([region],
            evidence: [evidence with { Statement = " " }]));
        Assert.Throws<ArgumentException>(() => new SpatialTopology([region],
            evidence: new SpatialEvidence[] { null! }));
    }

}
