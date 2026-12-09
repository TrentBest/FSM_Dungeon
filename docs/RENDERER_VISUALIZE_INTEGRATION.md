# Renderer and Visualize integration

## Ownership

The Descent must consume the Workshop rendering stack. It must not grow into a second renderer.

| Layer | Owns | Must not own |
| --- | --- | --- |
| FSM_Dungeon | Stable region, feature, connection, material-context, provenance, and environmental-state identities | Camera, draw calls, render scheduling, GPU resources, browser presentation |
| Renderer | Observer-relative representation decisions, Event Horizon selection, render-frame command ordering, computational detail | Dungeon truth, story pacing, browser input, device-specific drawing |
| Visualize | Visualizer frame/resource contracts, scene manifestation, backend execution | Dungeon simulation or experience progression |
| Descent host | First-person input, camera/observer context, audio, discovery, narrative, journal, resource mapping | A parallel rendering policy or authoritative world model |

The core Dungeon assembly remains engine-independent. Composition belongs in a host/integration project.

## Existing public contracts

The Workshop already has a source-level integration proof:

- [Renderer](https://github.com/TrentBest/TheSingularityWorkshop.Renderer) provides RenderView, RenderFrame, RenderDrawCommand, RendererComputationContext, RendererComputationMachine, EventHorizon, and ObserverDistance.
- [Visualize](https://github.com/TrentBest/TheSingularityWorkshop.Visualize) provides Visualizer, VisualizerResourceCatalog, VisualizerGeometry, VisualizerMaterial, VisualizerFrame, and backend contracts.
- [RendererFrameAdapter](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/integrations/RendererAdapter) is the integration boundary. It maps Renderer commands and representation choices into Visualize frames while preserving entity identity and command ordering.
- [Renderer → Visualize → GUI.SVG proof](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/integrations/RendererAdapter/Proof) demonstrates the contracts together.
- [EnvironmentSceneProof](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/samples/EnvironmentSceneProof) demonstrates stable scene/entity identity, revisions, deterministic SVG output, and changed output after a scene mutation.

The adapter intentionally lives outside both core packages. Renderer does not depend on Visualize, and Visualize does not require a specific Renderer version. **Downstream reuse is not yet a clean package dependency:** `integrations/RendererAdapter/TheSingularityWorkshop.Renderer.VisualizeAdapter.csproj` is currently `IsPackable=false`; it resolves Renderer from a sibling/source checkout when available and otherwise uses Renderer package `0.1.0-alpha.2`. Therefore FSM_Dungeon must not claim that it can simply consume a published adapter package. A supported reusable composition route is being tracked in [Visualize issue #53](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/53).

## Dungeon composition target

The first Dungeon integration fixture is now generated as `docs/data/render-scene.json` by `samples/Dungeon.Proof`. It is derived from the same `SpatialTopology` instance that produces the Great Fissure spatial proof, not from the Descent HTML map. It preserves region, feature, and connection IDs; includes region origin/extent/center and provenance; records feature operational state; and records intact/collapsed traversal variants. Features explicitly carry `geometryStatus: not-authored` because the domain currently has no feature placement geometry. The JSON is renderer-neutral source data, **not** a `RenderFrame`, Visualize frame, or completed renderer integration.

The downstream scene composition target is:

1. Preserve each SpatialRegion.Id, SpatialFeature.Id, and SpatialConnection.Id as semantic identity.
2. Derive simple world-space geometry from each region's Origin and Extent; derive separate geometry for features such as the Great Fissure, bridge, ladder, and waterline.
3. Supply the observer position and view/projection matrices as a RenderView. **Done in the proof using a fixed deterministic observer and identity matrices.**
4. Use Renderer Event Horizon policy to select a representation. **Done:** every region's selected target passes through a `RendererComputationContext` and `RendererComputationMachine.Advance()` before command emission. The active FSM state is checked against the policy target at both observer positions.
5. Emit RenderDrawCommand values with stable RenderEntityId values and separate geometry/material resource IDs. **Done for region-envelope geometry at both observer positions.**
6. Adapt the complete RenderFrame with RendererFrameAdapter.
7. Submit the resulting VisualizerFrame and resource catalog to a supported Visualize backend.

The experience host owns camera motion and input. Moving the observer changes the frame and may change representation detail; it must not change the Dungeon's region or feature identities.

The current Delve host uses a y-down grid convention: +X is east, +Y is south, and heading zero faces east. Positive heading rotates clockwise; left decreases the angle and right increases it. Forward motion follows (cos heading, sin heading). This convention is now visible in the cardinal heading readout and covered by browser assertions. It is a host convention for this fixture, not a replacement for the domain's world-space coordinate contract.

## What is and is not connected today

**Connected in the Workshop:** Renderer → RendererFrameAdapter → Visualize → GUI.SVG has an executable integration proof. Visualize also has a deterministic environment-scene proof.

**Partially connected in FSM_Dungeon:** the deterministic C# proof now creates a real Renderer `RenderFrame` at each of two observer positions, with one draw command per region, and emits each frame's command/resource manifest. It runs the same regions through FSM-backed representation selection from near and remote observer positions. The generated `observer-transitions.json` asserts that representation changes while stable region entity IDs remain unchanged and records the actual command list from each frame. The current Pages first-person prototype (`docs/delve.html`) still owns a JavaScript 2.5D grid ray-caster, per-column depth buffer, station drawing, and Cathedral overlay. Its ray traversal now uses exact grid-boundary stepping (DDA) rather than fixed-distance sampling; wall block seams are anchored to wall-hit coordinates; the floor uses perspective-correct, world-anchored tile sampling with distance fog; and the host exposes an explicit cardinal heading. This improves the fixture's wall intersection, floor depth cues, and camera feedback, but it is not a full 3D renderer: the authored 2D map remains the navigation authority for this browser fixture, wall height is a projection convention, and ceiling detail remains presentation. It does not yet submit a Visualize frame, and the browser viewport is not consuming the C# frame. The HTML map is an authored teaching layout, not a projection generated from the C# SpatialTopology.

**Backend boundary:** GUI.SVG is a CPU-side SVG manifestation path. It is useful for deterministic frame inspection and Pages evidence, but it is not a live GPU/WebGPU first-person viewport. A browser/WebGPU host is a separate backend milestone and must use Visualize's supported contracts rather than copy its GPU work into Dungeon.

## Migration gates

- [ ] Establish the supported downstream adapter composition route (tracked in [Visualize issue #53](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/53)).
- [x] Generate a deterministic renderer-neutral scene fixture from real SpatialTopology data with stable semantic IDs (`docs/data/render-scene.json`).
- [x] Map region-envelope meshes into a real Renderer `RenderFrame` with stable `RenderEntityId` and separate resource IDs (`docs/data/render-frame.json`).
- [x] Drive each region's representation target through RendererComputationMachine / FSM_API and verify the selected state before command emission.
- [x] Create a Renderer `RenderFrame` at each observer position and verify transitions/stable identity (`docs/data/observer-transitions.json`); Build and Pages validate that each frame has one command per region and that identities remain stable while representation changes.
- [ ] Register geometry/material payloads in a Visualize resource catalog through the supported adapter. Dungeon now supplies coarse placement envelopes for the Great Fissure and West Shaft Ladder; feature meshes, collision surfaces, material payloads, and adapter resource registration remain unauthored.
- [x] Exercise Renderer observer policy and FSM-backed representation selection at both observer positions; verify the active FSM state before command emission.
- [ ] Adapt each resulting frame through the existing RendererFrameAdapter once the supported downstream composition route is available.
- [ ] Register resources, submit the adapted frame, and render through an existing Visualize backend with deterministic output.
- [ ] Move the Descent host to consume the shared scene/frame contract; keep its camera, controls, story, and journal.
- [ ] Replace the standalone ray-caster only after the replacement viewport is proven and usable.
- [ ] Add a real-time browser/GPU backend only when Visualize exposes and validates the required host contract.

No stage may claim production lighting, depth testing, calibrated physical geometry, GPU execution, or live GPU timing without corresponding evidence.