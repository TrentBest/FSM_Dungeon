using TheSingularityWorkshop.Renderer;
using TheSingularityWorkshop.FSM_Dungeon.Geology;
using System.Text.Json;
using TheSingularityWorkshop.FSM_Dungeon;

var outputPath = args.Length > 0 ? args[0] : "docs/data/dungeon.json";
var outputDirectory = Path.GetDirectoryName(Path.GetFullPath(outputPath))!;
Directory.CreateDirectory(outputDirectory);
var jsonOptions = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

var catacombs = DungeonGenerator.Generate(new DungeonDefinition(
    "beneath-the-first-lantern",
    "The Catacombs Beneath the First Lantern",
    20261121,
    new DungeonOrigin(
        "constructed-excavation",
        "The first settlement cut a route into the limestone shelf to reach a buried spring.",
        "The lower chambers protected the water route; later occupants sealed the deepest access.",
        "The first chambers predate the current town. Flooding, repairs, occupation, and abandonment left distinct traces."),
    18,
    [
        new InhabitantGroupDefinition(
            "lantern-wardens", "Lantern Wardens",
            "They guard the sealed spring route under an old order that has never been formally revoked.",
            "Patrolling the threshold and inspecting the old seals.", 3),
        new InhabitantGroupDefinition(
            "mossbound-scavengers", "Mossbound Scavengers",
            "They shelter in the damp upper chambers and salvage metal left by the excavation crews.",
            "Sorting salvage and tending a sheltered sleeping place.", 11),
        new InhabitantGroupDefinition(
            "deep-burrowers", "Deep Burrowers",
            "They follow the spring's mineral deposits and avoid the wardens' lit territory.",
            "Foraging near the damp lower passages.", 16)
    ],
    additionalPassageCount: 3,
    site: new DungeonSiteReference("singularity-city", "city", "first-lantern"),
    conditions:
    [
        new DungeonCondition("spring-seal", "water-control", "sealed", "", "An old stone gate protects the buried spring route."),
        new DungeonCondition("burial-layers", "historical-strata", "4", "layers", "Successive burial and occupation layers remain visible."),
        new DungeonCondition("disturbance", "recent-disturbance", "localized", "", "Fresh marks appear near a passage that was sealed for generations.")
    ]));

var sewer = DungeonGenerator.Generate(new DungeonDefinition(
    "singularity-city-underworks",
    "The Underworks of Singularity City",
    20261122,
    new DungeonOrigin(
        "municipal-infrastructure",
        "A stormwater and service network was excavated as the city expanded across the basin.",
        "Carry runoff toward the outfall, provide inspection access, and keep essential city services reachable.",
        "The oldest culverts were built first; later districts added branches, reinforced junctions, and bypasses."),
    22,
    [
        new InhabitantGroupDefinition(
            "maintenance-crew-seven", "Maintenance Crew Seven",
            "They keep the flood gates and inspection routes functioning to protect the districts above.",
            "Inspecting a pressure gate and clearing debris from a service channel.", 2),
        new InhabitantGroupDefinition(
            "culvert-dwellers", "Culvert Dwellers",
            "They seek dry shelter and food scraps while avoiding the lit maintenance routes.",
            "Gathering salvage above the normal waterline.", 10),
        new InhabitantGroupDefinition(
            "outfall-hunters", "Outfall Hunters",
            "They follow fish and other food sources toward the outfall, defending access to the deeper channels.",
            "Watching the current and guarding a submerged crossing.", 19)
    ],
    additionalPassageCount: 24,
    site: new DungeonSiteReference("singularity-city", "city", "stormwater-district"),
    conditions:
    [
        new DungeonCondition("main-flow", "hydraulic-flow-rate", "2.4", "m3/s", "Runoff moves east through the main collector toward the outfall."),
        new DungeonCondition("water-level", "water-level", "0.8", "m", "The ordinary waterline leaves narrow maintenance ledges exposed."),
        new DungeonCondition("gate-12", "flow-control", "partially-blocked", "", "Debris has reduced the capacity of a downstream gate."),
        new DungeonCondition("air-quality", "atmospheric-condition", "poor", "", "Stagnant pockets require maintenance crews to use protective equipment."),
        new DungeonCondition("service-access", "maintenance-access", "limited", "", "Two inspection ladders are damaged and one route is flooded.")
    ]));


// A compact authored-provenance proof exercises the chamber-specific domain contract.
// The larger legacy worlds above intentionally continue to demonstrate the explicit
// dungeon-origin fallback when no complete chamber dossier has been authored.
var authoredChamberWorld = DungeonGenerator.Generate(new DungeonDefinition(
    "lantern-vault-provenance-proof",
    "Lantern Vault — Chamber Provenance Proof",
    20261210,
    new DungeonOrigin(
        "constructed-waterworks",
        "A buried waterworks was excavated beneath the old settlement.",
        "Protect and maintain the lower spring route.",
        "The facility was expanded in distinct construction phases."),
    3,
    additionalPassageCount: 1,
    chamberDefinitions:
    [
        new DungeonChamberDefinition(
            "lantern-vault.entry-gallery",
            "Entry Gallery",
            "Excavated as a staging chamber where maintenance crews could unload tools before entering the lower works.",
            "The gallery was used during the original waterworks construction and later retained as the primary service entrance.",
            "Provides a dry arrival and equipment staging area."),
        new DungeonChamberDefinition(
            "lantern-vault.sentinel-arch",
            "Sentinel Arch",
            "A narrow natural limestone throat was widened just enough to carry a controlled crossing.",
            "The arch was reinforced after the Isolation Crossing was sealed; the guardian post was installed during that later security phase.",
            "Restricts access to the sealed Isolation Crossing."),
        new DungeonChamberDefinition(
            "lantern-vault.service-gallery",
            "Service Gallery",
            "A maintenance gallery was cut parallel to the main water channel to allow inspection without entering the flow.",
            "Workers used the gallery for gate service and periodic clearing before the lower route was isolated.",
            "Provides access to the water-control equipment.")
    ]));


