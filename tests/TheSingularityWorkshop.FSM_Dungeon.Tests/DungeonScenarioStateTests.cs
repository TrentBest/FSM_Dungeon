using TheSingularityWorkshop.FSM_Dungeon;
using Xunit;

namespace TheSingularityWorkshop.FSM_Dungeon.Tests;

public sealed class DungeonScenarioStateTests
{
    private static DungeonScenarioState CreateScenario()
    {
        var topology = new SpatialTopology(
            [
                new SpatialRegion("entry", "Entry Gallery", new(0, 0, 0), new(8, 3, 6), 0, "Worked access gallery."),
                new SpatialRegion("silt", "Silt Hall", new(10, 0, 0), new(8, 3, 6), 0, "Water widened a natural fracture."),
                new SpatialRegion("vault", "Sealed Vault", new(20, 0, 0), new(8, 4, 8), 0, "Constructed chamber.")
            ],
            [
                new SpatialFeature("pressure-slab", "trap", "Pressure Slab", "silt", true, "Installed defensive mechanism."),
                new SpatialFeature("iron-door", "door", "Iron Door", "vault", false, "Installed vault barrier."),
                new SpatialFeature("mortar-scar", "clue", "Cracked Mortar", "silt", true, "Fresh dust marks a disturbed wall seam."),
                new SpatialFeature("secret-door", "secret-door", "Concealed Door", "silt", false, "A stone leaf is hidden behind the masonry.")
            ],
            [
                new SpatialConnection("entry-silt", "entry", "silt", "passage"),
                new SpatialConnection("silt-vault", "silt", "vault", "doorway", "iron-door"),
                new SpatialConnection("secret-passage", "silt", "vault", "concealed-doorway", "secret-door")
            ],
            relationships:
            [
                new SpatialRelationship("mortar-conceals-secret-door", "conceals", "feature", "mortar-scar",
                    "feature", "secret-door", "The disturbed mortar masks the edge of the concealed stone leaf.")
            ],
            discoveryRules:
            [
                new SpatialDiscoveryRule("mortar-scar-reveals-secret-door", "mortar-scar", "inspect",
                    ["secret-door"], "A close inspection of the disturbed mortar reveals a concealed stone leaf.")
            ]);

        return new DungeonScenarioState(
            topology,
            [
                new DungeonScenarioActorReference("party", "surps.party.test-party", "entry"),
                new DungeonScenarioActorReference("sentinel", "surps.actor.test-sentinel", "vault")
            ],
            [
                new DungeonScenarioCache("survey-ledger", "vault", "content.survey-ledger", "Stored by the original surveyors.")
            ]);
    }

    private static DungeonScenarioState ReachSilt(DungeonScenarioState state) =>
        state.Apply(new DungeonScenarioCommand(1, "party", DungeonScenarioCommandKind.Move, "silt"));

    private static DungeonScenarioState ReachVault(DungeonScenarioState state)
    {
        state = ReachSilt(state);
        state = state.Apply(new DungeonScenarioCommand(2, "party", DungeonScenarioCommandKind.Interact, "iron-door"));
        return state.Apply(new DungeonScenarioCommand(3, "party", DungeonScenarioCommandKind.Move, "vault"));
    }

    [Fact]
    public void Initial_state_knows_only_the_actor_initial_region()
    {
        var state = CreateScenario();

        Assert.Equal("entry", state.GetActorRegion("party"));
        Assert.True(state.KnowsRegion("party", "entry"));
        Assert.False(state.KnowsRegion("party", "vault"));
        Assert.False(state.KnowsFeature("party", "pressure-slab"));
    }

    [Fact]
    public void Movement_requires_a_direct_traversable_spatial_connection()
    {
        var state = CreateScenario();

        Assert.Throws<InvalidOperationException>(() =>
            state.Apply(new DungeonScenarioCommand(1, "party", DungeonScenarioCommandKind.Move, "vault")));
    }

    [Fact]
    public void Movement_discovers_the_destination_without_replacing_prior_snapshot()
    {
        var initial = CreateScenario();
        var moved = ReachSilt(initial);

        Assert.Equal("entry", initial.GetActorRegion("party"));
        Assert.Equal("silt", moved.GetActorRegion("party"));
        Assert.True(moved.KnowsRegion("party", "silt"));
    }

