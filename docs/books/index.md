# FSM_Dungeon Fantasy Library

**Status:** first authored library foundation. These are original, system-neutral fantasy sourcebooks and story seeds. They are not a reproduction of any existing tabletop game's protected setting, text, characters, or rules.

FSM_Dungeon is the Workshop home for fantasy-world content that benefits from a shared place-and-environment perspective: peoples and their homelands, bestiaries, lairs, ruins, underground civilizations, wilderness sites, dungeons, and the histories that connect them.

The library is designed to compose with SURPS and StoryBuilder rather than duplicate either.

## SURPS living rulebook and behavior-adapter standard

This repository is adopting the shared SURPS [Living Rulebook and Experience Standard](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/living-rulebook-standard.md) and [Behavior Model and Adapters](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/behavior-and-adapters.md). FSM_Dungeon owns underground topology, environment, traversal, and hazards. SURPS supplies shared roleplaying composition; it does not replace Dungeon's environment model.

The standard is the target for new work; full conformance remains in progress until the linked issue is accepted. It requires a big-picture-first guide, concise Player path, deep Game Master/Workshop path, living pictures for major concepts, worked demonstrations for mechanics, and honest status labels. The tabletop adapter is derived from underlying behavior during workshop calibration; the digital adapter uses compiled behavior with live state. Neither is a separate source of truth. Adoption work: [repository issue](https://github.com/TrentBest/FSM_Dungeon/issues/8).

## SURPS participation

**Repository status:** integrated, not enrolled. The local declaration is [`.surps/participation.json`](../../.surps/participation.json). FSM_Dungeon contributes underground-environment knowledge to SURPS-owned [Dungeons and Underground](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/books/dungeons-and-underground.md) and [Dwarven Strongholds](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/books/dwarven-mountain-fortress.md); it does not own SURPS ontology, inhabitant behavior, or campaign continuity. FSM_Dungeon now declares six Dungeon-owned sourcebooks in the central SURPS registry, each with a stable ID, canonical `.book.json` descriptor, and distinct cover. All six ownership claims remain pending independent SURPS review; none is accepted yet, and the repository remains integrated-not-enrolled. Canonical identity and enrollment follow the [SURPS repository participation standard](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/repository-participation.md) and [central rulebook map](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem/blob/development/docs/rulebook-backlog/index.md).

## How the library composes

| Layer | What it contributes | Owner |
|---|---|---|
| Sourcebook knowledge | Peoples, creatures, places, cultures, histories, ecology, hazards, adventure locations | Domain sourcebook repository; this library for Dungeon/fantasy content |
| Roleplaying ontology and rules | Entity identity, capabilities, needs, behavior, relationships, action semantics, resolution | [SURPS](https://github.com/TrentBest/TheSingularityWorkshop.SingularityUniversalRoleplayingSystem) |
| Environment and spatial truth | Caves, lairs, ruins, topology, terrain handoffs, environmental conditions, spatial presence | FSM_Dungeon and its owning providers |
| Campaign authorship and continuity | Campaigns, adventures, quests, scenes, choices, events, canon, timelines, observer knowledge, published manuscripts | [StoryBuilder](https://github.com/TrentBest/StoryBuilder) |
| Warfare doctrine | Threat models, organized force, fortifications, siege, logistics, recovery | [raWWar](https://github.com/TrentBest/raWWar) |
| Civic life and settlement geography | Residents, visitors, markets, schedules, civic institutions, place relationships | [Singularity City](https://github.com/TrentBest/TheSingularityWorkshop.SingularityCity) |

A sourcebook is reusable knowledge, not a campaign. A campaign pins the sourcebook editions it uses and records campaign-specific changes separately. StoryBuilder's campaign model explicitly distinguishes sourcebooks, campaigns, adventures, quests, sessions, scenes, encounters, and durable events.

## LOD and disclosure

- **LOD 0 — Existence:** a people, creature, place, or phenomenon may be known to exist without its full definition being available.
- **LOD 1 — General knowledge:** broad traits, variation, ecology, culture, and common encounters.
- **LOD 2 — Domain detail:** specialized societies, habitats, lairs, institutions, regional histories, and actionable environmental detail.
- **LOD 3+ — Named instances:** a particular kingdom, forest, ruin, lair, city, lineage, or campaign-specific location with stable identity and persistent history.

Higher LOD adds detail; it does not retroactively make every lower-LOD observer omniscient. Rumor, public knowledge, scholarly account, direct observation, and GM-only truth remain distinguishable.

## Books

### Foundations
- [Fantasy Foundations](fantasy-foundations.md) — a system-neutral framework for building coherent fantasy worlds, their peoples, environments, magic, histories, and conflicts. [Descriptor](fantasy-foundations.book.json) · [Original cover](../assets/sourcebooks/fantasy-foundations-cover.svg).

### Peoples
- [Elves: Peoples of the Long Memory](elves.md) — an original people sourcebook covering variation, communities, history, relationships, and a campaign-ready storyline seed. [Descriptor](elves.book.json) · [Original cover](../assets/sourcebooks/elves-cover.svg).

### Bestiary
- [The Living Bestiary](bestiary.md) — an ecological and narrative framework for creatures, populations, habitats, lairs, signs, encounters, and coexistence. [Descriptor](living-bestiary.book.json) · [Original cover](../assets/sourcebooks/living-bestiary-cover.svg).
- [Dragons and Wyrms: Ecology of the Elder Sky](dragons-and-wyrms.md) — draconic lineages, habitats, life histories, intelligence, hoards, and relationships without assuming one universal dragon. [Descriptor](dragons-and-wyrms.book.json) · [Original cover](../assets/sourcebooks/dragons-and-wyrms-cover.svg).

### Places and history
- [Ruins and Lost Places](ruins-and-lost-places.md) — a causal framework for abandoned, repurposed, buried, and partially active sites. [Descriptor](ruins-and-lost-places.book.json) · [Original cover](../assets/sourcebooks/ruins-and-lost-places-cover.svg).
- [Underground Environments: Formation, Space, and Consequence](underground-environments.md) — the LOD 2 domain sourcebook for subterranean origin, 3D topology, substrate handoff, provenance, environmental state, hazards, and resources. Includes a concise Player path, deep Game Master/Workshop path, explicit adapter status, and a worked Great Fissure example. [Canonical machine-readable descriptor](underground-environments.book.json) · [Original cover](../assets/sourcebooks/underground-environments-cover.svg) · [LOD 2 badge](../assets/sourcebooks/lod-2-domain-detail.svg) · [System ownership map](../assets/underground-environment-system-map.svg).

### Story seeds
- [The Broken Star](../stories/the-broken-star.md) — an original, system-neutral fantasy campaign seed designed to be expanded in StoryBuilder.
- [The Pass That Went Quiet](../stories/the-pass-that-went-quiet.md) — a playable opening adventure packet with branching scenes, quests, clues, and optional modules.

## Machine-readable sourcebook catalogue

The same catalogue keeps campaign seeds and adventure packets in a separate `storySeeds` collection. These are not sourcebooks: **The Broken Star** is a campaign seed, while **The Pass That Went Quiet** is an adventure packet with its own provisional adventure ID. StoryBuilder can reference these assets without misclassifying them as reusable sourcebook editions.

The [canonical sourcebook catalogue](catalog.json) publishes stable book identities and versioned metadata for all six books. It now indexes the numbered chapter structure of **Fantasy Foundations**, **Dragons and Wyrms**, **Ruins and Lost Places**, and **Underground Environments**, alongside selected named community, creature, and story-seed entries from **Elves: Peoples of the Long Memory** and **The Living Bestiary**. Those latter two books remain explicitly `partial`: their current named entries are indexed, but their full internal entry inventories are not yet represented. Each entry ID is stable independently of its Markdown heading anchor, and the validator checks that every title and anchor resolves to the authored source. Consumers should pin the exact repository commit and book version; do not treat a mutable `development` URL as an immutable edition.

## Validation

The canonical declaration is `.surps/participation.json`. Its six book entries bind each stable ID to one Markdown source, one `.book.json` descriptor, and one distinct cover. Descriptors also reference the shared LOD badge asset appropriate to their declared level.

Run the local consistency gate before proposing catalogue changes:

```bash
python scripts/validate_surps_participation.py
```

The [SURPS Sourcebook Validation workflow](../../.github/workflows/surps-sourcebook-validation.yml) runs this check for relevant changes targeting `development`. A passing local check verifies file and metadata consistency only; it does not accept ownership claims or enroll FSM_Dungeon.

## Authoring rules

1. Prefer original setting expression. Familiar fantasy archetypes are starting points, not permission to copy another publisher's distinctive expression.
2. Describe creatures and peoples as populations with variation, ecology, history, and agency—not as encounter statistics alone.
3. Separate observed facts, common beliefs, disputed accounts, rumors, and GM-only truths.
4. Never hard-code SURPS rules into sourcebook prose or Dungeon environment code.
5. A lair, ruin, or settlement must have a reason to exist and a causal history.
6. StoryBuilder owns the evolving campaign narrative. It references sourcebook identities and pinned revisions instead of forking sourcebook truth.
7. Treat any proposed world canon as a proposal until reviewed and accepted by the author/GM.

## StoryBuilder handoff

The sourcebook library should eventually be discoverable as typed, versioned sourcebook references in StoryBuilder's World and Sourcebooks area. The first authoring integration should support:
- stable sourcebook and entry IDs;
- title, domain, LOD, revision, and source URI;
- reusable entry references from campaigns, adventures, quests, scenes, and encounters;
- campaign-owned adaptations without changing the shared sourcebook;
- explicit canon status and provenance for generated story proposals.

See the [StoryBuilder Campaign Builder and GM Workbench](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CAMPAIGN_BUILDER_AND_GM_WORKBENCH.md).
