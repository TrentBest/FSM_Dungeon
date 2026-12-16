<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# ✳️ FSM_Dungeon

[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/FSM_Dungeon/actions/workflows/sith-policy.yml)
[![Build](https://img.shields.io/github/actions/workflow/status/TrentBest/FSM_Dungeon/build.yml?branch=development&style=flat-square&logo=github)](https://github.com/TrentBest/FSM_Dungeon/actions/workflows/build.yml)
[![Pages](https://img.shields.io/github/actions/workflow/status/TrentBest/FSM_Dungeon/pages.yml?branch=development&style=flat-square&logo=github)](https://github.com/TrentBest/FSM_Dungeon/actions/workflows/pages.yml)

**An engine-independent domain and simulation for places that have a reason to exist.**

FSM_Dungeon is the Workshop's reusable underground-environment domain, shared by independently authored experiences. It does not prescribe a genre, camera, turn structure, progression loop, or player role. Its responsibility is a living causal environment: spaces have origins and histories; materials, routes, resources, and hazards have context and consequences. Inhabitants obtain their ontology and behavior from SingularityUniversalRolePlayingSystem (SURPS).

## 1. Purpose

A dungeon is not a random collection of rooms and monsters. It is a place shaped by formation, use, change, and life.

The domain should be able to explain why a chamber exists, why a passage connects it, why a group occupies it, what that group is doing, and how the place changes over time. Natural caves, excavations, constructed facilities, biological structures, machine-bored passages, ruins, and unknown origins are extensible examples—not a closed list.

The NuGet package is the reusable .NET library. It is not the whole game application. The same domain is intended to support several original game experiences; see [Reusable Game Experiences](docs/GAME_EXPERIENCES.md), including the tabletop-inspired **Lanternward: The Delve** and future management project **Underkingdom**.

## 2. Architecture

- **FSM_Dungeon:** deterministic underground-environment generation, spatial topology, geological and constructed provenance, environmental state, resources, and hazards.
- **SURPS:** the external ontology and behavior system for inhabitants, including roles, capabilities, motivations, relationships, and decision-making.
- **FSM_API:** the Workshop state-machine substrate; reuse it where state-machine behavior is useful rather than duplicating its runtime.
- **AI understanding and authorship:** ProtocolAi supplies semantic identity, GrammarAi supplies structure, and CommandAi carries proposals for host-side validation and authorization.
- **Renderer:** observer-aware selection of computational detail and update fidelity under an explicit budget.
- **Visualization:** transforms selected representations into images and progressively richer visual output.
- **Dungeon MicroBundle:** `TheSingularityWorkshop.FSM_Dungeon.MicroBundle` exposes the underground-environment capability through the neutral MicroBundle contract; SURPS can compose it without taking ownership of Dungeon implementation.
- **MicroBundles:** compose the dungeon package and optional capabilities into an experience; NuGet remains the code-distribution model.
- **Hosts:** GitHub Pages proves the domain; WebApp can provide browser interaction; ServerApp can later host authoritative persistent worlds.

See [Renderer and Visualize integration](docs/RENDERER_VISUALIZE_INTEGRATION.md) for the actual Renderer → Visualize contracts and current migration boundary. See [GUI integration](docs/GUI_INTEGRATION.md) for the semantic player-interface, hosted viewport, and Dungeon/GUI/Renderer/Visualize boundaries. See [the architecture document](docs/ARCHITECTURE.md) for ownership boundaries and the staged plan, [Underground construction handoff](docs/UNDERGROUND_CONSTRUCTION_HANDOFF.md) for the shared FSM_Dungeon / ConstructorBots / Physics boundary, [Underground Fortifications, Bunkers, and Civil Shelters](docs/FORTIFICATIONS_AND_SHELTERS.md) for the facility model and Physics/raWWar/SURPS handoffs, [Living Subterranean Worlds](docs/WORLD_SIMULATION.md) for the continuous-world, population, creator-catalogue, trap, and treasure direction, [Underground Worlds and Rendering](docs/UNDERGROUND_RENDERING.md) for subterranean lighting, shadows, and material detail, and the [Fantasy Library](docs/books/index.md) for original fantasy sourcebooks, peoples, bestiary entries, and StoryBuilder-ready campaign seeds. The [Underground Environments sourcebook](docs/books/underground-environments.md) defines the LOD 2 domain contract and has a [machine-readable descriptor](docs/books/underground-environments.book.json), [original cover artwork](docs/assets/sourcebooks/underground-environments-cover.svg), and [LOD 2 badge](docs/assets/sourcebooks/lod-2-domain-detail.svg).

## 3. Boundaries

FSM_Dungeon owns the underground environment and its environmental simulation—not the universal ontology or behavior of inhabitants. SURPS supplies those inhabitants and their behavior through an integration boundary. Dungeon does not require SURPS, Unity, a graphics API, a browser, WebApp, ServerApp, FSM_COS, or an AI model to run.

Renderer and Visualization are downstream capabilities. Hosts adapt input, persistence, networking, and presentation. AI can inspect and propose changes, but model output never directly mutates authoritative world state.

NuGet and MicroBundles are complementary: NuGet distributes the reusable library; a MicroBundle composes it with content and optional Workshop capabilities into an experience.

The separate [game experience briefs](docs/GAME_EXPERIENCES.md) establish independent reuseability targets. All Workshop code, characters, worldbuilding, maps, writing, art, and audio are original; third-party protected expression and assets are not copied.

## 4. Development

The first deterministic domain slice now generates two contrasting places through the same API:

- **The Underworks of Singularity City:** dense municipal service topology, stormwater flow, water level, partially blocked gates, air quality, maintenance access, and groups with distinct reasons to occupy the network.
- **The Catacombs Beneath the First Lantern:** older constructed excavation, a sealed spring route, burial strata, later occupation, and evidence of recent disturbance.
- extensible origin, host-world anchor, and environmental condition records—no closed sewer/catacomb type enum;
- seeded, connected chamber and passage generation with exact authored additional-passage density;
- a first deterministic hydraulic solver: head-driven transfers, passage capacity, blockage, inflow, and explicit overflow accounting;
- a six-tick sewer hydraulic proof serialized as `hydraulic.json` alongside the generated worlds;
- engine-independent 3D spatial regions, optional bounded feature-placement envelopes, chasm/bridge/ladder features, and immutable traversal-state snapshots; region-anchored placements are checked against their region bounds;
- stable, typed `SpatialRelationship` records and `SpatialDiscoveryRule` records; containment and reveal graphs are validated, observer knowledge is isolated per actor, hidden features cannot be targeted before discovery, and relationship/discovery facts contribute to deterministic state digests;
- typed `SpatialEvidence` records attach sourced claims to regions, features, or connections with explicit `Established`, `Observed`, `Inferred`, `Disputed`, or `Unknown` status; connection evidence is projected only when that observer can see the connection (both endpoint regions and any required crossing feature are known); subject references and identifiers are validated, evidence survives immutable topology snapshots, observer projections reveal evidence only for known identities, and evidence contributes to deterministic state digests;
- host-neutral scenario command execution for movement, inspection, feature interaction, cache recovery, observer-scoped knowledge, and deterministic state digests;
- a versioned `observer-evidence.json` contract exported directly from `DungeonScenarioState.ProjectFor`, with CI proving that each actor receives only evidence for already-known spatial identities;
- an interactive [Evidence Chamber](docs/observer-evidence.html) that consumes the generated observer projections, contrasts the party and Sentinel knowledge boundaries, and is covered by Chromium acceptance;
- deterministic objective evaluation for recovered caches and traversable routes, plus most-specific outcome selection with stable declaration-order tie-breaking;
- an executable Lantern Vault proof that replays five commands, completes both objectives, selects `outcome.route-restored`, and emits a pinned SHA-256 state digest;
- a C#-generated loose-flagstone mechanism proof using `DungeonMechanismState`, with validated feature/region/trigger identity, nested cache and pressure-plate relationships, one-shot activation, ordered hazard/consequence requests, external actor cause, and deterministic digest; the browser encounter remains a separate host fixture until runtime integration;
- Pages presentation of per-objective completion, the selected outcome, and the replay digest;
- a location-aware Lantern Vault dossier that explains room purpose, architectural evidence, and the Vault Sentinel's guarded post while labelling the narrative as authored host-fixture history;
- an original Lantern Vault scenario fixture whose closed-door interaction and movement sequence is now spatially executable;
- an interactive Pages cavern proof where destroying the bridge closes only that crossing while the ledges, chasm, and vertical ladder route remain;
- stable authored chamber identifiers independent of generated list position, with deterministic positional fallback IDs when no authored chamber set is supplied;
- optional complete, chamber-specific formation/history/purpose definitions, validated for coverage and unique identity;
- an explicit legacy fallback that carries only dungeon-wide origin facts and does not invent per-room architectural evidence from random seed variation;
- a console-generated `chamber-provenance.json` proof with three independently authored room identities and causal dossiers;
- structural validation and automated tests;
- a console proof that serializes both generated worlds for the browser.

The Pages inspector now has a world selector and displays chamber provenance, provisional legacy inhabitant group descriptions, and environmental conditions from C#-generated data. Those group motivation/activity fields are transitional fixture data; SURPS is the target owner of inhabitant ontology and behavior. A separate cavern proof now visualizes 3D region facts and lets the viewer destroy/restore a bridge to see traversal change without erasing spatial adjacency. Environmental condition records remain authored inputs; the hydraulic solver is a separate evolving state model in this first slice. It is a deliberately simple, first-order model—not a calibrated fluid-dynamics or flood-prediction system. Development-branch Pages deployment is now verified through the pinned CiAi deploy workflow; see the successful [Pages run](https://github.com/TrentBest/FSM_Dungeon/actions/runs/47011574100). The preview remains a development artifact, not a release.

### Mountain fortress integration target

The [Dwarven Mountain Fortress scenario](docs/DWARVEN_MOUNTAIN_FORTRESS.md) is the first large-scale cross-domain proving world. Physics owns the exterior terrain and future 3D solid mountain volume; FSM_Dungeon owns the underground voids, constructed spaces, environmental topology, and history; SURPS owns dwarven entities and society. The existing Physics height field can provide exterior relief but cannot represent internal caves or a complete mountain cutaway. The scenario document defines the handoff, districts, Pages exploration stages, and evidence gates without claiming the fortress is already generated.

## 5. Project status

**Status: Domain foundation, deterministic scenario execution, and an interactive developer playtest harness implemented; the player-facing experience is still in progress.** The host proves a live command loop against the same immutable authoritative state used by replay. It is intentionally not presented as the final GUI, SURPS character flow, encounter system, or campaign save.

- [GitHub Pages explorer](https://trentbest.github.io/FSM_Dungeon/) — the currently published development preview remains unchanged. The new artifact-only candidate adds the moonless-night arrival, nested cache/pressure-plate encounter, validated spatial relationships, bounded feature placements, and observer-scoped discovery/secret-door rules. Exact-head [Build #48254460236](https://github.com/TrentBest/FSM_Dungeon/actions/runs/48254460236) passed compilation, all 110 tests, deterministic Lantern Vault replay, Renderer observer proof, host smoke test, and MicroBundle packaging. Exact-head [Pages #48254460537](https://github.com/TrentBest/FSM_Dungeon/actions/runs/48254460537) passed generated proof checks, Playwright browser acceptance, and Jazz Hands stamping, then uploaded the `github-pages` artifact (SHA-256 `64cd84a42c2e00a6e9a30eb62324c953c937265fefe2885e0f04e0eec5fc7d9c`). The deploy job was skipped; no new Pages deployment or NuGet publication is claimed. This remains a development candidate, not a release.
- [Architecture and integration plan](docs/ARCHITECTURE.md)
- [Open development issues](https://github.com/TrentBest/FSM_Dungeon/issues)
- [Build workflow](https://github.com/TrentBest/FSM_Dungeon/actions/workflows/build.yml)

The active development branch is `development`; `master` remains the release-aligned branch. Keep exactly those two branches. They are currently diverged; inspect the live [branch comparison](https://github.com/TrentBest/FSM_Dungeon/compare/master...development) before any reconciliation. Ahead/behind counts are intentionally not copied into this document because they change with every commit.

---

<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="240" />
  </a><br />
  <strong>The Singularity Workshop</strong><br />
  <em>If a picture is worth a thousand words, what is a living picture worth?</em><br />
  <a href="https://github.com/TrentBest">GitHub</a> · <a href="https://www.patreon.com/TheSingularityWorkshop">Support the Workshop</a>
</p>