    [Fact]
    public void Closed_door_blocks_traversal_until_interacted_with_from_adjacent_region()
    {
        var initial = CreateScenario();
        var atSilt = ReachSilt(initial);

        Assert.False(atSilt.Topology.CanTraverse("silt-vault"));
        var opened = atSilt.Apply(new DungeonScenarioCommand(2, "party", DungeonScenarioCommandKind.Interact, "iron-door"));

        Assert.True(opened.Topology.CanTraverse("silt-vault"));
        Assert.False(atSilt.Topology.CanTraverse("silt-vault"));
        Assert.Equal(3, opened.Topology.Regions.Count);
    }

    [Fact]
    public void Inspect_requires_a_local_feature_and_records_observer_scoped_knowledge()
    {
        var state = ReachSilt(CreateScenario());
        var inspected = state.Apply(new DungeonScenarioCommand(2, "party", DungeonScenarioCommandKind.Inspect, "pressure-slab"));

        Assert.True(inspected.KnowsFeature("party", "pressure-slab"));
        Assert.False(inspected.KnowsFeature("sentinel", "pressure-slab"));
        Assert.Throws<InvalidOperationException>(() =>
            inspected.Apply(new DungeonScenarioCommand(3, "party", DungeonScenarioCommandKind.Inspect, "iron-door")));
    }

    [Fact]
    public void Recovery_requires_actor_to_be_in_the_cache_region()
    {
        var state = CreateScenario();

        Assert.Throws<InvalidOperationException>(() =>
            state.Apply(new DungeonScenarioCommand(1, "party", DungeonScenarioCommandKind.Recover, "survey-ledger")));
    }

    [Fact]
    public void Recovery_is_recorded_against_the_external_actor_reference()
    {
        var state = ReachVault(CreateScenario());
        var recovered = state.Apply(new DungeonScenarioCommand(4, "party", DungeonScenarioCommandKind.Recover, "survey-ledger"));

        Assert.True(recovered.IsCacheRecovered("survey-ledger"));
        Assert.Contains("survey-ledger", recovered.RecoveredCacheIds);
        Assert.False(state.IsCacheRecovered("survey-ledger"));
    }

    [Fact]
    public void A_cache_cannot_be_recovered_twice()
    {
        var state = ReachVault(CreateScenario())
            .Apply(new DungeonScenarioCommand(4, "party", DungeonScenarioCommandKind.Recover, "survey-ledger"));

        Assert.Throws<InvalidOperationException>(() =>
            state.Apply(new DungeonScenarioCommand(5, "sentinel", DungeonScenarioCommandKind.Recover, "survey-ledger")));
    }

    [Fact]
    public void Command_sequence_must_be_contiguous_and_monotonic()
    {
        var state = CreateScenario();

        Assert.Throws<InvalidOperationException>(() =>
            state.Apply(new DungeonScenarioCommand(2, "party", DungeonScenarioCommandKind.Move, "silt")));
    }

    [Fact]
    public void Unknown_actor_and_unknown_targets_are_rejected()
    {
        var state = CreateScenario();

        Assert.Throws<KeyNotFoundException>(() => state.GetActorRegion("missing"));
        Assert.Throws<KeyNotFoundException>(() =>
            state.Apply(new DungeonScenarioCommand(1, "party", DungeonScenarioCommandKind.Move, "missing")));
    }

    [Fact]
    public void Replaying_the_same_command_log_produces_the_same_state_digest()
    {
        var first = ReachVault(CreateScenario())
            .Apply(new DungeonScenarioCommand(4, "party", DungeonScenarioCommandKind.Recover, "survey-ledger"));
        var second = ReachVault(CreateScenario())
            .Apply(new DungeonScenarioCommand(4, "party", DungeonScenarioCommandKind.Recover, "survey-ledger"));

        Assert.Equal(first.ComputeStateDigest(), second.ComputeStateDigest());
        Assert.Equal(64, first.ComputeStateDigest().Length);
        Assert.Equal(4, first.CommandLog.Count);
    }

