# Nested discovery, relationships, and hazards

## Teaching objective

The Delve should teach the Dungeon domain through consequences in the place itself. The player does not receive a detached lecture about topology, provenance, relationships, or hazards. They encounter a room, form a hypothesis, inspect it, and see how one fact relates to another.

The teaching loop is:

1. **Notice:** an environmental detail creates a question.
2. **Inspect:** the player discovers an object or feature.
3. **Question:** the player's internal narrator registers uncertainty.
4. **Inspect again:** a deeper layer exposes a relationship or hidden mechanism.
5. **Choose:** the player can trust the observation or ignore it.
6. **Resolve:** movement and world state produce a visible consequence.
7. **Understand:** the journal explains why the space, feature, or inhabitant exists.

## Current browser proof: the loose flagstone

The first-person Delve fixture now contains an authored nested-discovery demonstration near the entrance:

- First examination reveals a small cache beneath a loose flagstone.
- The narrator thinks: "Something doesn't sit right with me..."
- A second examination reveals a pressure plate, buried catch, and spring-loaded dart channel.
- The second examination avoids the trap.
- If the player ignores the warning and moves into the armed trigger zone, the trap resolves, causes one minor point of fixture damage, and moves the player clear.
- Restart resets this authored teaching fixture deterministically.

The state sequence is:

| State | Meaning | Player-facing result |
| --- | --- | --- |
| 0 | Undiscovered | Loose flagstone is visible |
| 1 | Cache exposed; trap armed | Treasure appears; narrator expresses unease |
| 2 | Nested mechanism understood | Pressure plate and trigger relationship are revealed; trap avoided |
| 3 | Trap sprung | Minor fixture damage and explicit explanation of the causal chain |

The browser interaction is still host-side fixture state and is not yet wired to the domain mechanism ledger. A new C#-generated `mechanism-proof.json` now exercises the same authored feature identity (`loose-flagstone`), region (`threshold-chamber`), trigger (`flagstone-pressure-plate`), one-shot mechanism, external actor reference, and ordered hazard/consequence requests through `DungeonMechanismState`. Both Build and Pages gates validate the proof's stable references, activation count, event order, actor cause, and SHA-256 digest. This is domain-backed evidence for the mechanism definition and event ledger, but it is not yet a live runtime connection from browser inspection/movement into that ledger. The mechanism deliberately requests effects rather than applying actor injury or Physics consequences. The browser's two-point health value remains a teaching consequence, not a SURPS character state.

## Domain relationship contract

`SpatialTopology` now accepts an optional collection of `SpatialRelationship` records. Each relationship has a stable identity, an open relationship kind, typed subject/object references (`region` or `feature`), and provenance. Construction rejects duplicate relationship IDs, unknown endpoints, invalid kinds, and self-links. The `contains` relationship is additionally validated as an acyclic hierarchy. Relationship records survive immutable feature-state snapshots, and the mechanism-state digest now includes them, so a change in nesting or semantic links changes deterministic world identity.

Semantic relationships and physical placement are now separate, explicit contracts. `SpatialFeature` may carry an optional `SpatialPlacement3` axis-aligned world-space envelope. A placement must have finite coordinates and positive size; when its feature is anchored to a region, `SpatialTopology` rejects an envelope that extends outside that region's 3D bounds. Region maximum coordinates are also checked for numeric overflow. Features without placement remain valid for abstract, unlocated, or not-yet-surveyed world facts.

This is a coarse geometric containment proof only. It does not prove mesh intersection, collision shape, walkable surface, route clearance, physical support, line of sight, or visual occlusion. A `conceals` relationship remains semantic evidence until the host supplies geometry/material visibility tests. The browser trap is still not driven by these C# relationships or by `DungeonMechanismState` at runtime.

The loose-flagstone example remains deliberately small. It establishes a pattern for richer relationships:

- **Containment:** a cache is concealed by a flagstone; a mechanism occupies a recess; a room belongs to a larger region.
- **Adjacency and connection:** passages connect regions; a secret door changes which connection is traversable.
- **Causation:** pressure on a plate activates a catch; the catch releases a mechanism; the mechanism changes hazard state.
- **Dependency:** a counterweight holds a gate; removing it changes the gate's state.
- **Provenance:** tool marks, sediment, waterlines, repairs, and disturbed dust explain how a place reached its current state.
- **Ecology and occupation:** an inhabitant occupies a chamber because its resources, shelter, routes, nesting conditions, or territory make the location useful.

