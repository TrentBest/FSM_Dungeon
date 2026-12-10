using Xunit;
using TheSingularityWorkshop.FSM_Dungeon;

namespace TheSingularityWorkshop.FSM_Dungeon.Tests;

public sealed class DungeonGeneratorTests
{
    private static DungeonDefinition CreateDefinition(ulong seed = 42) =>
        new(
            "catacombs-under-the-city",
            "The Old Catacombs",
            seed,
            new DungeonOrigin(
                "constructed-excavation",
                "Workers cut passages beneath the first settlement.",
                "The original excavation became a refuge and later a guarded route.",
                "The lower chambers predate the current town; later groups occupied and modified them."),
            12,
            [
                new InhabitantGroupDefinition(
                    "gate-wardens",
                    "Gate Wardens",
                    "They were ordered to keep unauthorized travelers away from a sealed lower route.",
                    "Patrolling the approach and checking the sealed passage.",
                    2),
                new InhabitantGroupDefinition(
                    "cave-scavengers",
                    "Cave Scavengers",
                    "They shelter here and gather usable material from abandoned chambers.",
                    "Sorting salvage near their shelter.",
                    8)
            ]);

    [Fact]
    public void Same_definition_produces_identical_world()
    {
        var first = DungeonGenerator.Generate(CreateDefinition());
        var second = DungeonGenerator.Generate(CreateDefinition());

        Assert.Equal(first.Chambers, second.Chambers);
        Assert.Equal(first.Passages, second.Passages);
        Assert.Equal(first.InhabitantGroups, second.InhabitantGroups);
    }

    [Fact]
    public void Different_seed_changes_generated_structure()
    {
        var first = DungeonGenerator.Generate(CreateDefinition(42));
        var second = DungeonGenerator.Generate(CreateDefinition(43));

        Assert.NotEqual(first.Passages, second.Passages);
    }

    [Fact]
    public void Generated_world_is_connected_and_retains_provenance()
    {
        var world = DungeonGenerator.Generate(CreateDefinition());

        Assert.True(world.IsConnected());
        Assert.Empty(world.Validate());
        Assert.All(world.Chambers, chamber =>
        {
            Assert.Contains("constructed-excavation", chamber.FormationReason);
            Assert.Contains("predate the current town", chamber.HistoricalUse);
            Assert.Contains("guarded route", chamber.CurrentPurpose);
        });
    }

    [Fact]
    public void Generated_chambers_have_stable_semantic_ids_and_explicit_fallback_scope()
    {
        var world = DungeonGenerator.Generate(CreateDefinition());

        Assert.Equal(12, world.Chambers.Select(chamber => chamber.Id).Distinct().Count());
        Assert.Equal("catacombs-under-the-city.chamber.000", world.Chambers[0].Id);
        Assert.All(world.Chambers, chamber =>
        {
            Assert.False(chamber.HasChamberSpecificProvenance);
            Assert.DoesNotContain("Later occupants altered", chamber.FormationReason);
            Assert.DoesNotContain("natural obstruction", chamber.FormationReason);
        });
    }

    [Fact]
    public void Authored_chamber_provenance_overrides_dungeon_wide_fallback()
    {
        var definitions = Enumerable.Range(0, 3).Select(index =>
            new DungeonChamberDefinition(
                $"underworks.room.{index:000}",
                $"Service Chamber {index:000}",
                $"Cut to house municipal pump assembly {index}.",
                $"Maintained by the eastern works crew during phase {index}.",
                $"Provides access to pump assembly {index}.")).ToArray();
        var definition = new DungeonDefinition(
            "underworks", "Underworks", 91,
            new DungeonOrigin("municipal", "A city service network.", "Drainage.", "Expanded over generations."),
            3,
            chamberDefinitions: definitions);

        var world = DungeonGenerator.Generate(definition);

        Assert.Equal("underworks.room.001", world.Chambers[1].Id);
        Assert.Equal("Service Chamber 001", world.Chambers[1].Name);
        Assert.Equal("Cut to house municipal pump assembly 1.", world.Chambers[1].FormationReason);
        Assert.Equal("Maintained by the eastern works crew during phase 1.", world.Chambers[1].HistoricalUse);
        Assert.Equal("Provides access to pump assembly 1.", world.Chambers[1].CurrentPurpose);
        Assert.True(world.Chambers[1].HasChamberSpecificProvenance);
        Assert.Empty(world.Validate());
    }