    [Fact]
    public void State_digest_includes_external_actor_and_cache_definitions()
    {
        var original = CreateScenario();
        var changedActorIdentity = new DungeonScenarioState(
            original.Topology,
            [
                new DungeonScenarioActorReference("party", "surps.party.different-party", "entry"),
                new DungeonScenarioActorReference("sentinel", "surps.actor.test-sentinel", "vault")
            ],
            [new DungeonScenarioCache("survey-ledger", "vault", "content.survey-ledger", "Stored by the original surveyors.")]);
        var changedCacheContent = new DungeonScenarioState(
            original.Topology,
            [
                new DungeonScenarioActorReference("party", "surps.party.test-party", "entry"),
                new DungeonScenarioActorReference("sentinel", "surps.actor.test-sentinel", "vault")
            ],
            [new DungeonScenarioCache("survey-ledger", "vault", "content.different-ledger", "Stored by the original surveyors.")]);

        Assert.NotEqual(original.ComputeStateDigest(), changedActorIdentity.ComputeStateDigest());
        Assert.NotEqual(original.ComputeStateDigest(), changedCacheContent.ComputeStateDigest());
    }

    [Fact]
    public void Different_authoritative_states_produce_different_digests()
    {
        var initial = CreateScenario();
        var moved = ReachSilt(initial);

        Assert.NotEqual(initial.ComputeStateDigest(), moved.ComputeStateDigest());
    }
    [Fact]
    public void State_digest_includes_semantic_spatial_relationships()
    {
        var original = CreateScenario();
        var relatedTopology = new SpatialTopology(
            original.Topology.Regions,
            original.Topology.Features,
            original.Topology.Connections,
            [
                new SpatialRelationship("silt-contains-pressure-slab", "contains", "region", "silt",
                    "feature", "pressure-slab", "The slab is installed in the silt hall floor.")
            ]);
        var related = new DungeonScenarioState(relatedTopology, original.Actors, original.Caches);

        Assert.NotEqual(original.ComputeStateDigest(), related.ComputeStateDigest());
    }

    [Fact]
    public void Secret_door_requires_a_clue_and_discovery_is_observer_scoped()
    {
        var atSilt = ReachSilt(CreateScenario());

        Assert.False(atSilt.Topology.CanTraverse("secret-passage"));
        Assert.Throws<InvalidOperationException>(() =>
            atSilt.Apply(new DungeonScenarioCommand(2, "party", DungeonScenarioCommandKind.Inspect, "secret-door")));
        Assert.Throws<InvalidOperationException>(() =>
            atSilt.Apply(new DungeonScenarioCommand(2, "party", DungeonScenarioCommandKind.Interact, "secret-door")));

        var discovered = atSilt.Apply(
            new DungeonScenarioCommand(2, "party", DungeonScenarioCommandKind.Inspect, "mortar-scar"));

        Assert.True(discovered.KnowsFeature("party", "secret-door"));
        Assert.False(discovered.KnowsFeature("sentinel", "secret-door"));
        Assert.False(discovered.Topology.CanTraverse("secret-passage"));

        var opened = discovered.Apply(
            new DungeonScenarioCommand(3, "party", DungeonScenarioCommandKind.Interact, "secret-door"));

        Assert.True(opened.Topology.CanTraverse("secret-passage"));
        Assert.False(discovered.Topology.CanTraverse("secret-passage"));
    }

    [Fact]
    public void Projection_contains_only_the_requesting_observers_known_spatial_facts()
    {
        var initial = CreateScenario();

        var partyView = initial.ProjectFor("party");
        var sentinelView = initial.ProjectFor("sentinel");

        Assert.Equal("entry", partyView.CurrentRegionId);
        Assert.Equal(new[] { "entry" }, partyView.Regions.Select(region => region.Id));
        Assert.Empty(partyView.Features);
        Assert.Empty(partyView.Connections);
        Assert.Empty(partyView.Relationships);

        Assert.Equal("vault", sentinelView.CurrentRegionId);
        Assert.Equal(new[] { "vault" }, sentinelView.Regions.Select(region => region.Id));
        Assert.Empty(sentinelView.Features);
        Assert.Empty(sentinelView.Connections);
    }

    [Fact]
    public void Projection_reveals_discovered_features_and_only_relationships_whose_endpoints_are_known()
    {
        var atSilt = ReachSilt(CreateScenario());
        var beforeInspection = atSilt.ProjectFor("party");

        Assert.Equal(new[] { "entry", "silt" }, beforeInspection.Regions.Select(region => region.Id).Order(StringComparer.Ordinal));
        Assert.Single(beforeInspection.Connections);
        Assert.Empty(beforeInspection.Features);
        Assert.Empty(beforeInspection.Relationships);

        var discovered = atSilt.Apply(
            new DungeonScenarioCommand(2, "party", DungeonScenarioCommandKind.Inspect, "mortar-scar"));
        var afterInspection = discovered.ProjectFor("party");

        Assert.Contains(afterInspection.Features, feature => feature.Id == "mortar-scar");
        Assert.Contains(afterInspection.Features, feature => feature.Id == "secret-door");
        Assert.Single(afterInspection.Relationships);
        Assert.DoesNotContain(afterInspection.Connections, connection => connection.Id == "secret-passage");
        Assert.Empty(discovered.ProjectFor("sentinel").Features);
    }