Relationships must use stable identities and explicit state transitions. A hidden door should not merely appear because the player has found a secret-door-shaped texture; its discovery should reveal a real connection or traversal-state change. A trap should not be an unrelated damage script; its trigger, mechanism, target, and consequence should be inspectable facts.

## Monster and inhabitant encounters

The Stonebound Watcher currently visible in the Delve is an authored presentation fixture. It has no live behavior, combat, motivation, or SURPS identity lifecycle. It must not be described as a simulated monster.

A future encounter should explain the creature's presence through domain evidence and SURPS-owned identity/behavior. Examples of questions the experience should answer through play:

- What resource, shelter, route, nesting site, or territory makes this chamber useful?
- What traces show that the creature has been here?
- Is it hunting, guarding, nesting, feeding, fleeing, or simply passing through?
- What relationship does it have to the chamber, nearby resources, and other inhabitants?
- What does the creature know, and what can the player actually observe?

The Dungeon owns the environmental place, features, and resource context. SURPS owns creature identity, capabilities, motivations, relationships, and behavior. The Descent host owns encounter pacing and player choices. StoryBuilder owns canon and continuity.

## Room purpose and generation explanation

Every generated room should carry enough provenance and purpose data for the experience to answer "why is this room here?" Examples include natural formation, water erosion, structural support, resource access, habitation, burial, storage, defense, maintenance, or later reuse. Those purposes are not a closed enum and must not be invented by the narrator when the generated record does not support them.

The browser fixture currently contains authored teaching rooms and explanatory prose. It does not yet derive its map, trap, or creature placement from the generated C# topology. Stable semantic relationships and optional feature placement envelopes are now representable and validated in the domain; relationship-aware generation, detailed feature meshes, and projection into the browser host remain future steps.

## Presentation and rendering boundary

The arrival now depicts a moonless night with stars, a faint moon glow, drifting fireflies, and user-gesture-started wind/insect ambience. The Delve's internal narrator begins with "This is truly a dark place to which I have come..." and "Something doesn't sit right with me..."

The Delve canvas remains a 2.5D grid ray-caster with an authored map. It is not a true 3D Renderer → Visualize first-person viewport, and the trap fixture does not change that. The documented migration gates remain in Renderer and Visualize integration: supported adapter composition, feature geometry, resource catalog registration, Visualize backend submission, and host migration. Do not claim GPU rendering, live SURPS simulation, generated feature placement, or physically calibrated hazards until those proofs exist.

## Acceptance evidence

The Pages browser suite exercises:

- moonless arrival and visible firefly pixels;
- root-to-arrival routing and the explicit decision to enter or remain outside;
- first-person Delve navigation and the Stonebound Watcher provenance record;
- first examination of the cache;
- second examination of the nested pressure-plate mechanism;
- the ignored-warning path and its visible trap consequence;
- absence of uncaught browser errors.

A passing browser test validates this authored experience fixture only. It does not establish canon approval, production 3D rendering, or a new Pages deployment.


## Relationship-aware deterministic scenario state

The scenario executor's canonical digest includes the ordered `SpatialRelationship` collection as well as regions, features, connections, observer-scoped knowledge, recovered caches, and command history. The mechanism ledger independently includes the same relationship graph. This closes a previous identity gap where semantic nesting could change without changing the scenario replay digest. The two aggregates are still separate; a single unified world/mechanism event journal has not been implemented.


## Observer-scoped discovery and secret doors

`SpatialDiscoveryRule` makes layered discovery a domain fact. A rule names a trigger feature, an observation kind (for example `inspect`), one or more revealed feature identities, and provenance. The topology validates every reference and rejects cycles in the reveal graph. The rule does not make the revealed feature exist; it controls when an observer gains knowledge of that already-authoritative feature.

The scenario executor now applies those rules per actor. Inspecting a clue can reveal a secret door to one party member without revealing it to another observer. A hidden feature cannot be inspected or interacted with by an observer who has not discovered it. Interacting with the revealed door can then change its operational state and enable its required spatial connection. Tests cover the undiscovered, discovered, and opened states, as well as observer isolation and reveal-cycle rejection.

The C# Descent proof also declares the requested two-layer flagstone sequence: inspecting the loose flagstone reveals the treasure cache; inspecting the cache reveals the pressure plate. This is a domain proof of stable identities and discovery rules. The browser encounter remains a separate authored fixture until it consumes these rules at runtime. Perceptual evidence, line of sight, lighting, and actual visual concealment remain host/rendering responsibilities.