var cavernRegions = new[]
{
    new SpatialRegion("west-ledge", "West Ledge", new SpatialPoint3(0, 0, 0),
        new SpatialExtent3(18, 7, 12), 0, "A limestone shelf exposed by a deep erosional fissure."),
    new SpatialRegion("east-ledge", "East Ledge", new SpatialPoint3(34, -2, 0),
        new SpatialExtent3(16, 9, 12), -2, "A fractured shelf separated from the west ledge by the fissure."),
    new SpatialRegion("upper-gallery", "Upper Gallery", new SpatialPoint3(4, 18, 7),
        new SpatialExtent3(12, 8, 10), 18, "A higher passage reached by a narrow vertical shaft.")
};
var cavernFeatures = new[]
{
    new SpatialFeature("great-fissure", "chasm", "The Great Fissure", null, true,
        "A deep geological fracture split the original limestone shelf.",
        new SpatialPlacement3(new(18, -4, 0), new(34, 3, 12))),
    new SpatialFeature("rope-bridge", "bridge", "The Suspended Rope Bridge", null, true,
        "Explorers installed a temporary crossing between the separated ledges."),
    new SpatialFeature("west-shaft-ladder", "ladder", "The West Shaft Ladder", "west-ledge", true,
        "A fixed ladder descends from the upper gallery to the west ledge.",
        new SpatialPlacement3(new(2, 0, 2), new(3, 7, 3)))
};
var cavernConnections = new[]
{
    new SpatialConnection("ledge-crossing", "west-ledge", "east-ledge", "walk", "rope-bridge"),
    new SpatialConnection("shaft-access", "west-ledge", "upper-gallery", "climb", "west-shaft-ladder")
};
var cavernRelationships = new[]
{
    new SpatialRelationship("upper-gallery-contains-shaft-ladder", "contains", "region", "upper-gallery",
        "feature", "west-shaft-ladder", "The ladder is the maintained access feature for the upper gallery."),
    new SpatialRelationship("west-ledge-contains-bridge-anchor", "contains", "region", "west-ledge",
        "feature", "rope-bridge", "The bridge's western anchorage is fixed into the west ledge.")
};
var intactCavern = new SpatialTopology(cavernRegions, cavernFeatures, cavernConnections, cavernRelationships);
var collapsedCavern = intactCavern.WithFeatureOperationalState("rope-bridge", false);

var limestone = new MaterialReference("materials", "rock/limestone");
var quartz = new MaterialReference("materials", "mineral/quartz");
var hematite = new MaterialReference("materials", "mineral/hematite");
var geology = new GeologicalWorld(intactCavern,
[
    new GeologicalProfile("west-ledge-profile", "west-ledge", "m", "local cavern datum",
    [
        new GeologicalLayer("west-limestone", "Limestone host", limestone, 12, 0, "carbonate sedimentation and lithification", "older"),
        new GeologicalLayer("west-fracture-zone", "Fractured zone", new MaterialReference("materials", "rock/breccia"), 0, -4, "tectonic fracturing and brecciation", "younger")
    ]),
    new GeologicalProfile("east-ledge-profile", "east-ledge", "m", "local cavern datum",
    [
        new GeologicalLayer("east-limestone", "Limestone host", limestone, 12, 0, "carbonate sedimentation and lithification", "older")
    ]),
    new GeologicalProfile("upper-gallery-profile", "upper-gallery", "m", "local cavern datum",
    [
        new GeologicalLayer("upper-limestone", "Limestone host", limestone, 17, 7, "carbonate sedimentation and lithification", "older")
    ])
],
[
    new MaterialOccurrence("west-quartz-vein", "West Quartz Vein", "vein", "west-ledge",
        quartz, new SpatialBounds3(new(3, 1, 2), new(12, 4, 5)),
        "Silica-bearing fluids filled a fracture after the host limestone formed.",
        [new MaterialGradeObservation(86, "%", "volume", "visual mapping estimate", 0.55)],
        [new MaterialQuantityEstimate(18, "m3", "bounded geometry estimate", 0.7)]),
    new MaterialOccurrence("west-hematite-pocket", "Hematite Pocket", "pocket", "west-ledge",
        hematite, new SpatialBounds3(new(13, 2, 1), new(16, 5, 4)),
        "Iron oxide accumulated in a secondary cavity along the fractured zone.",
        [new MaterialGradeObservation(31, "%", "mass", "field sample assay", 0.82)],
        [new MaterialQuantityEstimate(6.5, "tonnes", "sample and volume estimate", 0.6)]),
    new MaterialOccurrence("east-quartz-seam", "East Quartz Seam", "seam", "east-ledge",
        quartz, new SpatialBounds3(new(37, 0, 3), new(46, 3, 6)),
        "A separate silica-bearing fracture was mineralized during later fluid circulation.")
],
[
    new GeologicalEvent("west-quartz-formation", "west-ledge", 10, "formation",
        "Silica-bearing fluids filled the west fracture after the limestone host formed.",
        ["west-quartz-vein"], "Cross-cutting mineralized fracture"),
    new GeologicalEvent("west-hematite-formation", "west-ledge", 18, "secondary-mineralization",
        "Iron oxide accumulated in a secondary cavity.",
        ["west-hematite-pocket"], "Oxide coating and cavity fill"),
    new GeologicalEvent("east-quartz-formation", "east-ledge", 25, "formation",
        "A separate fracture was mineralized during a later fluid circulation event.",
        ["east-quartz-seam"], "Mineralized seam texture"),
    new GeologicalEvent("west-quartz-exposure", "west-ledge", 70, "exposure",
        "Erosion exposed part of the quartz vein at the ledge face.",
        ["west-quartz-vein"], "Freshly exposed vein surface"),
    new GeologicalEvent("west-quartz-discovery", "west-ledge", 90, "discovery",
        "An explorer first recorded the exposed quartz vein.",
        ["west-quartz-vein"], "Initial field observation"),
    new GeologicalEvent("west-quartz-survey", "west-ledge", 110, "survey",
        "The exposed vein was mapped and bounded in three dimensions.",
        ["west-quartz-vein"], "Measured occurrence bounds")
]);