    [Fact]
    public void Projection_rejects_unknown_observer_references()
    {
        Assert.Throws<KeyNotFoundException>(() => CreateScenario().ProjectFor("missing"));
    }

    [Fact]
    public void State_digest_includes_spatial_discovery_rules()
    {
        var original = CreateScenario();
        var withoutRules = new SpatialTopology(
            original.Topology.Regions,
            original.Topology.Features,
            original.Topology.Connections);
        var comparison = new DungeonScenarioState(withoutRules, original.Actors, original.Caches);

        Assert.NotEqual(original.ComputeStateDigest(), comparison.ComputeStateDigest());
    }

    [Fact]
    public void Observer_projection_includes_evidence_only_for_known_spatial_identities()
    {
        var original = CreateScenario();
        var topology = new SpatialTopology(
            original.Topology.Regions,
            original.Topology.Features,
            original.Topology.Connections,
            original.Topology.Relationships,
            original.Topology.DiscoveryRules,
            [
                new SpatialEvidence("entry-survey", "region", "entry", SpatialEvidenceStatus.Established,
                    "The gallery was deliberately cut as an access route.", "Original construction record."),
                new SpatialEvidence("vault-rumor", "region", "vault", SpatialEvidenceStatus.Disputed,
                    "A later account claims the vault predates the waterworks.", "Unverified oral account."),
                new SpatialEvidence("door-clue", "feature", "secret-door", SpatialEvidenceStatus.Observed,
                    "A narrow stone seam is visible behind the mortar.", "Close inspection of the mortar scar."),
                new SpatialEvidence("entry-silt-passage", "connection", "entry-silt", SpatialEvidenceStatus.Established,
                    "A maintained service passage joins the entry gallery to the silt hall.", "Original waterworks construction plan."),
                new SpatialEvidence("silt-vault-passage", "connection", "silt-vault", SpatialEvidenceStatus.Disputed,
                    "A later account claims the sealed doorway was once an open water channel.", "Unverified maintenance ledger annotation.")
            ]);
        var state = new DungeonScenarioState(topology, original.Actors, original.Caches);

        var initial = state.ProjectFor("party");
        Assert.Single(initial.Evidence);
        Assert.Equal("entry-survey", initial.Evidence[0].Id);
        Assert.DoesNotContain(initial.Evidence, item => item.Id == "vault-rumor");
        Assert.DoesNotContain(initial.Evidence, item => item.Id == "entry-silt-passage");
        Assert.DoesNotContain(initial.Evidence, item => item.Id == "silt-vault-passage");

        var atSilt = ReachSilt(state);
        var beforeClue = atSilt.ProjectFor("party");
        Assert.Contains(beforeClue.Evidence, item => item.Id == "entry-silt-passage");
        Assert.DoesNotContain(beforeClue.Evidence, item => item.Id == "door-clue");
        Assert.DoesNotContain(beforeClue.Evidence, item => item.Id == "silt-vault-passage");

        var afterClue = atSilt.Apply(new DungeonScenarioCommand(2, "party", DungeonScenarioCommandKind.Inspect, "mortar-scar"))
            .ProjectFor("party");
        Assert.Contains(afterClue.Evidence, item => item.Id == "door-clue" && item.Status == SpatialEvidenceStatus.Observed);
    }

    [Fact]
    public void State_digest_includes_epistemic_evidence()
    {
        var original = CreateScenario();
        var withEvidence = new SpatialTopology(original.Topology.Regions, original.Topology.Features,
            original.Topology.Connections, original.Topology.Relationships, original.Topology.DiscoveryRules,
            [new SpatialEvidence("entry-origin", "region", "entry", SpatialEvidenceStatus.Established,
                "The gallery was deliberately excavated.", "Survey record A.")]);
        var changed = new DungeonScenarioState(withEvidence, original.Actors, original.Caches);

        Assert.NotEqual(original.ComputeStateDigest(), changed.ComputeStateDigest());
    }

}
