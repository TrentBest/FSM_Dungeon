# The Descent — first-person party crawler

**Status:** first playable vertical slice implemented and exercised by deterministic unit, host, and Chromium browser tests. The current build is a bounded authored expedition with fixture actors and a CPU canvas ray-caster—not yet SURPS character composition, generated-topology projection, durable campaign persistence, or Renderer → Visualize presentation.

## Pages arrival — The Threshold

The public Pages journey now begins before the crawler itself. [The Threshold](../approach.html) is a first-person arrival scene: the visitor follows a renewed signal and a survey mark into a remote mountain pass, sees the entrance before entering, and is free to approach, look around, remain outside, or leave. A short camera-led approach establishes the place before direct movement is handed to the visitor. Keyboard and touch controls support walking/turning; pointer lock provides mouse look where available.

The arrival now uses a moonless-night palette, star field, faint moon glow, and drifting fireflies. Choosing Begin starts a restrained generated wind-and-insect ambience after the user's gesture. The first-person Delve's opening internal monologue now begins, “This is truly a dark place to which I have come...” and “Something doesn't sit right with me...” A new authored loose-flagstone fixture demonstrates nested discovery: the first examination exposes a cache, a second reveals the pressure plate and linked mechanism, and ignoring the warning allows the trap to cause a minor teaching-fixture injury. The C# proof generator now emits a matching `mechanism-proof.json` through the real `DungeonMechanismState` API, and both Build and Pages validate its feature/region/trigger references and ordered effect events. The browser still does not consume that ledger at runtime; its injury remains a host-side teaching consequence, not a SURPS character state or Physics-calibrated hazard. See [Nested discovery, relationships, and hazards](../NESTED_DISCOVERY_AND_HAZARDS.md) for the state sequence and boundaries.