var cavernProof = new
{
    name = "The Great Fissure",
    description = "Two natural ledges are divided by a deep chasm. A suspended bridge provides a mutable crossing; a ladder reaches an upper gallery.",
    regions = intactCavern.Regions,
    features = intactCavern.Features,
    connections = intactCavern.Connections,
    relationships = intactCavern.Relationships,
    states = new[]
    {
        new
        {
            id = "bridge-intact",
            name = "Before the bridge is destroyed",
            bridgeOperational = intactCavern.Features.Single(feature => feature.Id == "rope-bridge").IsOperational,
            traversableConnections = intactCavern.Connections.Where(connection => intactCavern.CanTraverse(connection.Id)).Select(connection => connection.Id).ToArray()
        },
        new
        {
            id = "bridge-destroyed",
            name = "After the bridge is destroyed",
            bridgeOperational = collapsedCavern.Features.Single(feature => feature.Id == "rope-bridge").IsOperational,
            traversableConnections = collapsedCavern.Connections.Where(connection => collapsedCavern.CanTraverse(connection.Id)).Select(connection => connection.Id).ToArray()
        }
    }
};

// A renderer-neutral scene description derived from the domain topology. This is input
// for a downstream Renderer/Visualize host, not a RenderFrame or a second scene authority.
var renderScene = new
{
    schemaVersion = "1.0",
    source = "TheSingularityWorkshop.FSM_Dungeon.SpatialTopology",
    worldId = "great-fissure",
    regions = intactCavern.Regions.Select(region => new
    {
        entityId = region.Id,
        region.Name,
        origin = region.Origin,
        extent = region.Extent,
        center = new SpatialPoint3(
            region.Origin.X + region.Extent.Width / 2,
            region.Origin.Y + region.Extent.Height / 2,
            region.Origin.Z + region.Extent.Depth / 2),
        // Axis-aligned region bounds are real domain geometry, represented as a closed box mesh.
        // They are a spatial envelope, not a claim about detailed cave-wall surfaces.
        geometry = new
        {
            primitive = "axis-aligned-region-bounds",
            vertices = new[]
            {
                new SpatialPoint3(region.Origin.X, region.Origin.Y, region.Origin.Z),
                new SpatialPoint3(region.Origin.X + region.Extent.Width, region.Origin.Y, region.Origin.Z),
                new SpatialPoint3(region.Origin.X + region.Extent.Width, region.Origin.Y + region.Extent.Height, region.Origin.Z),
                new SpatialPoint3(region.Origin.X, region.Origin.Y + region.Extent.Height, region.Origin.Z),
                new SpatialPoint3(region.Origin.X, region.Origin.Y, region.Origin.Z + region.Extent.Depth),
                new SpatialPoint3(region.Origin.X + region.Extent.Width, region.Origin.Y, region.Origin.Z + region.Extent.Depth),
                new SpatialPoint3(region.Origin.X + region.Extent.Width, region.Origin.Y + region.Extent.Height, region.Origin.Z + region.Extent.Depth),
                new SpatialPoint3(region.Origin.X, region.Origin.Y + region.Extent.Height, region.Origin.Z + region.Extent.Depth)
            },
            triangleIndices = new uint[]
            {
                0, 2, 1, 0, 3, 2,
                4, 5, 6, 4, 6, 7,
                0, 1, 5, 0, 5, 4,
                3, 7, 6, 3, 6, 2,
                0, 4, 7, 0, 7, 3,
                1, 2, 6, 1, 6, 5
            }
        },
        region.FloorElevation,
        region.FormationReason
    }),
    features = intactCavern.Features.Select(feature => new
    {
        entityId = feature.Id,
        feature.Kind,
        feature.Name,
        feature.RegionId,
        feature.IsOperational,
        feature.FormationReason,
        feature.Placement,
        geometryStatus = feature.Placement is null ? "not-authored" : "bounded-envelope"
    }),
    connections = intactCavern.Connections.Select(connection => new
    {
        entityId = connection.Id,
        connection.FromRegionId,
        connection.ToRegionId,
        connection.TraversalMode,
        connection.RequiredFeatureId,
        isTraversable = intactCavern.CanTraverse(connection.Id)
    }),
    relationships = intactCavern.Relationships,
    stateVariants = new[]
    {
        new
        {
            id = "bridge-intact",
            isTraversable = intactCavern.Connections.ToDictionary(
                connection => connection.Id, connection => intactCavern.CanTraverse(connection.Id))
        },
        new
        {
            id = "bridge-destroyed",
            isTraversable = collapsedCavern.Connections.ToDictionary(
                connection => connection.Id, connection => collapsedCavern.CanTraverse(connection.Id))
        }
    }
};

