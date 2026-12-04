# The Descent — first-person party crawler

**Status:** game direction and implementation contract. This document is not a claim that the crawler is already playable.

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

## First playable expedition

The first release target is one compact, authored expedition—not a procedurally enormous dungeon.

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

The current browser map is an authored presentation fixture; it is not authoritative generated Dungeon geometry. The existing Lantern Vault scenario is a deterministic domain proof, not yet a complete playable adventure. Bridge these deliberately: the host should project verified Dungeon facts into its grid rather than quietly treating a decorative canvas map as domain truth.

## Implementation gates

1. Grid navigation and feature interaction are deterministic and unit-tested.
2. Party panel and encounter loop work end-to-end with explicit fixture actor provenance.
3. A player can finish the first expedition, including both victory and defeat paths.
4. Browser-level tests exercise actual controls and state transitions; JavaScript syntax validation alone is insufficient.
5. Pages build and publish through the existing CiAi/Actions path. No manual deployment.
6. SURPS composition and Renderer → Visualize presentation are added only after their real public contracts and source/package routes are verified.

## Definition of playable

A first-time visitor can start, move, turn, inspect, interact, survive or lose the encounter, obtain or fail to obtain the objective, and reach an explicit ending without developer instructions. Every command is discoverable, every accepted action changes visible state, and rejected actions explain why nothing changed.