The arrival is an authored presentation prototype. Its mountain silhouette, pass, ruins, weather, gate, and torchlight are procedural canvas geometry—not a Physics-authored terrain volume, not generated FSM_Dungeon topology, and not yet Renderer → Visualize output. The family survey mark and signal are a proposed story premise for StoryBuilder review, not established canon. The formal narrative handoff is tracked in [StoryBuilder #41](https://github.com/TrentBest/StoryBuilder/issues/41); its canon status remains pending that review. The Lantern Vault's newly authored waterworks, isolation crossing, maintenance-cache, and guardian history is separately awaiting continuity review in [StoryBuilder #42](https://github.com/TrentBest/StoryBuilder/issues/42); it is scenario explanation, not campaign canon. Crossing the threshold continues to the existing Delve first-person exploration prototype; it does not imply that the complete crawler campaign is finished.

The design requirement is that the visitor experiences a place and a reason for arriving before seeing repository navigation or technical explanation. Keep the visitor's choice explicit. Do not claim physically calibrated terrain, live SURPS inhabitants, generated mountain geometry, or full 3D rendering until those integrations are implemented and verified.

## The game we are building

The Descent is the first browser-hosted adventure built on FSM_Dungeon: an original, first-person, party-based dungeon crawler. Its interaction language is the classic grid crawler: deliberate movement through connected passages, quarter-turn orientation, visible party condition, dangerous encounters, tactical choices, discoveries, and a destination worth reaching.

The inspiration is the broad genre—not a recreation of any particular title. All maps, room arrangements, encounter rules, creatures, party members, prose, interface, sound, and art must be original. Do not reproduce protected wording, distinctive rules, maps, character or monster designs, audiovisual assets, or trade dress from The Bard's Tale or another game.

## Player loop

1. **Prepare:** begin an expedition with a small party. The party is visible at all times; health, resources, and conditions are legible.
2. **Explore:** advance one tile at a time, turn in 90-degree increments, inspect the view, and discover the topology. Blocked movement, closed doors, hazards, and usable features give explicit feedback.
3. **Encounter:** a threat interrupts exploration. The player chooses tactical commands for party members; the opposition resolves deterministic actions and communicates their consequences.
4. **Recover:** find and use original items, keys, clues, and resources. The world records consequential changes.
5. **Complete:** satisfy an objective and reach an explicit outcome. A defeat is also a valid, understandable ending—not a broken page.
6. **Replay:** restart from a deterministic fixture so the same initial world and command sequence produce the same result.

## Implemented first expedition

The current Lantern Vault build is one compact, authored expedition—not a procedurally enormous dungeon. The game loop, party fixture, encounter, environmental interactions, objective, victory/defeat outcomes, and deterministic restart are implemented and tested. The following describes the shipped vertical slice and its explicit boundaries.

- One entry hall, a small set of connected corridors and chambers, one locked crossing, one environmental hazard, one recoverable objective item, and one exit.
- Four party positions in the interface. Until a real SURPS adapter is connected, deterministic host fixtures may stand in for characters, clearly labelled as fixtures.
- One original hostile encounter with attack, defend, item, and retreat choices where each action is valid. The encounter has explicit victory and defeat states.
- One persistent-in-session expedition state with a visible restart. Do not silently imply cross-device or durable campaign persistence.
- A short tutorial that teaches movement, turning, inspection, interaction, and combat through play.

## Interaction contract

- Forward/back: move exactly one grid cell in the facing direction.
- Turn left/right: rotate exactly 90 degrees without changing position.
- Strafe is not part of the initial ruleset.
- A blocked step never changes position. A closed door or unavailable crossing reports what is preventing travel.
- Examine and interact are distinct actions.
- Keyboard, mouse, and touch controls expose the same command set. No essential action may depend on pointer lock.
- The current canvas raycaster may remain as a temporary presentation backend while the rules and game loop become playable. It must not be described as Renderer → Visualize or GPU output.

## Ownership and reuse

| Concern | Owner |
| --- | --- |
| Underground regions, topology, traversability, features, provenance, environmental state | FSM_Dungeon |
| Character identity, creation, schema, capabilities, serialization, needs, and behavior | SURPS |
| Physical calculations and material consequences | Physics |
| Campaign canon and authored narrative continuity | StoryBuilder |
| Grid projection, turn order, tactical encounter rules, objectives, journal, and player commands | The Descent experience host |
| Observer-aware representation and render work | Renderer |
| Scene manifestation and backend execution | Visualize |
| Input and browser-session persistence | Pages host |

Reuse the existing SpatialTopology, DungeonScenarioState, DungeonScenarioEvaluator, Lantern Vault scenario fixture, and deterministic proof patterns. Do not create a second authoritative topology or duplicate the SURPS character lifecycle. Keep experience-specific turn sequencing and combat outside the Dungeon domain.

The current browser map and its causal dossier are authored presentation fixtures; the dossier is a declared scenario explanation, not an inference engine or authoritative generated Dungeon geometry. The existing Lantern Vault scenario is a deterministic domain proof, not yet a complete playable adventure. Bridge these deliberately: the host should project verified Dungeon facts into its grid rather than quietly treating a decorative canvas map as domain truth.


## Observer-scoped domain projection

The host-neutral scenario aggregate now exposes `ProjectFor(actorReferenceId)`, which returns an immutable `DungeonScenarioProjection` built from that observer's recorded knowledge. It includes only known regions and discovered features. Connections are omitted until both endpoint regions are known and any required crossing feature is also known; semantic relationships are omitted until both endpoint identities are known. This prevents a host from accidentally leaking the existence or identity of a concealed door, remote room, or relationship simply by serializing the full authoritative topology.

The projection is a read model, not a second world state: `DungeonScenarioState` and `SpatialTopology` remain authoritative. It does not perform line-of-sight, illumination, sensory-range, or narrative-interpretation calculations; the host still decides which observation command is justified by what the player can perceive. The projection also does not claim to be a Renderer observer frame or SURPS character state. Tests cover independent party/sentinel knowledge, movement-discovered regions, clue-revealed features, relationship endpoint filtering, and unknown observers.

Spatial claims are now represented separately by `SpatialEvidence`, which attaches a sourced statement to a region, feature, or spatial connection and classifies it as `Established`, `Observed`, `Inferred`, `Disputed`, or `Unknown`. These labels are epistemic categories, not numeric confidence and not a mechanism for changing authoritative geometry. The observer projection includes evidence only when its subject identity is already known; an undiscovered feature's evidence cannot disclose it early. Evidence is validated against topology identities and included in deterministic state digests. This is a domain evidence ledger, not yet a full provenance graph, temporal claim history, or natural-language inference engine.

The console proof now exports `observer-evidence.json` directly from `DungeonScenarioState.ProjectFor`. It is a versioned host data contract containing independently filtered region, feature, connection, and evidence identities for each scenario actor. The Lantern Vault proof gives the party and Sentinel different exploration histories, and CI asserts that the Sentinel receives only evidence for its initially known sealed-vault region; evidence attached to the entry gallery or an undiscovered pressure-slab feature is withheld. The file is generated from the C# domain on both Build and Pages, rather than reconstructed by JavaScript. This proves the observer-disclosure contract at the serialization boundary. The new [Evidence Chamber](../observer-evidence.html) consumes this generated artifact directly and lets visitors switch between the party and Sentinel projections; its Chromium acceptance test verifies that the Sentinel cannot see the party's entry-gallery evidence or the undiscovered pressure-slab claim. The first-person crawler remains a separate authored host fixture and does not yet replace its map/dossier with this projection.

## Verified implementation and remaining gates

- [x] One-cell forward/back movement, quarter-turn orientation, blocked movement, inspection, and adjacent feature interaction.
- [x] Four explicitly labelled deterministic host fixture actors with health and resource display.
- [x] Original Vault Sentinel encounter with attack, defend, tonic, retreat, deterministic damage, and explicit victory/defeat outcomes.
- [x] Sealed crossing, recoverable brass key, pressure-plate hazard, tonic cache, objective prerequisites, and explicit expedition ending.
- [x] Deterministic restart and a complete browser-playable victory route.
- [x] A location-aware causal dossier explains why each Lantern Vault space exists, cites visible architectural evidence, and explains why the Vault Sentinel is stationed at the guarded crossing.
- [x] The dossier keeps scenario-authored history, encounter-fixture provenance, and live SURPS ontology distinct; it does not present fixture lore as generated inference or simulated population data.
- [x] Unit tests for movement bounds, collision, orientation, encounter transitions, party damage/healing, defeat, and objective completion.
- [x] Host tests and Chromium browser tests for real controls, visible encounter projection, full expedition completion, restart, and screen-relative turn direction.
- [ ] Project the authored host layout from authoritative Dungeon topology rather than maintaining a separate map fixture.
- [ ] Integrate SURPS actor creation/serialization through its verified public contract; fixture actors remain in use until then.
- [ ] Replace the temporary CPU canvas ray-caster only after the supported Renderer → Visualize adapter route and usable viewport are proven.
- [ ] Add durable campaign persistence only through an explicit host boundary; current restart is deterministic and browser-session state is not presented as durable.
- [ ] Keep Pages build validation and CiAi-managed publication as separate gates. A successful artifact build does not mean a deployment occurred.

## Definition of playable

A first-time visitor can start, move, turn, inspect, interact, survive or lose the encounter, obtain or fail to obtain the objective, and reach an explicit ending without developer instructions. Every command is discoverable, every accepted action changes visible state, and rejected actions explain why nothing changed.