// Compose an actual Renderer RenderFrame from Dungeon-owned region envelopes.
// Renderer is a build-time contract dependency here; runtime capability delivery remains
// the FSM_COS/MicroBundle responsibility described in docs/RENDERER_VISUALIZE_INTEGRATION.md.
var observer = new System.Numerics.Vector3(
    (float)(intactCavern.Regions.First().Origin.X + intactCavern.Regions.First().Extent.Width / 2),
    (float)(intactCavern.Regions.First().Origin.Y + intactCavern.Regions.First().Extent.Height / 2),
    (float)(intactCavern.Regions.First().Origin.Z + intactCavern.Regions.First().Extent.Depth / 2));
var renderView = new RenderView(observer, System.Numerics.Matrix4x4.Identity, System.Numerics.Matrix4x4.Identity);
var renderHorizons = new[]
{
    new EventHorizon("interactive", 4, 60),
    new EventHorizon("near", 12, 20),
    new EventHorizon("distant", 30, 2)
};
var renderResources = new Dictionary<ulong, object>();
var renderCommands = new List<RenderDrawCommand>();
foreach (var region in intactCavern.Regions.OrderBy(region => region.Id, StringComparer.Ordinal))
{
    var center = new System.Numerics.Vector3(
        (float)(region.Origin.X + region.Extent.Width / 2),
        (float)(region.Origin.Y + region.Extent.Height / 2),
        (float)(region.Origin.Z + region.Extent.Depth / 2));
    var distance = System.Numerics.Vector3.Distance(observer, center);
    var horizon = ObserverDistance.Select(distance, renderHorizons);
    var desiredRepresentation = horizon.Name switch
    {
        "interactive" => RepresentationTarget.Interactive,
        "near" => RepresentationTarget.Near,
        "distant" => RepresentationTarget.Distant,
        _ => RepresentationTarget.Aggregate
    };
    var computationContext = new RendererComputationContext(
        $"dungeon-region:{region.Id}",
        desiredRepresentation);
    using var computationMachine = new RendererComputationMachine(computationContext);
    var activeRepresentation = computationMachine.Advance();
    if (activeRepresentation != desiredRepresentation)
    {
        throw new InvalidOperationException(
            $"Renderer FSM selected {activeRepresentation} for region '{region.Id}', expected {desiredRepresentation}.");
    }

    var representation = activeRepresentation switch
    {
        RepresentationTarget.Interactive => RendererRepresentation.Interactive,
        RepresentationTarget.Near => RendererRepresentation.Near,
        RepresentationTarget.Distant => RendererRepresentation.Distant,
        RepresentationTarget.Aggregate => RendererRepresentation.Aggregate,
        RepresentationTarget.Semantic => RendererRepresentation.Semantic,
        _ => throw new ArgumentOutOfRangeException(nameof(activeRepresentation))
    };
    var entityId = StableRenderId("region:" + region.Id);
    var geometryId = StableRenderId("geometry:" + region.Id + ":bounds");
    var materialId = StableRenderId("material:limestone-envelope");
    var vertices = new[]
    {
        new SpatialPoint3(region.Origin.X, region.Origin.Y, region.Origin.Z),
        new SpatialPoint3(region.Origin.X + region.Extent.Width, region.Origin.Y, region.Origin.Z),
        new SpatialPoint3(region.Origin.X + region.Extent.Width, region.Origin.Y + region.Extent.Height, region.Origin.Z),
        new SpatialPoint3(region.Origin.X, region.Origin.Y + region.Extent.Height, region.Origin.Z),
        new SpatialPoint3(region.Origin.X, region.Origin.Y, region.Origin.Z + region.Extent.Depth),
        new SpatialPoint3(region.Origin.X + region.Extent.Width, region.Origin.Y, region.Origin.Z + region.Extent.Depth),
        new SpatialPoint3(region.Origin.X + region.Extent.Width, region.Origin.Y + region.Extent.Height, region.Origin.Z + region.Extent.Depth),
        new SpatialPoint3(region.Origin.X, region.Origin.Y + region.Extent.Height, region.Origin.Z + region.Extent.Depth)
    };
    var indices = new uint[]
    {
        0, 2, 1, 0, 3, 2, 4, 5, 6, 4, 6, 7,
        0, 1, 5, 0, 5, 4, 3, 7, 6, 3, 6, 2,
        0, 4, 7, 0, 7, 3, 1, 2, 6, 1, 6, 5
    };
    renderResources[geometryId] = new { regionId = region.Id, vertices, triangleIndices = indices };
    renderCommands.Add(new RenderDrawCommand(
        new RenderResourceId(geometryId),
        new RenderResourceId(materialId),
        System.Numerics.Matrix4x4.Identity,
        indices.Length,
        0,
        0,
        representation,
        entity: new RenderEntityId(entityId)));
}
var dungeonRenderFrame = new RenderFrame(renderView, renderCommands);
var renderFrameProof = new
{
    schemaVersion = "1.0",
    source = "TheSingularityWorkshop.FSM_Dungeon.SpatialTopology",
    backendStatus = "renderer-frame-created;visualize-submission-pending",
    observer = new { x = renderView.ObserverPosition.X, y = renderView.ObserverPosition.Y, z = renderView.ObserverPosition.Z },
    commands = dungeonRenderFrame.Commands.Select(command => new
    {
        entityId = command.Entity.Value,
        geometryResourceId = command.Geometry.Value,
        materialResourceId = command.Material.Value,
        representation = command.Representation.ToString(),
        command.IndexCount,
        command.FirstIndex,
        command.BaseVertex,
        worldTransform = command.WorldTransform
    }),
    geometryResources = renderResources.Select(pair => new { resourceId = pair.Key, payload = pair.Value })
};