    [Fact]
    public void Chamber_definitions_must_cover_the_world_and_have_unique_ids()
    {
        var origin = new DungeonOrigin("natural", "A fracture.", "A process.", "Old.");
        var one = new DungeonChamberDefinition("room.a", "A", "Formation A.", "History A.", "Purpose A.");

        Assert.Throws<ArgumentException>(() => new DungeonDefinition(
            "incomplete", "Incomplete", 1, origin, 2, chamberDefinitions: [one]));
        Assert.Throws<ArgumentException>(() => new DungeonDefinition(
            "duplicate", "Duplicate", 1, origin, 2,
            chamberDefinitions: [one, one]));
    }

    [Fact]
    public void Topology_density_is_an_explicit_exact_deterministic_input()
    {
        var sparseDefinition = new DungeonDefinition(
            "sparse", "Sparse", 42,
            new DungeonOrigin("natural", "A natural fracture.", "A slow process.", "Old."),
            12, additionalPassageCount: 0);
        var denseDefinition = new DungeonDefinition(
            "dense", "Dense", 42,
            new DungeonOrigin("natural", "A natural fracture.", "A slow process.", "Old."),
            12, additionalPassageCount: 20);

        var sparse = DungeonGenerator.Generate(sparseDefinition);
        var dense = DungeonGenerator.Generate(denseDefinition);
        var denseAgain = DungeonGenerator.Generate(denseDefinition);

        Assert.Equal(11, sparse.Passages.Count);
        Assert.Equal(31, dense.Passages.Count);
        Assert.Equal(dense.Passages, denseAgain.Passages);
        Assert.True(sparse.IsConnected());
        Assert.True(dense.IsConnected());
        Assert.Empty(sparse.Validate());
        Assert.Empty(dense.Validate());
    }

    [Fact]
    public void Topology_rejects_more_passages_than_the_chamber_graph_can_hold()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new DungeonDefinition(
            "impossible", "Impossible", 42,
            new DungeonOrigin("natural", "A natural fracture.", "A slow process.", "Old."),
            4, additionalPassageCount: 7));
    }

    [Fact]
    public void Host_anchor_and_open_ended_conditions_survive_generation()
    {
        var definition = new DungeonDefinition(
            "city-underworks", "City Underworks", 77,
            new DungeonOrigin("municipal-infrastructure", "A stormwater network was excavated beneath the city.",
                "Carry runoff and provide maintenance access.", "Expanded across several generations of city growth."),
            8,
            site: new DungeonSiteReference("singularity-city", "city", "district-04"),
            conditions:
            [
                new DungeonCondition("flow", "hydraulic-flow-rate", "2.4", "m3/s", "Runoff moves toward the eastern outfall."),
                new DungeonCondition("access", "maintenance-access", "restricted", "", "A collapsed ladder blocks routine access.")
            ]);

        var world = DungeonGenerator.Generate(definition);

        Assert.Equal("singularity-city", world.Site!.HostId);
        Assert.Equal("district-04", world.Site.AnchorId);
        Assert.Equal(2, world.Conditions.Count);
        Assert.Contains(world.Conditions, condition => condition.Kind == "hydraulic-flow-rate");
        Assert.Contains(world.Conditions, condition => condition.Kind == "maintenance-access");
        Assert.Empty(world.Validate());
    }

    [Fact]
    public void Inhabitant_groups_have_explicit_motivations_activities_and_territory()
    {
        var world = DungeonGenerator.Generate(CreateDefinition());

        Assert.Equal(2, world.InhabitantGroups.Count);
        Assert.All(world.InhabitantGroups, group =>
        {
            Assert.False(string.IsNullOrWhiteSpace(group.Motivation));
            Assert.False(string.IsNullOrWhiteSpace(group.CurrentActivity));
            Assert.Contains(world.Chambers, chamber => chamber.Index == group.HomeChamberIndex);
        });
    }
}