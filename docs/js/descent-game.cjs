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
  const api = { createGame, step, turn, interact, combat, inspect, tile, blocked, DIRS };
  if (typeof module !== "undefined" && module.exports) module.exports = api;
  root.DescentGame = api;
})(typeof globalThis !== "undefined" ? globalThis : this);