// Move the observer without mutating Dungeon topology. Representation may change;
// semantic entity identity must not. The same FSM/API path is exercised at each view.
var observerPositions = new[]
{
    new { id = "west-ledge-observer", position = observer },
    new { id = "remote-observer", position = new System.Numerics.Vector3(1000, 1000, 1000) }
};
var observerFrames = observerPositions.Select(view =>
{
    var entities = new List<object>();
    var representations = new Dictionary<string, string>(StringComparer.Ordinal);
    var frameCommands = new List<RenderDrawCommand>();
    foreach (var region in intactCavern.Regions.OrderBy(region => region.Id, StringComparer.Ordinal))
    {
        var center = new System.Numerics.Vector3(
            (float)(region.Origin.X + region.Extent.Width / 2),
            (float)(region.Origin.Y + region.Extent.Height / 2),
            (float)(region.Origin.Z + region.Extent.Depth / 2));
        var distance = System.Numerics.Vector3.Distance(view.position, center);
        var horizon = ObserverDistance.Select(distance, renderHorizons);
        var desired = horizon.Name switch
        {
            "interactive" => RepresentationTarget.Interactive,
            "near" => RepresentationTarget.Near,
            "distant" => RepresentationTarget.Distant,
            _ => RepresentationTarget.Aggregate
        };
        var context = new RendererComputationContext($"dungeon-region:{region.Id}", desired);
        using var machine = new RendererComputationMachine(context);
        var active = machine.Advance();
        if (active != desired)
            throw new InvalidOperationException($"Observer '{view.id}' selected {active} for '{region.Id}', expected {desired}.");

        var stableId = StableRenderId("region:" + region.Id);
        representations.Add(region.Id, active.ToString());
        entities.Add(new { regionId = region.Id, entityId = stableId, representation = active.ToString(), distance });

        var geometryId = StableRenderId("geometry:" + region.Id + ":bounds");
        var materialId = StableRenderId("material:limestone-envelope");
        frameCommands.Add(new RenderDrawCommand(
            new RenderResourceId(geometryId),
            new RenderResourceId(materialId),
            System.Numerics.Matrix4x4.Identity,
            36,
            0,
            0,
            active switch
            {
                RepresentationTarget.Interactive => RendererRepresentation.Interactive,
                RepresentationTarget.Near => RendererRepresentation.Near,
                RepresentationTarget.Distant => RendererRepresentation.Distant,
                RepresentationTarget.Aggregate => RendererRepresentation.Aggregate,
                RepresentationTarget.Semantic => RendererRepresentation.Semantic,
                _ => throw new ArgumentOutOfRangeException(nameof(active))
            },
            entity: new RenderEntityId(stableId)));
    }

    var observerView = new RenderView(
        view.position,
        System.Numerics.Matrix4x4.Identity,
        System.Numerics.Matrix4x4.Identity);
    var observerRenderFrame = new RenderFrame(observerView, frameCommands);
    return new
    {
        observerId = view.id,
        entities,
        representations,
        renderFrame = new
        {
            commandCount = observerRenderFrame.Commands.Count,
            commands = observerRenderFrame.Commands.Select(command => new
            {
                entityId = command.Entity.Value,
                geometryResourceId = command.Geometry.Value,
                materialResourceId = command.Material.Value,
                representation = command.Representation.ToString(),
                command.IndexCount
            })
        }
    };
}).ToArray();

var stableIdentityAcrossObservers = observerFrames[0].entities
    .Zip(observerFrames[1].entities)
    .All(pair => pair.First.GetType().GetProperty("entityId")!.GetValue(pair.First)!.Equals(
        pair.Second.GetType().GetProperty("entityId")!.GetValue(pair.Second)));
var representationChangedAcrossObservers = observerFrames[0].representations
    .Any(pair => observerFrames[1].representations[pair.Key] != pair.Value);
if (!stableIdentityAcrossObservers)
    throw new InvalidOperationException("Renderer entity identity changed when only the observer moved.");
if (!representationChangedAcrossObservers)
    throw new InvalidOperationException("The observer positions did not produce a representation transition.");

var observerTransitionProof = new
{
    schemaVersion = "1.0",
    source = "Renderer.ObserverDistance + RendererComputationMachine/FSM_API",
    stableIdentityAcrossObservers,
    representationChangedAcrossObservers,
    observers = observerFrames
};

var hydraulicSimulation = new HydraulicSimulation(new HydraulicNetworkDefinition(sewer,
    [
        new HydraulicChamber(0, 3.0, 2.0, 2.0, 4.0),
        new HydraulicChamber(1, 2.0, 2.0, 0.2, 3.0),
        new HydraulicChamber(2, 0.5, 2.0, 0.1, 2.0, inflowCubicMetersPerSecond: 0.15)
    ],
    [
        new HydraulicPassage(0, 1, 0.0, 0.4, 0.2),
        new HydraulicPassage(1, 2, 0.0, 0.25, 0.15, blockageFraction: 0.35)
    ]));
var hydraulicSnapshots = Enumerable.Range(0, 6)
    .Select(_ => hydraulicSimulation.Step(10))
    .ToArray();

