"use strict";
const test = require("node:test");
const assert = require("node:assert/strict");
const G = require("../docs/js/descent-game.cjs");
function reachSentinel(s) { G.step(s); G.step(s); G.step(s); }
function defeatSentinel(s) { reachSentinel(s); G.combat(s,"attack"); G.combat(s,"attack"); G.combat(s,"attack"); G.step(s); }
test("new expedition starts with four deterministic host fixture actors", () => {
 const s=G.createGame(); assert.equal(s.party.length,4); assert.deepEqual([s.x,s.y,s.facing],[1,1,1]); assert.equal(s.encounter,"unseen");
});
test("grid movement advances one cell and walls block without moving", () => {
 const s=G.createGame(); G.step(s); assert.deepEqual([s.x,s.y],[2,1]); const blocked=G.createGame(); G.turn(blocked,2); const before=[blocked.x,blocked.y]; assert.equal(G.step(blocked).ok,false); assert.deepEqual([blocked.x,blocked.y],before);
});
test("movement rejects zero, multi-cell, fractional, and non-finite strides", () => {
 const s=G.createGame(), before={x:s.x,y:s.y,previous:s.previous};
 for (const amount of [0,2,-2,1.5,NaN,Infinity]) {
  const result=G.step(s,amount); assert.equal(result.ok,false); assert.deepEqual([s.x,s.y,s.previous],[before.x,before.y,before.previous]);
 }
 assert.equal(G.step(s,1).ok,true); assert.deepEqual([s.x,s.y],[2,1]);
});
test("left and right turn commands match the player's screen-relative compass", () => {
 const s=G.createGame();
 assert.equal(s.facing,1); // east
 G.turn(s,-1); assert.equal(s.facing,0); // left is north
 G.turn(s,1); assert.equal(s.facing,1); // right returns east
 G.turn(s,1); assert.equal(s.facing,2); // right is south
 G.turn(s,-1); assert.equal(s.facing,1); // left returns east
 for (const amount of [0.5,NaN,Infinity]) { const facing=s.facing; assert.equal(G.turn(s,amount),false); assert.equal(s.facing,facing); }
});
test("sentinel becomes an encounter before the party enters its tile", () => {
 const s=G.createGame(); reachSentinel(s); assert.equal(s.encounter,"active"); assert.equal(s.enemy.hp,20);
 assert.deepEqual([s.x,s.y],[3,1]); assert.equal(G.tile(s,4,1),"E");
 G.combat(s,"attack"); assert.equal(s.enemy.hp,12); assert.equal(s.party.find(a=>a.id==="sella").hp,13);
 G.combat(s,"attack"); G.combat(s,"attack"); assert.equal(s.encounter,"won"); assert.equal(s.enemy.hp,0);
});
test("defend halves damage and a tonic heals the most wounded living actor", () => {
 const s=G.createGame(); reachSentinel(s); G.combat(s,"defend"); assert.equal(s.party.find(a=>a.id==="sella").hp,15);
 s.party[0].hp=8; G.combat(s,"item"); assert.equal(s.party[0].hp,20); assert.equal(s.potion,0);
});
test("retreat gives ground from the sentinel without teleporting the party", () => {
 const s=G.createGame(); reachSentinel(s); G.combat(s,"retreat"); assert.deepEqual([s.x,s.y],[3,1]); assert.equal(s.encounter,"unseen");
});
test("party defeat is an explicit terminal outcome", () => {
 const s=G.createGame(); reachSentinel(s); for(const a of s.party)a.hp=0; s.party[0].hp=1; G.combat(s,"defend"); assert.equal(s.outcome,"defeat"); assert.equal(s.ended,true);
});
test("complete expedition requires defeating sentinel, key, door, hazard, and exit", () => {
 const s=G.createGame(); defeatSentinel(s);
 G.turn(s,2); G.step(s); G.turn(s,3); for(let i=0;i<5;i++)G.step(s);
 G.turn(s,-1); G.step(s); assert.equal(s.hasKey,true);
 G.step(s); assert.equal(s.hazardCrossed,true); G.step(s); assert.equal(s.potionTaken,true);
 G.turn(s,-1); G.step(s); G.step(s); G.turn(s,1); assert.equal(G.interact(s),true); assert.equal(s.doorOpen,true);
 G.step(s); G.step(s); G.step(s); G.turn(s,1); G.step(s); G.step(s); G.turn(s,-1); G.step(s);
 assert.equal(s.outcome,"victory"); assert.equal(s.ended,true);
});
test("exit cannot be completed without its prerequisites", () => {
 const s=G.createGame(); s.x=9;s.y=6;s.facing=1;G.step(s); assert.equal(s.ended,false);
});

test("Lantern Vault places explain their authored purpose and physical evidence", () => {
 const s=G.createGame();
 let dossier=G.explain(s);
 assert.equal(dossier.place.id,"lantern-vault.entry-gallery");
 assert.match(dossier.place.reason,/staging space/);
 assert.match(dossier.place.evidence,/widening/);
 assert.equal(dossier.inhabitant,null);
 G.step(s); G.step(s); G.step(s);
 dossier=G.explain(s);
 assert.equal(s.encounter,"active");
 assert.equal(dossier.place.id,"lantern-vault.sentinel-arch");
 assert.equal(dossier.inhabitant.id,"lantern-vault.inhabitant.vault-sentinel");
 assert.match(dossier.inhabitant.reason,/installed stone guardian/);
 assert.match(dossier.inhabitant.reason,/not wandering here at random/);
 assert.match(dossier.inhabitant.evidence,/fixed post/);
 assert.match(dossier.inhabitant.provenance,/not a live SURPS-created inhabitant/);
 G.combat(s,"attack"); G.combat(s,"attack"); G.combat(s,"attack");
 dossier=G.explain(s);
 assert.match(dossier.inhabitant.status,/Defeated/);
 assert.match(dossier.inhabitant.provenance,/authored encounter actor/);
});
test("the Sentinel remains explained after the party retreats from its post", () => {
 const s=G.createGame(); reachSentinel(s); G.combat(s,"retreat");
 const dossier=G.explain(s);
 assert.equal(dossier.inhabitant.id,"lantern-vault.inhabitant.vault-sentinel");
 assert.match(dossier.inhabitant.status,/Presence suspected/);
 assert.match(dossier.inhabitant.reason,/assigned to the Isolation Crossing/);
});
test("room dossier follows the party into distinct service and hazard spaces", () => {
 const s=G.createGame();
 s.x=4; s.y=6;
 assert.equal(G.explain(s).place.id,"lantern-vault.seal-cache");
 s.x=5;
 assert.equal(G.explain(s).place.id,"lantern-vault.pressure-approach");
 s.x=6;
 assert.equal(G.explain(s).place.id,"lantern-vault.tonic-niche");
 s.x=7; s.y=4;
 assert.equal(G.explain(s).place.id,"lantern-vault.sealed-crossing");
});
