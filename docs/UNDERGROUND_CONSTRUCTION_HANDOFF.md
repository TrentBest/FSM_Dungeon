# Underground construction handoff

**Status:** cross-domain implementation contract and coordinated work plan. This document does not claim that excavation, structural safety, or an integrated playable construction experience is already implemented.

## Purpose

The Workshop needs one underground world model that can be explored, excavated, built into, inhabited, defended, and reused by multiple original Experiences. FSM_Dungeon supplies the authoritative underground environment. ConstructorBots supplies construction execution. Physics supplies terrain, substrate, and validated physical calculations. SURPS supplies inhabitants and their behavior. Experiences owns each game's rules and progression. StoryBuilder coordinates narrative canon and continuity.

The first shared implementation target is a bounded underground site that can be inspected before construction begins, then changed through deterministic, provenance-bearing excavation and construction operations.

## Ownership and handoff

| Concern | Authority | Handoff |
|---|---|---|
| Exterior terrain, solid mountain volume, geological fields, calibrated physical calculations | Physics | Versioned substrate snapshot, stable coordinate frame, bounds, resolution, material/geology references, provenance |
| Natural voids, excavated voids, constructed volumes, chambers, passages, shafts, barriers, environmental topology, underground history | FSM_Dungeon | Stable spatial IDs, immutable topology/world snapshots, validated environment changes, causal records |
| Excavation work, equipment, construction crews, material costs, physical cargo, project approvals, work progression, facility realization, demolition work | ConstructorBots | Approved project intent and deterministic completion/realization evidence |
| Actor identity, roles, capabilities, needs, motivations, organizations, and behavior | SURPS | External actor references and authored population composition |
| Game-specific rules, map progression, recruitment, combat, victory, and balance | Each Experience | Experience-owned commands and state transitions |
| Canon, factions, chronology, scenes, authored claims, and continuity | StoryBuilder | Versioned narrative records and provenance |
| Observer-aware rendering and visualization | Renderer / Visualize | Read-only projections of authoritative state |

No repository should copy another domain's implementation or become its second authority. The first integration should use versioned data contracts and host-side adapters; do not add a direct package dependency until the source and versioning contracts are agreed.

## Required spatial distinctions

The world model must preserve at least these distinct states:

1. **Unexcavated substrate** — solid geology or authored schematic material; resource deposits remain finite and separately identified.
2. **Natural void** — a naturally formed cave, fissure, chamber, or passage.
3. **Excavated void** — space created by a completed excavation operation. It is empty usable volume, not an unmined resource deposit.
4. **Constructed volume** — a room, wall, gate, support, facility, or other built feature occupying part of an existing void.
5. **Removed construction** — the structure is gone and its occupied footprint returns to reusable excavated void. The original geological deposit does not respawn.
6. **Unavailable or unsafe space** — collapse, flooding, contamination, unsupported excavation, or other state must be represented explicitly; it must not be inferred from a decorative presentation.

Dungeon owns the spatial/environmental facts and their provenance. ConstructorBots owns whether a project has sufficient materials, equipment, approval, and work to complete. Physics owns physical safety calculations where validated models exist. A completed ConstructorBots project must not silently mutate Dungeon geometry without a validated host-side handoff.

## First vertical slice

Use one bounded, explicitly labeled underground site:

1. Inspect its substrate, natural voids, finite deposits, depth/layer identities, access, and known environmental conditions before building.
2. Submit an excavation proposal referencing an exact world snapshot, coordinate convention, target volume, and source material/deposit identities.
3. ConstructorBots validates the proposal against its own project, equipment, material, approval, and work contracts. No costs, resources, or geology are invented by Dungeon.
4. A completed project emits deterministic evidence identifying the exact excavated volume and recovered material quantities (if the selected excavation profile allows recovery).
5. A host adapter applies the validated result to a new Dungeon world snapshot, preserving the original snapshot and adding excavation provenance.
6. A construction project may occupy the resulting void. Demolition releases the occupied footprint as empty excavated space without recreating deposits or resources.
7. Replay the same seed, source snapshot, accepted commands, and project evidence to reproduce the same resulting state digest.

The first slice is deliberately not a geotechnical safety simulator. Support, collapse, ventilation, flooding, water control, utilities, and structural failure must be separate validated capabilities with explicit evidence and limits.

## Complementary Experience directions

### Underkingdom

The existing Underkingdom brief is the first management-oriented consumer: an original asymmetric underground-settlement experience about excavation, rooms, infrastructure, logistics, population needs, environmental consequences, territorial expansion, and defense. It may draw broad inspiration from classic underground management games, but must author its own identity, room catalogue, creatures, interface, economy, progression, scenarios, art, audio, and rules. No copied maps, wording, distinctive terminology, characters, assets, or trade dress.

### Warlords: complementary underworld realm

Warlords lives in the Experiences repository. Its existing first playable branch owns the original kingdom map, turns, recruitment, marches, seeded combat, victory, campaign state, and balance. The underworld should be a complementary realm/map authored by the Warlords owner, not a second rules engine in FSM_Dungeon.

The reusable contribution from Dungeon is a continuous underground spatial substrate with stable locations, strata/depth, passages, barriers, environmental conditions, finite resource/deposit facts, and provenance. ConstructorBots can later supply the excavation and logistics that make the underworld changeable. Warlords decides how the surface and underworld relate, how transitions work, which units are underworld-exclusive, their recruitment rules, and how they affect balance. Such units remain Warlords-owned game entities; SURPS may provide reusable actor ontology where appropriate.

### Other original underground Experiences

The same domain and construction machinery can support separate original experiences with different emphases: a lair/stronghold management game, a subterranean fortress and siege game, a mining-and-logistics frontier, or a tactical exploration adventure. These are separate authored Experiences, not modes hard-coded into FSM_Dungeon or ConstructorBots. Each should be independently scoped, tested, and presented.

## Coordination links

- [FSM_Dungeon fortress/substrate integration](https://github.com/TrentBest/FSM_Dungeon/issues/5)
- [ConstructorBots underground excavation and reusable voids](https://github.com/TrentBest/ConstructorBots/issues/15)
- [Warlords first playable strategy Experience](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/63)
- [StoryBuilder shared universe coordination](https://github.com/TrentBest/StoryBuilder/issues/21)

## Evidence labels

Pages and documentation must distinguish **implemented and tested**, **authored scenario**, **proposed contract**, and **future integration**. A schematic mountain is not a generated 3D solid; a proposed excavation is not completed construction; a visual cutaway is not structural validation; a StoryBuilder narrative claim is not engineering evidence.