// A domain-backed mechanism proof for the authored loose-flagstone teaching encounter.
// This proves the stable feature/region/trigger/effect relationship and deterministic event ledger;
// the browser encounter remains a separate host fixture until it consumes this proof at runtime.
var delveMechanismTopology = new SpatialTopology(
    [new SpatialRegion("threshold-chamber", "Threshold Chamber", new SpatialPoint3(0, 0, 0),
        new SpatialExtent3(8, 4, 8), 0, "A small chamber cut into the limestone approach.")],
    [
        new SpatialFeature("loose-flagstone", "concealed-mechanism", "Loose Flagstone", "threshold-chamber", true,
            "A later occupant concealed a pressure plate beneath a removable stone."),
        new SpatialFeature("treasure-cache", "cache", "Small Treasure Cache", "threshold-chamber", true,
            "A former occupant hid supplies beneath the loose stone."),
        new SpatialFeature("flagstone-pressure-plate", "pressure-plate", "Pressure Plate", "threshold-chamber", true,
            "A spring-loaded trigger sits beneath the flagstone.")
    ],
    relationships:
    [
        new SpatialRelationship("threshold-contains-flagstone", "contains", "region", "threshold-chamber",
            "feature", "loose-flagstone", "The flagstone is part of the threshold chamber floor."),
        new SpatialRelationship("flagstone-conceals-cache", "conceals", "feature", "loose-flagstone",
            "feature", "treasure-cache", "The cache is hidden beneath the loose flagstone."),
        new SpatialRelationship("flagstone-conceals-pressure-plate", "conceals", "feature", "loose-flagstone",
            "feature", "flagstone-pressure-plate", "The trigger plate is hidden beneath the same stone.")
    ],
    discoveryRules:
    [
        new SpatialDiscoveryRule("inspect-flagstone-reveals-cache", "loose-flagstone", "inspect",
            ["treasure-cache"], "A first inspection lifts the loose stone enough to reveal the cache."),
        new SpatialDiscoveryRule("inspect-cache-reveals-pressure-plate", "treasure-cache", "inspect",
            ["flagstone-pressure-plate"], "A closer inspection of the cache reveals the pressure plate beneath it.")
    ]);
var delveMechanismDefinition = new DungeonMechanismDefinition(
    "flagstone-dart-trap", "loose-flagstone", "threshold-chamber",
    new DungeonMechanismTrigger("flagstone-pressure-plate", "pressure", "loose-flagstone"), true,
    [
        new DungeonMechanismEffect("hazard.activation.request", "dart-channel", "release", null,
            "The pressure plate releases the spring-loaded dart channel."),
        new DungeonMechanismEffect("actor.consequence.request", "surps.actor.external", "evaluate-impact", null,
            "The host must evaluate the dart impact against its authenticated actor state.")
    ]);
var delveMechanismState = new DungeonMechanismState(delveMechanismTopology, [delveMechanismDefinition]);
var sprungDelveMechanism = delveMechanismState.Trigger(
    "flagstone-pressure-plate", "descent-party.external", "threshold-chamber");
var delveMechanismProof = new
{
    schemaVersion = "1.0",
    source = "TheSingularityWorkshop.FSM_Dungeon.DungeonMechanismState",
    scenario = "authored-loose-flagstone-teaching-fixture",
    feature = delveMechanismTopology.Features.Single(feature => feature.Id == "loose-flagstone"),
    relationships = delveMechanismTopology.Relationships,
    discoveryRules = delveMechanismTopology.DiscoveryRules,
    mechanism = delveMechanismState.Mechanisms.Single(),
    activationCount = sprungDelveMechanism.GetActivationCount("flagstone-dart-trap"),
    events = sprungDelveMechanism.Events,
    stateDigest = sprungDelveMechanism.ComputeStateDigest(),
    consequenceBoundary = "Effect requests only; the host/SURPS/Physics adapters own actor and physical consequences."
};
if (sprungDelveMechanism.Events.Count != delveMechanismDefinition.Effects.Count
    || sprungDelveMechanism.Events.Where((item, index) => item.EffectIndex != index + 1).Any())
    throw new InvalidOperationException("The loose-flagstone mechanism proof did not preserve authored effect order.");

var worlds = new[] { catacombs, sewer };
await File.WriteAllTextAsync(Path.Combine(outputDirectory, "dungeon.json"),
    JsonSerializer.Serialize(catacombs, jsonOptions));
await File.WriteAllTextAsync(Path.Combine(outputDirectory, "sewer.json"),
    JsonSerializer.Serialize(sewer, jsonOptions));
await File.WriteAllTextAsync(Path.Combine(outputDirectory, "worlds.json"),
    JsonSerializer.Serialize(worlds, jsonOptions));
await File.WriteAllTextAsync(Path.Combine(outputDirectory, "chamber-provenance.json"),
    JsonSerializer.Serialize(authoredChamberWorld, jsonOptions));
await File.WriteAllTextAsync(Path.Combine(outputDirectory, "hydraulic.json"),
    JsonSerializer.Serialize(hydraulicSnapshots, jsonOptions));
await File.WriteAllTextAsync(Path.Combine(outputDirectory, "spatial.json"),
    JsonSerializer.Serialize(cavernProof, jsonOptions));
await File.WriteAllTextAsync(Path.Combine(outputDirectory, "render-scene.json"),
    JsonSerializer.Serialize(renderScene, jsonOptions));
await File.WriteAllTextAsync(Path.Combine(outputDirectory, "render-frame.json"),
    JsonSerializer.Serialize(renderFrameProof, jsonOptions));
await File.WriteAllTextAsync(Path.Combine(outputDirectory, "observer-transitions.json"),
    JsonSerializer.Serialize(observerTransitionProof, jsonOptions));
await File.WriteAllTextAsync(Path.Combine(outputDirectory, "geology.json"),
    JsonSerializer.Serialize(geology, jsonOptions));
await File.WriteAllTextAsync(Path.Combine(outputDirectory, "mechanism-proof.json"),
    JsonSerializer.Serialize(delveMechanismProof, jsonOptions));

