"use strict";
(function (root) {
  const MAP = [
    "############",
    "#...E.....##",
    "###.####..##",
    "#...#.....##",
    "#...#..D..##",
    "#...#..#..##",
    "#...K!P...X#",
    "############"
  ];
  const START = { x: 1, y: 1, facing: 1 };
  const DIRS = [{ x: 0, y: -1 }, { x: 1, y: 0 }, { x: 0, y: 1 }, { x: -1, y: 0 }];
  const ACTORS = [
    { id: "mara", name: "Mara", role: "Vanguard", hp: 24, maxHp: 24, damage: 3 },
    { id: "orin", name: "Orin", role: "Warden", hp: 22, maxHp: 22, damage: 2 },
    { id: "sella", name: "Sella", role: "Arcanist", hp: 17, maxHp: 17, damage: 2 },
    { id: "tovin", name: "Tovin", role: "Scout", hp: 19, maxHp: 19, damage: 1 }
  ];
  function createGame() {
    return {
      map: MAP.slice(), x: START.x, y: START.y, facing: START.facing,
      party: ACTORS.map(a => ({ ...a })), enemy: null, encounter: "unseen",
      doorOpen: false, hasKey: false, potion: 1, potionTaken: false,
      hazardCrossed: false, ended: false, outcome: null, log: ["Four expeditioners enter the Lantern Vault. The exit seal is dark."],
      previous: null, turns: 0
    };
  }
  function tile(game, x, y) {
    if (y < 0 || y >= game.map.length || x < 0 || x >= game.map[y].length) return "#";
    return game.map[y][x];
  }
  function alive(game) { return game.party.filter(a => a.hp > 0); }
  function say(game, message) { game.log.unshift(message); game.log = game.log.slice(0, 8); }
  function blocked(game, x, y) {
    const t = tile(game, x, y);
    return t === "#" || (t === "D" && !game.doorOpen);
  }
  function step(game, amount = 1) {
    if (!Number.isInteger(amount) || Math.abs(amount) !== 1) {
      return { ok: false, message: "Movement is limited to one grid cell at a time." };
    }
    if (game.ended || game.encounter === "active") return { ok: false, message: "The party cannot move during an encounter." };
    const d = DIRS[game.facing], nx = game.x + d.x * amount, ny = game.y + d.y * amount;
    const t = tile(game, nx, ny);
    if (blocked(game, nx, ny)) {
      const message = t === "D" ? "A sealed stone door blocks the passage. Find its key and interact beside it." : "Stone fills the way. The party holds its position.";
      say(game, message); return { ok: false, message };
    }
    if (t === "E" && game.encounter === "unseen") {
      game.encounter = "active";
      game.enemy = { name: "Vault Sentinel", hp: 20, maxHp: 20, damage: 4 };
      say(game, "A Vault Sentinel tears free of the wall and blocks the arch. Choose the party's response.");
      return { ok: false, encounter: true, tile: t };
    }
    game.previous = { x: game.x, y: game.y };
    game.x = nx; game.y = ny;
    if (t === "E" && game.encounter === "won") {
      say(game, "The sentinel's arch is clear. The party advances.");
    } else if (t === "K" && !game.hasKey) {
      game.hasKey = true; say(game, "You recover the brass seal-key from the dust. The sealed crossing can now be opened.");
    } else if (t === "!" && !game.hazardCrossed) {
      game.hazardCrossed = true;
      const target = alive(game).slice().sort((a,b) => a.hp-b.hp)[0];
      if (target) target.hp = Math.max(0, target.hp - 3);
      say(game, "A pressure plate releases a shower of stone splinters. The weakest party member takes 3 damage.");
      checkDefeat(game);
    } else if (t === "P" && !game.potionTaken) {
      game.potionTaken = true; game.potion += 1; say(game, "A sealed tonic survives in a wall niche. One healing draught added.");
    } else if (t === "X") {
      if (game.hasKey && game.doorOpen && game.encounter === "won") {
        game.ended = true; game.outcome = "victory"; say(game, "The brass seal turns. The vault opens onto the old stair. Expedition complete.");
      } else {
        say(game, "The exit seal remains dormant. Defeat the sentinel, recover the key, and open the crossing.");
      }
    }
    return { ok: true, tile: t };
  }
  function turn(game, amount) {
    if (!Number.isInteger(amount)) return false;
    if (game.ended || game.encounter === "active") return false;
    game.facing = (game.facing + amount + 4) % 4;
    return true;
  }
  function interact(game) {
    if (game.ended || game.encounter === "active") return false;
    const d = DIRS[game.facing], x = game.x + d.x, y = game.y + d.y, t = tile(game,x,y);
    if (t === "D") {
      if (!game.hasKey) { say(game, "The door's circular lock accepts a brass key. The key is still missing."); return false; }
      game.doorOpen = true; say(game, "The brass key turns. The old stone door grinds open."); return true;
    }
    if (t === "X") {
      if (game.hasKey && game.doorOpen && game.encounter === "won") {
        game.ended = true; game.outcome = "victory"; say(game, "The exit seal turns. The expedition is complete.");
      } else say(game, "The exit mechanism is waiting for the sentinel's seal, the brass key, and the open crossing.");
      return false;
    }
    say(game, "Nothing within reach responds. Step closer or turn toward the feature.");
    return false;
  }
  function checkDefeat(game) {
    if (alive(game).length === 0) {
      game.ended = true; game.outcome = "defeat"; game.encounter = "lost";
      say(game, "The last party member falls. The expedition is lost. Restart to try again.");
    }
  }
  function enemyTurn(game, defending) {
    if (!game.enemy || game.enemy.hp <= 0 || game.encounter !== "active") return;
    const targets = alive(game).slice().sort((a,b) => a.hp-b.hp || a.id.localeCompare(b.id));
    if (!targets.length) return checkDefeat(game);
    const target = targets[0], damage = defending ? Math.ceil(game.enemy.damage / 2) : game.enemy.damage;
    target.hp = Math.max(0, target.hp - damage);
    say(game, game.enemy.name + " strikes " + target.name + " for " + damage + (defending ? " (guarded)." : "."));
    checkDefeat(game);
  }
  function combat(game, command) {
    if (game.ended || game.encounter !== "active") return false;
    game.turns++;
    if (command === "attack") {
      const damage = alive(game).reduce((sum,a) => sum + a.damage, 0);
      game.enemy.hp = Math.max(0, game.enemy.hp - damage);
      say(game, "The party attacks as one. " + damage + " damage dealt to the sentinel.");
      if (game.enemy.hp === 0) {
        game.encounter = "won"; say(game, "The Vault Sentinel collapses into inert stone. The passage is quiet."); return true;
      }
      enemyTurn(game, false);
    } else if (command === "defend") {
      say(game, "The party closes ranks and braces for the next blow."); enemyTurn(game, true);
    } else if (command === "item") {
      if (game.potion <= 0) { say(game, "No healing draught remains."); return false; }
      const target = alive(game).slice().sort((a,b) => (b.maxHp-b.hp)-(a.maxHp-a.hp) || a.hp-b.hp)[0];
      if (!target || target.hp === target.maxHp) { say(game, "No living party member needs healing."); return false; }
      game.potion--; const healed = Math.min(12, target.maxHp-target.hp); target.hp += healed;
      say(game, "A tonic restores " + healed + " health to " + target.name + "."); enemyTurn(game, false);
    } else if (command === "retreat") {
      game.encounter = "unseen"; game.enemy = null; say(game, "The party gives ground from the arch. The sentinel remains ahead.");
    } else return false;
    return true;
  }
  // Authored causal dossier for the Lantern Vault host fixture. These records explain
  // the scenario's intended history; they are not generated-world inference or SURPS data.
  const PLACES = [
    { id: "lantern-vault.entry-gallery", title: "The Entry Gallery", reason: "This broad first chamber was cut as the arrival and staging space for the old underground waterworks. It gave maintenance crews room to gather tools before descending to the isolation works.", evidence: "The straight approach, deliberate widening, and maintained stone floor mark a working entrance rather than a natural cave." },
    { id: "lantern-vault.sentinel-arch", title: "The Sentinel Arch", reason: "The narrow arch controls the only direct approach to the sealed crossing. It is a deliberate choke point: anyone approaching the isolation gate must pass the guardian.", evidence: "The constricted passage, worked arch, and guardian position all point to controlled access." },
    { id: "lantern-vault.burial-corridor", title: "The Old Service Corridor", reason: "This passage links the entrance works to the lower service chambers. Its route follows the older cut through the stone instead of taking the shortest possible line.", evidence: "The continuous cut marks and the corridor's connection to the lower rooms show that it predates the later sealed works." },
    { id: "lantern-vault.service-gallery", title: "The Service Gallery", reason: "The gallery distributes access between the guarded arch and the lower maintenance route. It is circulation space for a facility, not a room placed for an encounter.", evidence: "Its branching passages connect the control crossing to the maintenance chambers." },
    { id: "lantern-vault.seal-cache", title: "The Key Recess", reason: "The brass seal-key was kept in a recessed service cache so a maintenance crew could isolate the crossing without carrying the key through the entire complex.", evidence: "The fitted niche and the key's matching lock identify this as a deliberate maintenance station." },
    { id: "lantern-vault.pressure-approach", title: "The Pressure-Plate Approach", reason: "This narrow approach protects the service cache and crossing with a mechanical warning trap. The trap is part of the vault's access-control system, not a naturally occurring hazard.", evidence: "Fine seams in the flagstones align with the approach to the controlled threshold." },
    { id: "lantern-vault.tonic-niche", title: "The Emergency Stores", reason: "A small reserve niche held a sealed restorative tonic for workers assigned to the lower works. It was stored close to the hazardous approach, where it might be needed.", evidence: "The fitted wall niche and sealed vessel indicate a deliberately placed emergency supply." },
    { id: "lantern-vault.sealed-crossing", title: "The Isolation Crossing", reason: "This gate separates the lower works from the old stair. It was sealed to keep the deeper system isolated; the brass key and guardian's seal are both required to reopen the route.", evidence: "The lock, barrier, guarded arch, and exit mechanism form one access-control sequence." },
    { id: "lantern-vault.old-stair", title: "The Old Stair", reason: "The stair was the original service route out of the underground facility. It remains the intended way out once the isolation crossing is safely reopened.", evidence: "The stair aligns with the sealed crossing and the vault's original circulation route." }
  ];
  function placeFor(game) {
    const { x, y } = game;
    if (y === 1 && x <= 2) return PLACES[0];
    if (y === 1 && x >= 3 && x <= 5) return PLACES[1];
    if (x <= 3 && y >= 2 && y <= 5) return PLACES[2];
    if ((x >= 7 && x <= 9 && y >= 3 && y <= 5) || (x === 7 && y === 6)) return PLACES[7];
    if (x >= 5 && y >= 1 && y <= 5) return PLACES[3];
    if (y === 6 && x === 4) return PLACES[4];
    if (y === 6 && x === 5) return PLACES[5];
    if (y === 6 && x === 6) return PLACES[6];
    if (x >= 9 && y === 6) return PLACES[8];
    return { id: "lantern-vault.link-passage", title: "The Connecting Passage", reason: "This passage exists to connect the facility's working chambers and controlled routes. Its purpose is circulation between functional spaces, not an isolated encounter room.", evidence: "Its position in the connected layout links the surrounding service areas." };
  }
  function explain(game) {
    const place = placeFor(game);
    const inhabitant = game.encounter === "active" || game.encounter === "won" || (game.x === 3 && game.y === 1 && game.encounter === "unseen")
      ? {
          id: "lantern-vault.inhabitant.vault-sentinel",
          name: "Vault Sentinel",
          reason: "The Sentinel is an installed stone guardian assigned to the Isolation Crossing. It occupies the narrow arch because that is the controlled approach to the sealed gate; it is guarding a facility boundary, not wandering here at random.",
          evidence: "Its fixed post at the worked arch, the matching seal mechanism, and the key-controlled gate connect the guardian to the vault's access-control system.",
          status: game.encounter === "active" ? "Active encounter · authored host fixture" : game.encounter === "won" ? "Defeated · authored host fixture" : "Presence suspected · authored host fixture",
          provenance: "This is an authored encounter actor in the Pages host. It is not a live SURPS-created inhabitant, ecological simulation, or generated population."
        }
      : null;
    return { place, inhabitant, provenance: "Lantern Vault scenario dossier · authored fixture history, not inferred or generated world truth." };
  }
  function inspect(game) {
    const d = DIRS[game.facing], t = tile(game,game.x+d.x,game.y+d.y);
    if (t === "D") return game.doorOpen ? "The stone crossing stands open." : (game.hasKey ? "The brass key fits this sealed door. Interact to turn it." : "A sealed stone door. Its circular lock needs a brass key.");
    if (t === "X") return "The expedition exit. It requires the sentinel's seal, the brass key, and the open crossing.";
    if (t === "E") return game.encounter === "won" ? "Broken sentinel fragments lie across the flagstones." : "Something heavy moves behind the dark arch.";
    if (t === "K") return game.hasKey ? "The key niche is empty." : "A brass object glints in the dust.";
    if (t === "P") return game.potionTaken ? "An empty tonic niche." : "A sealed glass tonic rests in a niche.";
    if (t === "!") return game.hazardCrossed ? "A sprung pressure plate." : "Fine seams cross the floor. A pressure plate may be hidden here.";
    return "A narrow passage cut through old stone.";
  }
  const api = { createGame, step, turn, interact, combat, inspect, explain, tile, blocked, DIRS };
  if (typeof module !== "undefined" && module.exports) module.exports = api;
  root.DescentGame = api;
})(typeof globalThis !== "undefined" ? globalThis : this);