foreach (var world in worlds)
{
    Console.WriteLine($"Generated {world.Definition.Name}");
    Console.WriteLine($"Seed: {world.Definition.Seed}");
    Console.WriteLine($"Chambers: {world.Chambers.Count}; passages: {world.Passages.Count}; inhabitant groups: {world.InhabitantGroups.Count}; conditions: {world.Conditions.Count}");
    Console.WriteLine($"Host anchor: {world.Site?.HostId}/{world.Site?.AnchorId}");
    Console.WriteLine($"Connected: {world.IsConnected()}; validation errors: {world.Validate().Count}");
}
Console.WriteLine($"Authored chamber proof: {authoredChamberWorld.Chambers.Count} stable chamber identities; {authoredChamberWorld.Chambers.Count(chamber => chamber.HasChamberSpecificProvenance)} chamber-specific provenance records");
Console.WriteLine($"Geology proof: {geology.Topology.Regions.Count} regions; {geology.Profiles.Count} profiles; {geology.Occurrences.Count} material occurrences");
Console.WriteLine($"Hydraulic proof: {hydraulicSnapshots.Length} ticks; final stored water: {hydraulicSnapshots[^1].Chambers.Sum(chamber => chamber.WaterVolumeCubicMeters):F3} m3; overflow: {hydraulicSnapshots[^1].CumulativeOverflowVolumeCubicMeters:F3} m3");
Console.WriteLine($"Wrote proof data to: {outputDirectory}");

// Replay the original Lantern Vault fixture through the host-neutral domain state.
// The JSON file is copied beside the executable by the project file; the grid projection is never used here.
var scenarioPath = Path.Combine(AppContext.BaseDirectory, "Scenarios", "lantern-vault.json");
using (var scenarioDocument = JsonDocument.Parse(await File.ReadAllTextAsync(scenarioPath)))
{
    var scenario = scenarioDocument.RootElement;
    var scenarioRegions = scenario.GetProperty("regions").EnumerateArray().Select(region =>
    {
        var origin = region.GetProperty("origin");
        var extent = region.GetProperty("extent");
        return new SpatialRegion(
            region.GetProperty("id").GetString()!,
            region.GetProperty("name").GetString()!,
            new SpatialPoint3(origin.GetProperty("x").GetDouble(), origin.GetProperty("y").GetDouble(), origin.GetProperty("z").GetDouble()),
            new SpatialExtent3(extent.GetProperty("width").GetDouble(), extent.GetProperty("height").GetDouble(), extent.GetProperty("depth").GetDouble()),
            region.GetProperty("floorElevation").GetDouble(),
            region.GetProperty("formationReason").GetString()!);
    }).ToArray();
    var scenarioFeatures = scenario.GetProperty("features").EnumerateArray().Select(feature =>
        new SpatialFeature(
            feature.GetProperty("id").GetString()!,
            feature.GetProperty("kind").GetString()!,
            feature.GetProperty("name").GetString()!,
            feature.GetProperty("regionId").ValueKind == JsonValueKind.Null ? null : feature.GetProperty("regionId").GetString(),
            feature.GetProperty("isOperational").GetBoolean(),
            feature.GetProperty("formationReason").GetString()!)).ToArray();
    var scenarioConnections = scenario.GetProperty("connections").EnumerateArray().Select(connection =>
        new SpatialConnection(
            connection.GetProperty("id").GetString()!,
            connection.GetProperty("fromRegionId").GetString()!,
            connection.GetProperty("toRegionId").GetString()!,
            connection.GetProperty("traversalMode").GetString()!,
            connection.TryGetProperty("requiredFeatureId", out var requiredFeature) ? requiredFeature.GetString() : null)).ToArray();
    var scenarioActors = scenario.GetProperty("actorReferences").EnumerateArray().Select(actor =>
        new DungeonScenarioActorReference(
            actor.GetProperty("id").GetString()!,
            actor.GetProperty("externalIdentity").GetString()!,
            actor.GetProperty("initialRegionId").GetString()!)).ToArray();
    var cacheElement = scenario.GetProperty("cache");
    var scenarioCaches = new[]
    {
        new DungeonScenarioCache(
            cacheElement.GetProperty("id").GetString()!,
            cacheElement.GetProperty("regionId").GetString()!,
            cacheElement.GetProperty("contentReference").GetString()!,
            cacheElement.GetProperty("placementReason").GetString()!)
    };

    // Evidence belongs to the Dungeon domain and is attached to stable spatial identities.
    // The pressure-slab record is intentionally withheld from observers until that feature is known.
    var scenarioEvidence = new[]
    {
        new SpatialEvidence(
            "evidence.entry-gallery-tool-marks", "region", "region.entry-gallery",
            SpatialEvidenceStatus.Observed,
            "Repeated tool scoring is visible along the lower limestone course.",
            "Lantern Vault survey fixture: direct architectural observation."),
        new SpatialEvidence(
            "evidence.silt-hall-waterline", "region", "region.silt-hall",
            SpatialEvidenceStatus.Established,
            "The lower wall carries a continuous mineral tide mark.",
            "Lantern Vault survey fixture: authored physical survey record."),
        new SpatialEvidence(
            "evidence.sealed-vault-cache-account", "region", "region.sealed-vault",
            SpatialEvidenceStatus.Inferred,
            "The survey ledger was probably stored before the lower route flooded.",
            "Lantern Vault fixture: placement history inferred from the cache location and waterline."),
        new SpatialEvidence(
            "evidence.pressure-slab-unexamined", "feature", "feature.pressure-slab",
            SpatialEvidenceStatus.Unknown,
            "The mechanism's origin and present condition have not been established.",
            "Lantern Vault fixture: explicitly unresolved until the feature is examined.")
    };
    var scenarioTopology = new SpatialTopology(
        scenarioRegions, scenarioFeatures, scenarioConnections, evidence: scenarioEvidence);
    var scenarioState = new DungeonScenarioState(
        scenarioTopology,
        scenarioActors,
        scenarioCaches);
    var replayCommands = scenario.GetProperty("replay").GetProperty("commandLog");
    foreach (var command in replayCommands.EnumerateArray())
    {
        var targetId = command.TryGetProperty("targetRegionId", out var targetRegion)
            ? targetRegion.GetString()!
            : command.GetProperty("targetId").GetString()!;
        scenarioState = scenarioState.Apply(new DungeonScenarioCommand(
            command.GetProperty("sequence").GetInt64(),
            command.GetProperty("actorReferenceId").GetString()!,
            Enum.Parse<DungeonScenarioCommandKind>(command.GetProperty("command").GetString()!, true),
            targetId));
    }

    var stateDigest = scenarioState.ComputeStateDigest();
    var expectedDigest = scenario.GetProperty("replay").GetProperty("expectedStateDigest").GetString()!;
    if (!expectedDigest.StartsWith("PENDING", StringComparison.Ordinal)
        && !string.Equals(expectedDigest, stateDigest, StringComparison.Ordinal))
        throw new InvalidOperationException($"Lantern Vault replay digest mismatch. Expected {expectedDigest}; actual {stateDigest}.");

    var objectiveDefinitions = scenario.GetProperty("objectives").EnumerateArray().Select(objective =>
        new DungeonScenarioObjectiveDefinition(
            objective.GetProperty("id").GetString()!,
            objective.GetProperty("description").GetString()!,
            objective.GetProperty("completionCondition").GetString()!)).ToArray();
    var outcomeDefinitions = scenario.GetProperty("outcomes").EnumerateArray().Select(outcome =>
        new DungeonScenarioOutcomeDefinition(
            outcome.GetProperty("id").GetString()!,
            Array.AsReadOnly(outcome.GetProperty("when").EnumerateArray().Select(condition => condition.GetString()!).ToArray()),
            outcome.GetProperty("result").GetString()!)).ToArray();
    var evaluation = DungeonScenarioEvaluator.Evaluate(scenarioState, objectiveDefinitions, outcomeDefinitions);

    var replayProof = new
    {
        scenarioId = scenario.GetProperty("id").GetString(),
        title = scenario.GetProperty("title").GetString(),
        commandCount = scenarioState.CommandLog.Count,
        actors = scenarioActors.Select(actor => new
        {
            actorReferenceId = actor.Id,
            regionId = scenarioState.GetActorRegion(actor.Id),
            knownRegions = scenarioRegions.Where(region => scenarioState.KnowsRegion(actor.Id, region.Id)).Select(region => region.Id).ToArray(),
            knownFeatures = scenarioFeatures.Where(feature => scenarioState.KnowsFeature(actor.Id, feature.Id)).Select(feature => feature.Id).ToArray()
        }).ToArray(),
        recoveredCacheIds = scenarioState.RecoveredCacheIds.Order(StringComparer.Ordinal).ToArray(),
        traversableConnections = scenarioConnections.Where(connection => scenarioState.Topology.CanTraverse(connection.Id)).Select(connection => connection.Id).ToArray(),
        objectives = evaluation.Objectives,
        allObjectivesComplete = evaluation.AllObjectivesComplete,
        selectedOutcome = evaluation.SelectedOutcome,
        stateDigest
    };
    await File.WriteAllTextAsync(Path.Combine(outputDirectory, "scenario-replay.json"),
        JsonSerializer.Serialize(replayProof, jsonOptions));

    // Export the real C# observer projections as a versioned host data contract.
    // Each projection is independently filtered by DungeonScenarioState.ProjectFor;
    // no browser-side filtering or reconstruction of hidden domain facts is required.
    var observerEvidenceProof = new
    {
        schemaVersion = "1.0",
        source = "TheSingularityWorkshop.FSM_Dungeon.DungeonScenarioState.ProjectFor",
        authority = "DungeonScenarioState + SpatialTopology",
        disclosurePolicy = "Only evidence whose subject identity is known to the requesting observer is included.",
        projections = scenarioActors.Select(actor =>
        {
            var projection = scenarioState.ProjectFor(actor.Id);
            return new
            {
                actorReferenceId = projection.ActorReferenceId,
                currentRegionId = projection.CurrentRegionId,
                knownRegions = projection.Regions.Select(region => region.Id).Order(StringComparer.Ordinal).ToArray(),
                knownFeatures = projection.Features.Select(feature => feature.Id).Order(StringComparer.Ordinal).ToArray(),
                connections = projection.Connections.Select(connection => connection.Id).Order(StringComparer.Ordinal).ToArray(),
                evidence = projection.Evidence.OrderBy(item => item.Id, StringComparer.Ordinal).Select(item => new
                {
                    item.Id,
                    item.SubjectKind,
                    item.SubjectId,
                    status = item.Status.ToString(),
                    item.Statement,
                    item.Provenance
                }).ToArray()
            };
        }).ToArray()
    };
    await File.WriteAllTextAsync(Path.Combine(outputDirectory, "observer-evidence.json"),
        JsonSerializer.Serialize(observerEvidenceProof, jsonOptions));
    Console.WriteLine($"Lantern Vault observer evidence: {observerEvidenceProof.projections.Length} filtered projections; hidden-subject evidence withheld by domain API.");
    Console.WriteLine($"Lantern Vault objectives: {evaluation.Objectives.Count(item => item.IsComplete)}/{evaluation.Objectives.Count} complete; outcome: {evaluation.SelectedOutcome?.Id ?? "none"}");
    Console.WriteLine($"Lantern Vault replay: {scenarioState.CommandLog.Count} commands; state digest: {stateDigest}");
}


static ulong StableRenderId(string value)
{
    const ulong offsetBasis = 14695981039346656037;
    const ulong prime = 1099511628211;
    var hash = offsetBasis;
    foreach (var item in System.Text.Encoding.UTF8.GetBytes(value))
    {
        hash ^= item;
        hash *= prime;
    }

    return hash == 0 ? 1UL : hash;
}
